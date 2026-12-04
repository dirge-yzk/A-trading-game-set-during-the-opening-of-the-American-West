/// 速い層：町の在庫と、見えない商人の流れ。財ごとに独立した系になる。
///
/// 町 i の在庫 S_i の1刻みの更新（1日を SubSteps 個の刻みに分ける。刻みの長さ dt = 1/SubSteps 日）：
///   S_i' = max(床_i, 局所_i(S_i) − Σ 出ていく流れ + Σ 入ってくる流れ)
///   局所_i(S) = S + k·dt·回復_i(S) − 野営地の需要·dt·充足(S)
///   回復_i(S) = (目標_i − 普段_i) + ψ(普段_i − S)
///   ψ(x) = 遅い割合·x + (1 − 遅い割合)·clamp(x, ± 幅·普段_i)  … 普段の在庫から大きく外れると戻るのが遅くなる
///   普段_i：その世界の形での平衡の在庫（見えない商人の流れも込み）。2段で組む：
///     1段目は ψ(x) = x（目標へ差に比例して戻る直線の式）で組み、平衡を解いて 普段_i とする。
///     2段目は上の ψ で組む。S = 普段_i で 回復 は直線の式と同じ値になるので、平衡は1段目と変わらない。
///   流れも同じ形：流れ(a→b) = G_ab·dt·[普段の流れ + ψ'(不感帯(…) − 普段の流れ)]、ψ' の幅は ± 幅·両端の普段の値段の平均。
///   ＝行商人がいなければ世界は直線の式と同じ。行商人が一度に大きく崩した在庫だけが、ゆっくり戻る
///     （町の自前の回復も、見えない商人の運び込み・運び出しも、普段から大きく外れた分は遅い割合でしか動かない）。
///   流れ(a→b) = G_ab·dt · 不感帯(価格_b − 価格_a, 輸送費_ab)
/// 刻みを細かくすると、1刻みの流れが行き過ぎない（単調性が保てる）まま、1日あたり強い流れを使える。
/// 単調で縮小的な写像を何回つないでも単調で縮小的なので、1日の写像にも保証が残る。
///   価格_i(S) = 基準価格_i · (基準在庫_i / S)^ε
///
/// 流れは「その財を扱う所」どうしを結ぶ。間に扱わない町があれば素通りする（輸送費は道ごとに足す）。
/// 鉄道だけでつながる所どうしは、間の町が扱っていても市場を通さずに直接結ぶ（通しの流れ・強さは両端の小さい方）。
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
      /// 普段の在庫（1段目の平衡。1段目では目標）
      Normal: float
      /// 回復の幅（普段の在庫に対する割合。1段目では ∞）と、幅の外での回復の速さの割合
      Band: float
      Slow: float
      Camp: float
      /// 野営地の充足率が 0 から 1 に上がる在庫の幅（Market.build の注）
      Ramp: float
      Price: Expr
      Local: Expr
      /// 目標在庫の倍率（季節・出来事）の変数と、その幅。倍率が動かない町は None で幅は (1, 1)
      Param: string option
      PLo: float
      PHi: float }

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
      Expr: Expr
      /// 陸路の流れの倍率（冬・道の閉鎖）の変数と、その上限。動かない流れは None で上限 1
      Param: string option
      FHi: float }

/// 値が幅の中で動く定数（季節・出来事）。式の中では変数として書き、静的な検査は幅の全体で行う。
/// 平衡（普段の在庫）は全ての倍率が 1 のときの物。
type ParamSpec =
    /// その町の目標在庫の倍率
    | TargetParam of town: string
    /// その流れ（運び方 "trail" / "rail" と、道＝街道の Id の列）の倍率
    | FlowParam of mode: string * routes: string list

type Param =
    { Var: string
      Spec: ParamSpec
      Lo: float
      Hi: float }

type System =
    { Good: Good
      Cells: Cell list
      Flows: Flow list
      /// 速い評価：変数の並び（Cells と同じ順）と、各町の更新式を関数にした物
      Vars: string[]
      Updates: (float[] -> float)[]
      Floors: float[]
      /// 1日の刻みの数
      SubSteps: int
      /// 幅の中で動く定数。Updates は「在庫の並び（Vars）の後ろにこれの値を並べた配列」を読む
      Params: Param[] }

