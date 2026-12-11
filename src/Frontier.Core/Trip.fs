/// 行商人の旅の損得。全て式で出す（シミュレーションしない）。
///
/// 1回の旅の利益 = 売上 − 仕入れ − 鉄道の運賃 − 固定費
///   売上・仕入れ：自分の売買で値段が動く分を積分で入れる（1単位ずつ値段が動く分を足し合わせる。売るほど値が下がり、買うほど値が上がる）。
///                 1種類を大量に買い付け・卸すほど1単位あたりが不利になる
///   固定費：食料とラバの飼料（出発地の値段）＋放牧・干し草の餌代＋摩耗の修理費＋鉄道に編成（荷馬車と家畜）を乗せる運賃＋人の運賃（編成を預けたとき）
///   積める量：編成の積める重さ − 食料と飼料の重さ − 一番長い乾いた区間を越える水の重さ
/// 野盗・武器と弾薬・隊商は後回し（docs/design.md の「保留」）。
module Frontier.Core.Trip

open Frontier.Core.Model
open Frontier.Core.Config

type LegUse =
    { Route: string
      From: string
      To: string
      Mode: string
      Miles: float
      Days: float
      DryDays: float
      Roughness: float }

type Path = { Legs: LegUse list; Days: float }

type Plan =
    { Origin: string
      Dest: string
      Good: string
      Rig: Rig
      Quantity: float
      BuyAvg: float
      SellAvg: float
      Days: float
      /// 水を積むための重さ（積荷の容量から引かれる）
      WaterLb: float
      FixedCost: float
      Profit: float }
    member p.PerDay = if p.Days > 0.0 then p.Profit / p.Days else 0.0

/// 道の選び方：AnyMode は開いていれば鉄道、TrailOnly は鉄道が開いた区間でも荷馬車で陸路（線路沿いの道）を行く、
/// RailOnly は鉄道だけ（荷馬車を預けて人と積荷だけで動くとき）
type PathMode =
    | AnyMode
    | TrailOnly
    | RailOnly

let private legsFrom (w: World) (st: State) (wagon: Rig) (pm: PathMode) =
    [ for r in w.Routes do
          if st.Towns.Contains r.A && st.Towns.Contains r.B then
              let active =
                  match pm with
                  | TrailOnly -> r.Trail |> Option.map (fun l -> "trail", l)
                  | AnyMode -> Market.activeLeg st r
                  | RailOnly -> Market.activeLeg st r |> Option.filter (fun (m, _) -> m = "rail")
                  |> Option.filter (fun (m, _) -> not (m = "trail" && st.TrailClosed.Contains r.Id))
              match active with
              | Some(mode, leg) ->
                  let speed =
                      match mode, w.Modes.Rail.PlayerMilesPerDay with
                      | "rail", Some v -> float v
                      | _ -> float wagon.MilesPerDay
                  let mk a b =
                      { Route = r.Id; From = a; To = b; Mode = mode; Miles = float leg.Miles
                        Days = float leg.Miles / speed
                        DryDays = (if mode = "rail" then 0.0 else float leg.DryMiles / speed)
                        Roughness = leg.Roughness }
                  yield mk r.A r.B
                  yield mk r.B r.A
              | None -> () ]

/// その日の季節で旅の性質を変えた編成：陸路の速さ（雪・ぬかるみ）、草の無い日の飼料、乾いた区間の水。
/// 暦で決まり乱数は無い（行商人が先を読める）。鉄道の区間には効かない（速さは鉄道の値、水は要らない）。
/// 旅の間の季節は出発の日の物で通す（道中で月が変わっても旅の日数は変えない）。
let inSeason (w: World) (date: System.DateOnly) (r: Rig) : Rig =
    let t = w.Variation.Seasons.Travel
    { r with
        MilesPerDay =
            match r.Draft with
            | [] -> r.MilesPerDay
            | ds ->
                ds
                |> List.map (fun (id, v) -> v * (match Map.tryFind id t.TrailSpeed with Some xs -> Market.monthly xs date | None -> 1.0))
                |> List.min
                |> fun v -> v * 1.0<mi/day>
        NoGrassShare = 1.0 - Market.monthly t.Grazing date
        WaterLbPerDay = r.WaterLbPerDay * Market.monthly t.DryWater date }

