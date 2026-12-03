/// 速い層：町の在庫と、見えない商人の流れ。財ごとに独立した系になる。
///
/// 町 i の在庫 S_i の1刻みの更新（1日を SubSteps 個の刻みに分ける。刻みの長さ dt = 1/SubSteps 日）：
///   S_i' = max(床_i, 局所_i(S_i) − Σ 出ていく流れ + Σ 入ってくる流れ)
///   局所_i(S) = S + k·dt·(目標_i − S) − 野営地の需要·dt·充足(S)
///   流れ(a→b) = G_ab·dt · 不感帯(価格_b − 価格_a, 輸送費_ab)
/// 刻みを細かくすると、1刻みの流れが行き過ぎない（単調性が保てる）まま、1日あたり強い流れを使える。
/// 単調で縮小的な写像を何回つないでも単調で縮小的なので、1日の写像にも保証が残る。
///   価格_i(S) = 基準価格_i · (基準在庫_i / S)^ε
///
/// 流れは「その財を扱う所」どうしを結ぶ。間に扱わない町があれば素通りする（輸送費は道ごとに足す）。
/// 流れは「a から引いて b に足す」1つの物としてしか書けない（Flow 型）。
/// ＝町の間の流れは財を湧かせも消しもしない（保存）。これが縮小の証明の要（Check.fs）。
module Frontier.Core.Market

open Frontier.Core.Model
open Frontier.Core.Expr
open Frontier.Core.Config

type Cell =
    { Town: string
      Var: string
      Ref: float
      Target: float
      Floor: float
      /// 不変の定義域の上端（Check.fs の補題で出す）
      Ceil: float
      P0: float
      Eps: float
      K: float
      Camp: float
      /// 野営地の充足率が 0 から 1 に上がる在庫の幅（Market.build の注）
      Ramp: float
      Price: Expr
      Local: Expr }

type Endpoint =
    | Inner of town: string
    | Outer of ext: string

type Flow =
    { Route: string
      Mode: string
      A: Endpoint
      B: Endpoint
      /// 流れの強さ（価格差 1 ドルあたり 1 日に動く量）
      G: float
      /// 輸送費（1 単位あたりのドル）
      Cost: float
      /// 正なら A→B、負なら B→A の 1 日の流量
      Expr: Expr }

type System =
    { Good: Good
      Cells: Cell list
      Flows: Flow list
      /// 速い評価：変数の並び（Cells と同じ順）と、各町の更新式を関数にした物
      Vars: string[]
      Updates: (float[] -> float)[]
      Floors: float[]
      /// 1日の刻みの数
      SubSteps: int }

let varOf (town: string) = "S:" + town

let priceExpr (p0: float) (ref': float) (eps: float) (s: Expr) = k p0 *. Pow(s *. k (1.0 / ref'), -eps)
let priceAt (c: Cell) (s: float) = c.P0 * (s / c.Ref) ** (-c.Eps)

let private satisfaction (floor: float) (ramp: float) (s: Expr) =
    clamp 0.0 1.0 ((s -. k floor) *. k (1.0 / ramp))

/// 野営地の充足率（0〜1）の点の値。
let satisfactionAt (c: Cell) (s: float) = min 1.0 (max 0.0 ((s - c.Floor) / c.Ramp))

/// その形で使える区間：鉄道が開いていれば鉄道、無ければ陸路。
let activeLeg (st: State) (r: Route) : (string * Leg) option =
    match r.Rail, r.Trail with
    | Some l, _ when st.RailOpen.Contains r.Id -> Some("rail", l)
    | _, Some l -> Some("trail", l)
    | _ -> None

/// 町のその財の市場。一覧に無くても、日用品なら既定の自給の度合いで市場がある。
let marketOf (g: Good) (t: Town) : MarketSpec option =
    match t.Markets |> List.tryFind (fun m -> m.Good = g.Id), g.Staple with
    | Some m, _ -> Some m
    | None, Some sp -> Some { Good = g.Id; Supply = sp.DefaultSupply; LocalPrice = None }
    | None, None -> None

let modeParams (w: World) (mode: string) = if mode = "rail" then w.Modes.Rail else w.Modes.Trail