let varOf (town: string) = "S:" + town

/// 回復の幅（目標に対する割合）の既定。在庫が目標からこれより外れた分は、戻るのが遅くなる
let defaultRecoveryBand = 0.05
/// 幅の外での回復の速さの割合の既定
let defaultRecoverySlowShare = 0.2

let priceExpr (p0: float) (ref': float) (eps: float) (s: Expr) = k p0 *. Pow(s *. k (1.0 / ref'), -eps)
let priceAt (c: Cell) (s: float) = c.P0 * (s / c.Ref) ** (-c.Eps)

let private satisfaction (floor: float) (ramp: float) (s: Expr) =
    clamp 0.0 1.0 ((s -. k floor) *. k (1.0 / ramp))

/// 野営地の充足率（0〜1）の点の値。
let satisfactionAt (c: Cell) (s: float) = min 1.0 (max 0.0 ((s - c.Floor) / c.Ramp))

// ── 季節と出来事の倍率の幅 ──────────────────────────────────────────────
/// 正の幅どうしの積
let private mulRange (a: float, b: float) (c: float, d: float) = a * c, b * d
/// 倍率の幅に 1（季節も出来事も無いとき）を含める
let private withOne (lo: float, hi: float) = min 1.0 lo, max 1.0 hi

/// 月ごとの値（各月の15日の値）を、日付の値に線形に補う（12月と1月の間もつなぐ）。
let monthly (vals: float list) (date: System.DateOnly) : float =
    let a = Array.ofList vals
    let mid (y: int, m: int) = System.DateOnly(y, m, 15).DayNumber
    let y, m = date.Year, date.Month
    let (y0, m0), (y1, m1) =
        if date.Day >= 15 then (y, m), (if m = 12 then (y + 1, 1) else (y, m + 1))
        else (if m = 1 then (y - 1, 12) else (y, m - 1)), (y, m)
    let d0, d1 = mid (y0, m0), mid (y1, m1)
    let f = float (date.DayNumber - d0) / float (d1 - d0)
    a[m0 - 1] * (1.0 - f) + a[m1 - 1] * f

/// 季節の財の「where」がその町に当たるか
let seasonApplies (where: string) (supply: float) =
    match where with
    | "producers" -> supply > 1.0
    | "consumers" -> supply <= 1.0
    | _ -> true

/// 出来事の目標在庫の倍率がその町・財に当たるか
let shockHits (sh: Shock) (g: Good) (town: string) =
    sh.TargetFactor.IsSome
    && (sh.Towns.IsEmpty || List.contains town sh.Towns)
    && (if sh.Goods.IsEmpty then g.IsCargo else List.contains g.Id sh.Goods)

/// 出来事の、その運び方（"trail" / "rail"）の流れの倍率（その道の列に当たらなければ None）
let shockFlow (sh: Shock) (mode: string) (routes: string list) =
    let f = if mode = "rail" then sh.RailFactor else sh.TrailFactor
    if f.IsSome && routes |> List.exists (fun r -> List.contains r sh.Routes) then f else None

/// その町・財の目標在庫の倍率の幅（季節と、重なりうる全ての出来事の積・1 を含む）
let targetRange (w: World) (g: Good) (town: string) (supply: float) =
    let seasonal =
        w.Variation.Seasons.Goods
        |> List.filter (fun sg -> sg.Good = g.Id && seasonApplies sg.Where supply)
        |> List.map (fun sg -> withOne (List.min sg.Months, List.max sg.Months))
    let shocks =
        w.Variation.Shocks
        |> List.filter (fun sh -> shockHits sh g town)
        |> List.map (fun sh -> withOne (sh.TargetFactor.Value.Min, sh.TargetFactor.Value.Max))
    seasonal @ shocks |> List.fold mulRange (1.0, 1.0)