/// その日にその編成が通れない陸路
let closedOn (w: World) (date: System.DateOnly) (r: Rig) : Set<string> =
    w.Variation.Seasons.Travel.Closures
    |> List.filter (fun c -> List.contains date.Month c.Months && (c.Draft.IsEmpty || r.Draft |> List.exists (fun (id, _) -> List.contains id c.Draft)))
    |> List.collect _.Routes
    |> Set.ofList

/// 出発地から各町への最短（日数）の道（ダイクストラ法）。pm で通る道の種類を選ぶ。
let shortestPathsBy (pm: PathMode) (w: World) (st: State) (wagon: Rig) (origin: string) : Map<string, Path> =
    let legs = legsFrom w st wagon pm |> List.groupBy _.From |> Map.ofList
    let rec go (frontier: Set<float * string>) (best: Map<string, Path>) =
        if frontier.IsEmpty then best
        else
            let (d, town) as top = frontier.MinimumElement
            let frontier = frontier.Remove top
            if d > best[town].Days then go frontier best
            else
                let frontier, best =
                    Map.tryFind town legs
                    |> Option.defaultValue []
                    |> List.fold
                        (fun (f: Set<float * string>, b: Map<string, Path>) leg ->
                            let nd = d + leg.Days
                            match Map.tryFind leg.To b with
                            | Some p when p.Days <= nd -> f, b
                            | _ -> f.Add(nd, leg.To), b.Add(leg.To, { Legs = b[town].Legs @ [ leg ]; Days = nd }))
                        (frontier, best)
                go frontier best
    go (Set.singleton (0.0, origin)) (Map.ofList [ origin, { Legs = []; Days = 0.0 } ])

/// 出発地から各町への最短（日数）の道。鉄道が開いた区間は鉄道。
let shortestPaths (w: World) (st: State) (wagon: Rig) (origin: string) : Map<string, Path> = shortestPathsBy AnyMode w st wagon origin

/// 価格 P·(R/S)^ε の原始関数。
let private antiderivative (c: Market.Cell) (s: float) =
    if abs (c.Eps - 1.0) < 1e-12 then c.P0 * c.Ref * log s
    else c.P0 * (c.Ref ** c.Eps) * (s ** (1.0 - c.Eps)) / (1.0 - c.Eps)

/// 在庫 s の町で q 単位買う代金（1単位ずつ値段が上がる分を足し合わせる）。
let buyCost (c: Market.Cell) (s: float) (q: float) = if q <= 0.0 then 0.0 else antiderivative c s - antiderivative c (s - q)
/// 在庫 s の町で q 単位売る売上（1単位ずつ値段が下がる分を足し合わせる）。弾力 ε > 1 の財では、どれだけ売っても売上に上限がある。
let sellRevenue (c: Market.Cell) (s: float) (q: float) = if q <= 0.0 then 0.0 else antiderivative c (s + q) - antiderivative c s

/// 関数の最大を探す：40 等分で一番良い所を見つけ、その前後を黄金分割で詰める（利益は凹なので黄金分割だけでも足りるが、念のため）。
let private maximize (f: float -> float) (lo: float) (hi: float) =
    if hi <= lo then lo
    else
        let n = 40
        let xs = [ for i in 0 .. n -> lo + (hi - lo) * float i / float n ]
        let i = xs |> List.indexed |> List.maxBy (snd >> f) |> fst
        let a = xs[max 0 (i - 1)]
        let b = xs[min n (i + 1)]
        let phi = (sqrt 5.0 - 1.0) / 2.0
        let rec go a b k =
            if k = 0 || b - a < 1e-6 * (1.0 + b) then (a + b) / 2.0
            else
                let x1 = b - phi * (b - a)
                let x2 = a + phi * (b - a)
                if f x1 < f x2 then go x1 b (k - 1) else go a x2 (k - 1)
        [ xs[i]; go a b 200 ] |> List.maxBy f