let build (w: World) (st: State) (g: Good) (subSteps: int) : System =
    let dt = 1.0 / float subSteps
    let markets =
        [ for t in w.Towns do
              if st.Towns.Contains t.Id then
                  match marketOf g t with
                  | Some m -> yield t.Id, m
                  | None -> () ]
        |> Map.ofList
    let camps town =
        st.Camps
        |> List.choose (fun (ch, t, d) ->
            match Map.tryFind g.Id d with
            | Some q when t = town -> Some(float q, ch.Rail |> Option.map (fun r -> float r.CampBufferDays) |> Option.defaultValue 0.0)
            | _ -> None)
    let k' = float g.RecoveryPerDay
    let basic =
        [ for KeyValue(town, m) in markets do
              let townRec = w.Towns |> List.find (fun x -> x.Id = town)
              let ref' = townRec.Population * float g.StockPerCapita
              let p0 = m.LocalPrice |> Option.defaultValue g.BasePrice |> float
              let target = ref' * m.Supply * st.TargetScale town g.Id * Buffalo.robeTargetShare w st town g.Id
              let floor = g.FloorShare * ref'
              let s = Var(varOf town)
              let camp = camps town |> List.sumBy fst
              // 充足率の幅：町の在庫の幅（基準 − 床）と、野営地が自分で持つ蓄え（需要 × 蓄えの日数）の大きい方。
              // 小さな町に大きな野営地が来ても、消費の傾きは 1/蓄えの日数 以下に収まる（単調性のため）。
              let ramp = max (ref' - floor) (camps town |> List.sumBy (fun (q, d) -> q * d))
              let local = s +. k (k' * dt) *. (k target -. s) -. k (camp * dt) *. satisfaction floor ramp s
              yield
                  { Town = town; Var = varOf town; Ref = ref'; Target = target; Floor = floor; Ceil = nan
                    P0 = p0; Eps = g.Elasticity; K = k'; Camp = camp; Ramp = ramp
                    Price = priceExpr p0 ref' g.Elasticity s; Local = local } ]
    let cellOf = basic |> List.map (fun c -> c.Town, c) |> Map.ofList
    let endpoint (id: string) =
        if cellOf.ContainsKey id then Some(Inner id)
        else
            match st.ExtPrice id g.Id with
            | Some _ when w.Externals |> List.exists (fun e -> e.Id = id) -> Some(Outer id)
            | _ -> None
    let priceOf ep =
        match ep with
        | Inner t -> cellOf[t].Price
        | Outer e -> k (float (st.ExtPrice e g.Id).Value)
    let scaleOf ep =
        match ep with
        | Inner t -> Some(cellOf[t].Ref, cellOf[t].P0)
        | Outer _ -> None
    // 流れは「その財を扱う所」どうしを結ぶ。間に扱わない町があれば素通りする（輸送費は道ごとに足す）。
    // 素通りしないと、扱わない町の向こう側が孤立してしまう。
    // 道の様式：全部が鉄道なら鉄道、1つでも陸路があれば陸路の強さ γ を使う（遅い所が流れを決める）。
    let legsOf =
        [ for r in w.Routes do
              match activeLeg st r with
              | Some(mode, leg) ->
                  let ok id = st.Towns.Contains id || w.Externals |> List.exists (fun e -> e.Id = id)
                  if ok r.A && ok r.B then
                      yield r.A, (r.B, r.Id, mode, leg)
                      yield r.B, (r.A, r.Id, mode, leg)
              | None -> () ]
        |> List.groupBy fst
        |> List.map (fun (a, xs) -> a, xs |> List.map snd)
        |> Map.ofList
    let legCost mode (leg: Leg) = float (leg.Miles * (modeParams w mode).NpcCostPerLbMile * g.WeightLb)
    // a から、扱わない町だけを通って着ける「扱う所」と、そこまでの一番安い（輸送費, 道の列, 全部が鉄道か）
    let reachFrom (a: string) =
        let rec go (frontier: Set<float * string>) (best: Map<string, float * string list * bool>) (settled: Set<string>) =
            if frontier.IsEmpty then best
            else
                let (c, node) as top = frontier.MinimumElement
                let frontier = frontier.Remove top
                if settled.Contains node then go frontier best settled
                else
                    let settled = settled.Add node
                    let _, routes, allRail = best[node]
                    // 着いた所が扱う所（出発地以外）なら、そこから先へは進まない
                    if node <> a && endpoint node |> Option.isSome then go frontier best settled
                    elif node <> a && w.Externals |> List.exists (fun e -> e.Id = node) then go frontier best settled
                    else
                        let frontier, best =
                            Map.tryFind node legsOf
                            |> Option.defaultValue []
                            |> List.fold
                                (fun (f: Set<float * string>, b: Map<string, float * string list * bool>) (nb, rid, mode, leg) ->
                                    let nc = c + legCost mode leg
                                    match Map.tryFind nb b with
                                    | Some(oc, _, _) when oc <= nc -> f, b
                                    | _ -> f.Add(nc, nb), b.Add(nb, (nc, routes @ [ rid ], allRail && mode = "rail")))
                                (frontier, best)
                        go frontier best settled
        go (Set.singleton (0.0, a)) (Map.ofList [ a, (0.0, [], true) ]) Set.empty
        |> Map.filter (fun id _ -> id <> a && (endpoint id).IsSome)
    let ids =
        (markets |> Map.keys |> List.ofSeq) @ (w.Externals |> List.map _.Id |> List.filter (fun e -> (endpoint e).IsSome))
    let flows =
        [ for a in ids do
              for KeyValue(b, (cost, routes, allRail)) in reachFrom a do
                  if compare a b < 0 then
                      let ea, eb = (endpoint a).Value, (endpoint b).Value
                      let mode = if allRail then "rail" else "trail"
                      let mp = modeParams w mode
                      // 流れの強さ：γ × 基準在庫 / 基準価格。両端が町なら大きい方に合わせる。
                      // 小さい方に合わせると、線路の途中の小さな町（砦など）が中継の詰まりになり、
                      // 鉄道が開いても値段の差が縮まなかった。単調性は1日の刻みを細かくして保つ（Check.requiredSubSteps）。
                      let gg =
                          [ scaleOf ea; scaleOf eb ] |> List.choose id
                          |> List.map (fun (r, p) -> float mp.NpcGamma * r / p) |> List.max
                      yield
                          { Route = String.concat "+" routes; Mode = mode; A = ea; B = eb; G = gg; Cost = cost
                            Expr = k (gg * dt) *. DeadZone(priceOf eb -. priceOf ea, cost) } ]
    // 不変の定義域の上端：入ってくる流れの上限 I_max を使い、上端 = 目標 + I_max / k。
    // 相手の価格は床で最大、自分の価格は 0 以上、なので入る流れ ≤ G·max(0, 相手の最大価格 − 輸送費)。
    let maxPrice ep =
        match ep with
        | Inner t -> priceAt cellOf[t] cellOf[t].Floor
        | Outer e -> float (st.ExtPrice e g.Id).Value
    let cells =
        basic
        |> List.map (fun c ->
            let inflowMax =
                flows
                |> List.sumBy (fun f ->
                    let other = if f.A = Inner c.Town then Some f.B elif f.B = Inner c.Town then Some f.A else None
                    match other with
                    | Some o -> f.G * max 0.0 (maxPrice o - f.Cost)
                    | None -> 0.0)
            { c with Ceil = max c.Target c.Ref + inflowMax / c.K })
    let rawOf (c: Cell) =
        flows
        |> List.fold
            (fun acc f ->
                if f.A = Inner c.Town then acc -. f.Expr
                elif f.B = Inner c.Town then acc +. f.Expr
                else acc)
            c.Local
    let vars = cells |> List.map _.Var |> Array.ofList
    let index = vars |> Array.mapi (fun i v -> v, i) |> Map.ofArray
    { Good = g; Cells = cells; Flows = flows
      Vars = vars
      Updates = cells |> List.map (fun c -> compile (fun v -> index[v]) (rawOf c)) |> Array.ofList
      Floors = cells |> List.map _.Floor |> Array.ofList
      SubSteps = subSteps }

/// 町 i の更新式（床で切る前）。
let rawUpdate (sys: System) (c: Cell) : Expr =
    sys.Flows
    |> List.fold
        (fun acc f ->
            if f.A = Inner c.Town then acc -. f.Expr
            elif f.B = Inner c.Town then acc +. f.Expr
            else acc)
        c.Local

/// 1刻みの更新（式の木を読む版。解析した物と同じ式であることの確認用）。
let stepByTree (sys: System) (s: Map<string, float>) : Map<string, float> =
    let env v = s[v]
    sys.Cells
    |> List.map (fun c -> c.Var, max c.Floor (eval env (rawUpdate sys c)))
    |> Map.ofList

/// 1刻みの更新（速い版）。配列の並びは sys.Vars。
let stepArray (sys: System) (s: float[]) : float[] =
    Array.init s.Length (fun i -> max sys.Floors[i] (sys.Updates[i] s))

/// 1日の更新。プレイヤーの売買などの外からの入力は呼ぶ側が在庫に足してから渡す。
let stepDay (sys: System) (s: float[]) : float[] =
    let mutable x = s
    for _ in 1 .. sys.SubSteps do
        x <- stepArray sys x
    x

/// 流れの一部だけを残した系（実験用：町どうしの流れを、見えない商人のエージェントに置き換えるとき）。
let restrict (keep: Flow -> bool) (sys: System) : System =
    let sys' = { sys with Flows = sys.Flows |> List.filter keep }
    let index = sys.Vars |> Array.mapi (fun i v -> v, i) |> Map.ofArray
    { sys' with Updates = sys.Cells |> List.map (fun c -> compile (fun v -> index[v]) (rawUpdate sys' c)) |> Array.ofList }