/// 流れの倍率の幅（陸路は冬の倍率も。重なりうる全ての道の閉鎖の積・1 を含む）
let flowRange (w: World) (mode: string) (routes: string list) =
    let tf = w.Variation.Seasons.TrailFlow
    let season = if mode = "rail" then (1.0, 1.0) else withOne (List.min tf, List.max tf)
    w.Variation.Shocks
    |> List.choose (fun sh -> shockFlow sh mode routes)
    |> List.map (fun r -> withOne (r.Min, r.Max))
    |> List.fold mulRange season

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

/// normal：町ごとの普段の在庫（None なら直線の回復で組む＝1段目）。
let build (w: World) (st: State) (g: Good) (subSteps: int) (normal: Map<string, float> option) : System =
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
    let band = g.RecoveryBand |> Option.defaultValue defaultRecoveryBand
    let slow = g.RecoverySlowShare |> Option.defaultValue defaultRecoverySlowShare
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
              // 回復：普段の在庫からのずれの「遅い割合」はそのまま、残りは ± 幅 × 普段 で頭打ち。
              // 傾きは常に −k·遅い割合 〜 −k の間（単調で縮む）。普段の近くでは直線の式と同じ
              // 季節・出来事の倍率 P：目標と普段の在庫をそろって P 倍にする（その町の平衡が P 倍に動く）
              let pLo, pHi = targetRange w g town m.Supply
              let pVar = if pLo = 1.0 && pHi = 1.0 then None else Some("P:T:" + town)
              let withP (e: Expr) = match pVar with Some v -> e *. Var v | None -> e
              let n, recovery =
                  match normal |> Option.bind (Map.tryFind town) with
                  | Some n ->
                      let dev = withP (k n) -. s
                      let bnd = withP (k (band * n))
                      n, withP (k (target - n)) +. k slow *. dev +. k (1.0 - slow) *. Min(Max(dev, Neg bnd), bnd)
                  | None -> target, withP (k target) -. s
              let local = s +. k (k' * dt) *. recovery -. k (camp * dt) *. satisfaction floor ramp s
              yield
                  { Town = town; Var = varOf town; Ref = ref'; Target = target; Floor = floor; Ceil = nan
                    P0 = p0; Eps = g.Elasticity; K = k'; Normal = n
                    Band = (if normal.IsSome then band else infinity); Slow = slow; Camp = camp; Ramp = ramp
                    Price = priceExpr p0 ref' g.Elasticity s; Local = local
                    Param = pVar; PLo = pLo; PHi = pHi } ]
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
    let normalPrice ep =
        match ep with
        | Inner t -> priceAt cellOf[t] cellOf[t].Normal
        | Outer e -> float (st.ExtPrice e g.Id).Value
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
    // 鉄道の通しの流れ：鉄道だけでつながる「扱う所」どうしは、間の町の市場を通さずに直接運ぶ（オマハ → ソルトレイクの通しの貨車）。
    // 隣どうしの流れだけだと、遠くの大きな町への荷が途中の小さな町の市場を中継することになり、
    // 小さな町の流れの細さが詰まりになって、鉄道が開いても値段の差が運賃まで縮まなかった。
    // a から鉄道の区間だけを通って着ける扱う所と、そこまでの一番安い（輸送費, 道の列）。途中の町は扱っていても素通りする。外の市場は通り抜けない。
    let railReach (a: string) =
        let isExt id = w.Externals |> List.exists (fun e -> e.Id = id)
        let rec go (frontier: Set<float * string>) (best: Map<string, float * string list>) (settled: Set<string>) =
            if frontier.IsEmpty then best
            else
                let (c, node) as top = frontier.MinimumElement
                let frontier = frontier.Remove top
                if settled.Contains node then go frontier best settled
                else
                    let settled = settled.Add node
                    let _, routes = best[node]
                    if node <> a && isExt node then go frontier best settled
                    else
                        let frontier, best =
                            Map.tryFind node legsOf
                            |> Option.defaultValue []
                            |> List.filter (fun (_, _, mode, _) -> mode = "rail")
                            |> List.fold
                                (fun (f: Set<float * string>, b: Map<string, float * string list>) (nb, rid, mode, leg) ->
                                    let nc = c + legCost mode leg
                                    match Map.tryFind nb b with
                                    | Some(oc, _) when oc <= nc -> f, b
                                    | _ -> f.Add(nc, nb), b.Add(nb, (nc, routes @ [ rid ])))
                                (frontier, best)
                        go frontier best settled
        go (Set.singleton (0.0, a)) (Map.ofList [ a, (0.0, []) ]) Set.empty
        |> Map.filter (fun id _ -> id <> a && (endpoint id).IsSome)
    let ids =
        (markets |> Map.keys |> List.ofSeq) @ (w.Externals |> List.map _.Id |> List.filter (fun e -> (endpoint e).IsSome))
    // 隣どうしの流れ（扱わない町だけを挟む）と、鉄道の通しの流れ（隣どうしの鉄道の流れが無い組だけ）
    let pairs =
        [ for a in ids do
              let near = reachFrom a
              for KeyValue(b, v) in near do
                  if compare a b < 0 then yield a, b, v, false
              for KeyValue(b, (cost, routes)) in railReach a do
                  let adjacentRail = match Map.tryFind b near with Some(_, _, allRail) -> allRail | None -> false
                  // 外の市場どうしの通しの流れは地図の外の話なので作らない
                  let bothOuter = not (cellOf.ContainsKey a) && not (cellOf.ContainsKey b)
                  if compare a b < 0 && not adjacentRail && not bothOuter then yield a, b, (cost, routes, true), true ]
    let flows =
        [ for a, b, (cost, routes, allRail), through in pairs do
                      let ea, eb = (endpoint a).Value, (endpoint b).Value
                      let mode = if allRail then "rail" else "trail"
                      let mp = modeParams w mode
                      // 流れの強さ：γ × 基準在庫 / 基準価格。両端が町なら大きい方に合わせる。
                      // 小さい方に合わせると、線路の途中の小さな町（砦など）が中継の詰まりになり、
                      // 鉄道が開いても値段の差が縮まなかった。単調性は1日の刻みを細かくして保つ（Check.requiredSubSteps）。
                      // 通しの流れは両端の小さい方に合わせる（それぞれの町が自分の大きさに見合った量だけ通しで取引する。
                      // 小さな町の刻みが細かくなりすぎない）。
                      let gg =
                          [ scaleOf ea; scaleOf eb ] |> List.choose id
                          |> List.map (fun (r, p) -> float mp.NpcGamma * r / p) |> (if through then List.min else List.max)
                      let dz = DeadZone(priceOf eb -. priceOf ea, cost)
                      // 2段目：普段の流れのまわりで頭打ち。普段からのずれの「遅い割合」はそのまま、
                      // 残りは ± 幅 × 両端の普段の値段の平均 で頭打ち（見えない商人もすぐには大きく動かない）。
                      // 値段の差について単調（傾き 遅い割合〜1 倍）で、普段の在庫では直線の式と同じ流れになる。
                      let resp =
                          match normal with
                          | Some _ ->
                              let pa, pb = normalPrice ea, normalPrice eb
                              let d = pb - pa
                              let fn = if d > cost then d - cost elif d < -cost then d + cost else 0.0
                              let b = band * (pa + pb) / 2.0
                              let dev = dz -. k fn
                              k fn +. k slow *. dev +. k (1.0 - slow) *. clamp (-b) b dev
                          | None -> dz
                      // 陸路の流れには冬と道の閉鎖の倍率がかかる（鉄道の通しの流れにはかからない）
                      let fLo, fHi = flowRange w mode routes
                      let fVar = if fLo = 1.0 && fHi = 1.0 then None else Some($"P:F:{mode}:" + String.concat "+" routes)
                      let e = k (gg * dt) *. resp
                      yield
                          { Route = String.concat "+" routes; Mode = mode; A = ea; B = eb; G = gg; Cost = cost
                            Expr = (match fVar with Some v -> e *. Var v | None -> e)
                            Param = fVar; FHi = fHi } ]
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
                    | Some o -> f.G * f.FHi * max 0.0 (maxPrice o - f.Cost)
                    | None -> 0.0)
            // 在庫の上限：回復で減る量が流れ込む量の最大を上回る在庫。
            // 普段 n から x 上で ψ(x) ≥ D（D = 流れ込む最大 / k + 目標 − n）なら、その上では在庫は増えない。
            // 幅の外では回復が遅いので、その分だけ上限が高くなる。直線の式（幅 = ∞）なら 上限 = 目標 + 流れ込む最大 / k
            // 倍率 P の幅の全体で成り立つように：目標と普段の差は不利な端、頭打ちの幅は一番狭い端（幅が狭いほど上限は高い）
            let reach =
                let gap = c.Target - c.Normal
                let d = max 0.0 (inflowMax / c.K + gap * (if gap > 0.0 then c.PHi else c.PLo))
                let b = c.Band * c.Normal * c.PLo
                if d <= b then d else b + (d - b) / c.Slow
            { c with Ceil = max (max (c.Target * c.PHi) c.Ref) (c.Normal * c.PHi + reach) })
    let rawOf (c: Cell) =
        flows
        |> List.fold
            (fun acc f ->
                if f.A = Inner c.Town then acc -. f.Expr
                elif f.B = Inner c.Town then acc +. f.Expr
                else acc)
            c.Local
    let vars = cells |> List.map _.Var |> Array.ofList
    let pars =
        [ for c in cells do
              match c.Param with
              | Some v -> yield { Var = v; Spec = TargetParam c.Town; Lo = c.PLo; Hi = c.PHi }
              | None -> ()
          for f in flows do
              match f.Param with
              | Some v ->
                  let routes = f.Route.Split('+') |> List.ofArray
                  yield { Var = v; Spec = FlowParam(f.Mode, routes); Lo = fst (flowRange w f.Mode routes); Hi = f.FHi }
              | None -> () ]
        |> List.distinctBy _.Var
        |> Array.ofList
    let index = Array.append vars (pars |> Array.map _.Var) |> Array.mapi (fun i v -> v, i) |> Map.ofArray
    { Good = g; Cells = cells; Flows = flows
      Vars = vars
      Updates = cells |> List.map (fun c -> compile (fun v -> index[v]) (rawOf c)) |> Array.ofList
      Floors = cells |> List.map _.Floor |> Array.ofList
      SubSteps = subSteps
      Params = pars }