type Costs =
    { /// 人の食料と家畜の飼料の重さ（旅の日数分を積む）
      FoodLb: float
      WaterLb: float
      /// 旅費の全て（食料と飼料の代金を含む）
      Fixed: float
      /// そのうち食料と飼料の代金（出発地の値段）
      FoodCost: float
      RailMiles: float }

/// 家畜の1日の飼料（財 → 量）：いつもの分と、草の無い分（季節で変えた編成の草の無さを掛ける）。
let grainPerDay (wagon: Rig) =
    let add (m: Map<string, float>) g q = m.Add(g, (Map.tryFind g m |> Option.defaultValue 0.0) + q)
    if wagon.NoGrassShare <= 0.0 then wagon.GrainPerDay
    else wagon.NoGrassPerDay |> Map.fold (fun m g q -> add m g (wagon.NoGrassShare * q)) wagon.GrainPerDay

/// 旅の1日に食べる物：人の食料と、ラバの飼料（財 → 1日の量）。
let provisionsPerDay (w: World) (wagon: Rig) =
    (w.Player.Ration |> Map.toList |> List.map (fun (g, q) -> g, float q)) @ (grainPerDay wagon |> Map.toList)

/// priceAt：出発地での財の値段（食料と飼料を買う）。
let costs (w: World) (wagon: Rig) (priceAt: string -> float) (path: Path) =
    let p = w.Player
    let goodOf id = w.Goods |> List.find (fun g -> g.Id = id)
    let qty = provisionsPerDay w wagon |> List.map (fun (g, perDay) -> g, path.Days * perDay)
    { FoodLb = qty |> List.sumBy (fun (g, q) -> q * float (goodOf g).WeightLb)
      // 水は水場で補給できるので、一番長い乾いた区間を越える分だけ積む
      WaterLb = (path.Legs |> List.fold (fun m l -> max m l.DryDays) 0.0) * float wagon.WaterLbPerDay
      Fixed =
        (qty |> List.sumBy (fun (g, q) -> q * priceAt g))
        + path.Days * (float wagon.UpkeepPerDay + float p.PersonalPerDay)
        + (path.Legs |> List.sumBy (fun l -> if l.Mode = "trail" then l.Miles * l.Roughness * float wagon.WearCostPerMile else 0.0))
        + (path.Legs |> List.sumBy (fun l -> if l.Mode = "rail" then l.Miles else 0.0)) * (float w.Modes.Rail.PlayerFreightPerLbMile * float wagon.RailWeightLb + float wagon.RailFarePerMile)
      FoodCost = qty |> List.sumBy (fun (g, q) -> q * priceAt g)
      RailMiles = path.Legs |> List.sumBy (fun l -> if l.Mode = "rail" then l.Miles else 0.0) }

/// 町と財から（その市場、今の在庫）を引く関数。平衡の在庫でも、その日の在庫でもよい。
type CellLookup = string -> string -> (Market.Cell * float) option

/// 1つの道と1つの財についての最良の旅（在庫は cellOf から読む）。所持金 budget を超えて仕入れない。
let planWith (w: World) (cellOf: CellLookup) (budget: float) (wagon: Rig) (origin: string) (dest: string) (path: Path) (good: Good) : Plan option =
    if not good.IsCargo || not (Rig.isUsable wagon) then None else
    let priceAt g =
        match cellOf g origin with
        | Some(c, s) -> Market.priceAt c s
        | None -> float (w.Goods |> List.find (fun x -> x.Id = g)).BasePrice
    match cellOf good.Id origin, cellOf good.Id dest with
    | Some(co, so), Some(cd, sd) ->
        let c = costs w wagon priceAt path
        let capLb = float wagon.CapacityLb - c.FoodLb - c.WaterLb
        let freight q = c.RailMiles * float w.Modes.Rail.PlayerFreightPerLbMile * q * float good.WeightLb
        let qCap = max 0.0 (min (capLb / float good.WeightLb) (so - co.Floor))
        // 所持金で買える量（仕入れ＋運賃＋固定費が予算以内）を二分法で出す
        let affordable q = buyCost co so q + freight q + c.Fixed <= budget
        let qMax =
            if affordable qCap then qCap
            elif not (affordable 0.0) then 0.0
            else
                let rec bisect lo hi n = if n = 0 then lo else (let m = (lo + hi) / 2.0 in if affordable m then bisect m hi (n - 1) else bisect lo m (n - 1))
                bisect 0.0 qCap 60
        let profit q = sellRevenue cd sd q - buyCost co so q - freight q - c.Fixed
        let q = maximize profit 0.0 qMax
        Some
            { Origin = origin; Dest = dest; Good = good.Id; Rig = wagon
              Quantity = q
              BuyAvg = (if q > 0.0 then buyCost co so q / q else 0.0)
              SellAvg = (if q > 0.0 then sellRevenue cd sd q / q else 0.0)
              Days = path.Days; WaterLb = c.WaterLb; FixedCost = c.Fixed; Profit = profit q }
    | _ -> None

/// 平衡の在庫での最良の旅（所持金の制約なし）。
let plan (w: World) (r: Analysis.ConfigResult) (wagon: Rig) (origin: string) (dest: string) (path: Path) (good: Good) : Plan option =
    planWith w (Analysis.cell r) infinity wagon origin dest path good

/// その形での全ての旅の候補（町の組 × 財）。
let allPlans (w: World) (r: Analysis.ConfigResult) (wagon: Rig) : Plan list =
    let towns = r.State.Towns |> Set.toList
    [ for o in towns do
          let paths = shortestPaths w r.State wagon o
          for d in towns do
              if o <> d then
                  match Map.tryFind d paths with
                  | Some path ->
                      for g in w.Goods |> List.filter _.IsCargo do
                          match plan w r wagon o d path g with
                          | Some pl when pl.Quantity > 0.0 -> yield pl
                          | _ -> ()
                  | None -> () ]

type ContractPlan =
    { Contract: Contract
      Source: string
      Trips: int
      Days: float
      Feasible: bool
      Profit: float }

/// 納品契約を、ある出発地から仕入れて果たす損得（値段は固定なので世界に輪を作らない）。
/// 積みきれなければ往復する（帰りの空荷の旅の固定費も数える）。
let contractPlans (w: World) (r: Analysis.ConfigResult) (wagon: Rig) : ContractPlan list =
    let done' = applied w r.State.Config |> List.map _.Id |> Set.ofList
    [ for ct in w.Contracts do
          if r.State.Towns.Contains ct.Town && ct.Requires |> List.forall done'.Contains then
              let good = w.Goods |> List.find (fun g -> g.Id = ct.Good)
              for o in r.State.Towns do
                  if o <> ct.Town && Rig.isUsable wagon then
                      match Map.tryFind ct.Town (shortestPaths w r.State wagon o), Analysis.cell r ct.Good o with
                      | Some path, Some(co, so) ->
                          let priceAt g =
                              Analysis.price r g o |> Option.defaultValue (float (w.Goods |> List.find (fun x -> x.Id = g)).BasePrice)
                          let c = costs w wagon priceAt path
                          let capQty = (float wagon.CapacityLb - c.FoodLb - c.WaterLb) / float good.WeightLb
                          let q = float ct.Quantity
                          if capQty > 0.0 && q < so - co.Floor then
                              let trips = int (ceil (q / capQty))
                              let legs = 2 * trips - 1
                              yield
                                  { Contract = ct; Source = o; Trips = trips
                                    Days = float legs * path.Days
                                    Feasible = float legs * path.Days <= float ct.DeadlineDays
                                    Profit =
                                      q * float ct.PricePerUnit - buyCost co so q
                                      - c.RailMiles * float w.Modes.Rail.PlayerFreightPerLbMile * q * float good.WeightLb
                                      - float legs * c.Fixed }
                      | _ -> () ]