/// 町 i の更新式（床で切る前）。
let rawUpdate (sys: System) (c: Cell) : Expr =
    sys.Flows
    |> List.fold
        (fun acc f ->
            if f.A = Inner c.Town then acc -. f.Expr
            elif f.B = Inner c.Town then acc +. f.Expr
            else acc)
        c.Local

/// 1刻みの更新（式の木を読む版。解析した物と同じ式であることの確認用）。倍率は全て 1。
let stepByTree (sys: System) (s: Map<string, float>) : Map<string, float> =
    let env (v: string) = if v.StartsWith "P:" then 1.0 else s[v]
    sys.Cells
    |> List.map (fun c -> c.Var, max c.Floor (eval env (rawUpdate sys c)))
    |> Map.ofList

/// 全ての倍率が 1（季節も出来事も無い）の値の並び
let nominal (sys: System) = Array.create sys.Params.Length 1.0

/// 1刻みの更新（速い版）。配列の並びは sys.Vars、pv は sys.Params の並びの倍率の値。
let stepArrayWith (sys: System) (pv: float[]) (s: float[]) : float[] =
    let x = if pv.Length = 0 then s else Array.append s pv
    Array.init s.Length (fun i -> max sys.Floors[i] (sys.Updates[i] x))

/// 1刻みの更新（倍率は全て 1）。
let stepArray (sys: System) (s: float[]) : float[] = stepArrayWith sys (nominal sys) s

/// 1日の更新。プレイヤーの売買などの外からの入力は呼ぶ側が在庫に足してから渡す。
let stepDayWith (sys: System) (pv: float[]) (s: float[]) : float[] =
    let mutable x = s
    for _ in 1 .. sys.SubSteps do
        x <- stepArrayWith sys pv x
    x

let stepDay (sys: System) (s: float[]) : float[] = stepDayWith sys (nominal sys) s
