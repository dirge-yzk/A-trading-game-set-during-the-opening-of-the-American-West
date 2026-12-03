/// 1日を1ターンとして世界を回す（見るための道具。保証には使わない）。
///
/// 1ターンの順番：
///   1. 史実の日付の出来事（鉄道以外の鎖）を済ませる
///   2. 行商人：旅の途中なら1日進んで食料を食べる。寄る所に着けば予定どおり売り買いして次へ。道筋の終わりなら、編成の買い替えを考え、新しい道筋を選ぶ
///   3. 町の在庫を1日進める（見えない商人の流れ・在庫の回復・工事の野営地の消費）
///   4. 鉄道の工事を進める（速さは野営地の充足率で決まる）。区間ができたら次の形へ
///   5. バッファローを1日進める
/// 乱数は使わない。何度回しても同じ結果になる。
///
/// 行商人の方針（欲張り）：近い町を最大3か所まで順に寄る道筋を全て比べ、1日あたりの見込み利益が一番大きい物を選ぶ。
/// 道筋ごとに、何種類の財をどこで買ってどこで売るかを一山ずつ割り当てる（Route.plan）。
/// 食料と飼料も積荷として市場で買い、旅の1日ごとに食べる（Route.plan が一番安い寄る所で買う予定を立てる）。
/// 選んだ道筋は終わりまで予定どおりに売り買いする（着くたびに選び直すと、売るのを先へ延ばし続けるため）。
/// 神の目線のときは、行き先の値段を「その日の値段」と「平衡の値段」の安い方で見積もる。
/// 知っていること（Knowledge）：
///   Omniscient … 神の目線。全ての町のその日の在庫と平衡を知っている（比べるための物）
///   Fog        … 戦場の霧。今いる町のその日の値段と、隣の町（道1本でつながる町）の噂だけが入る。
///                噂は「距離 / 噂の速さ」日前の値段（乱数は使わない＝古いことが霧）。一度知った値段は覚えているが古くなる。
///                計画は知っている値段で立てる。知らない町の値段は、その財の普通の値段（基準価格）と見込む
/// 旅の見込み（1日あたり）が「町で待つ1日の費用（宿・食事・餌）」より悪ければ、食料の30日分を残して積荷を売り、待つ。少し損をする旅でも、待つより損が小さければ出る。次の編成との差額の2倍の所持金があれば、その町の市場で荷馬車と家畜を売り買いして替える。
module Frontier.Core.Sim

open System
open Frontier.Core.Model
open Frontier.Core.Config

/// 積んでいる財（量と、仕入れた代金）
type Cargo = { Qty: float; Cost: float }

type Knowledge =
    | Omniscient
    | Fog

/// 旅の途中の区間（次に寄る所まで）
type Leg = { From: string; To: string; Days: float }

/// 知っている在庫（＝値段）と、それがいつの物か（ターンの番号）
type Known = { Stock: float; AsOf: int }

type Player =
    { Money: float
      Town: string
      /// 今の編成（荷馬車と家畜）
      Outfit: Outfit
      /// 財 → 積んでいる量と仕入れの代金（何種類でも積める）
      Cargo: Map<string, Cargo>
      /// 旅の途中なら（次に寄る所までの区間, 残りの日数）
      Trip: (Leg * int) option
      /// 選んだ道筋と、次に着く（または今いる）寄る所の番号。道筋の終わりまで予定どおりに売り買いする
      Route: (Route.RoutePlan * int) option
      /// 知っている値段（町, 財）→ 在庫と日付（戦場の霧のとき）
      Known: Map<string * string, Known> }

type FlowLog = { From: string; To: string; Good: string; Quantity: float }

type Row =
    { Day: int
      Date: DateOnly
      /// 行商人のいる所（旅の途中なら「A → B（残り n 日）」）
      Where: string
      /// 行商人と町のやり取り
      Actions: string list
      /// 世界の出来事
      Events: string list
      Money: float
      Cargo: string
      /// 鉄道の工事（鎖ごと）
      Rail: string list
      /// その日の見えない商人の流れ（金額の大きい順）
      Flows: FlowLog list
      /// 全ての町・財の値段（町, 財）→ 値段
      Prices: Map<string * string, float>
      /// バッファローの割合（地域ごと）
      Buffalo: Map<string, float>
      /// 行商人の知っている値段の様子（戦場の霧のとき。例：「9 町・平均 14 日前」）
      Info: string }

type State =
    { Date: DateOnly
      Day: int
      Config: Config
      Result: Analysis.ConfigResult
      /// 財 → 町 → 在庫
      Stocks: Map<string, Map<string, float>>
      Buffalo: Map<string, float>
      /// 鉄道の鎖ごとの、今の区間でできた長さ
      Built: Map<string, float>
      Player: Player
      Knowledge: Knowledge
      /// 過去の在庫（新しい順・噂の元）
      History: Map<string, Map<string, float>> list }

let private townName (w: World) id = w.Towns |> List.tryFind (fun t -> t.Id = id) |> Option.map _.Name |> Option.defaultValue id
let private goodOf (w: World) id = w.Goods |> List.find (fun g -> g.Id = id)

let cellOf (s: State) : Trip.CellLookup =
    fun good town ->
        match Map.tryFind good s.Result.Goods with
        | Some gr ->
            gr.System.Cells
            |> List.tryFind (fun c -> c.Town = town)
            |> Option.map (fun c -> c, s.Stocks[good][town])
        | None -> None

/// 旅の計画で使う見積もり：出発地はその日の在庫。行き先は「その日の在庫」と「平衡の在庫」の多い方
/// （＝安い方の値段）で見積もる。縮小の保証で値段は平衡へ寄っていくので、着くまでに崩れる分を見込む。
let planLookup (s: State) (origin: string) : Trip.CellLookup =
    fun good town ->
        match cellOf s good town with
        | Some(c, st) when town <> origin ->
            let eq =
                match Map.tryFind good s.Result.Goods with
                | Some { Steady = Some r } -> r.Stocks[c.Var]
                | _ -> st
            Some(c, max st eq)
        | x -> x

/// 戦場の霧の見積もり：今いる町だけその日の在庫、ほかの町は知っている在庫。
/// 値段を知らない町は「その財の普通の値段（基準価格）」で売り買いできると見込む（行ってみないと分からない＝新規開拓の期待値）。
let fogLookup (s: State) (here: string) : Trip.CellLookup =
    fun good town ->
        match cellOf s good town with
        | Some(c, st) when town = here -> Some(c, st)
        | Some(c, _) ->
            match Map.tryFind (town, good) s.Player.Known with
            | Some k -> Some(c, k.Stock)
            | None -> Some(c, c.Ref)
        | None -> None

/// 今いる町の値段を見て、隣の町の噂を聞く。噂は「距離 / 噂の速さ」日前の在庫。
let private observe (w: World) (s: State) (p: Player) : Player =
    let here = p.Town
    let mutable known = p.Known
    let learn town good stock asOf =
        match Map.tryFind (town, good) known with
        | Some k when k.AsOf >= asOf -> ()
        | _ -> known <- Map.add (town, good) { Stock = stock; AsOf = asOf } known
    for KeyValue(g, towns) in s.Stocks do
        match Map.tryFind here towns with
        | Some st -> learn here g st s.Day
        | None -> ()
    for r in w.Routes do
        let other = if r.A = here then Some r.B elif r.B = here then Some r.A else None
        match other, Market.activeLeg s.Result.State r with
        | Some o, Some(mode, leg) when s.Result.State.Towns.Contains o ->
            let speed = if mode = "rail" then w.Player.News.RailMilesPerDay else w.Player.News.TrailMilesPerDay
            let lag = max 1 (int (ceil (float (leg.Miles / speed))))
            match List.tryItem lag s.History with  // History[0] は今日の朝の在庫
            | Some past ->
                for KeyValue(g, towns) in past do
                    match Map.tryFind o towns with
                    | Some st -> learn o g st (s.Day - lag)
                    | None -> ()
            | None -> ()
        | _ -> ()
    { p with Known = known }

/// 形が変わったら系を組み直す。新しくできた町の在庫は、新しい形の平衡から始める
/// （目標在庫から始めると、開いた日だけ値段が飛んで、すぐ崩れる）。
let private withConfig (w: World) (cache: Collections.Generic.Dictionary<Config, Analysis.ConfigResult>) (c: Config) (s: State) : State =
    let r =
        match cache.TryGetValue c with
        | true, r -> r
        | _ ->
            let r = Analysis.run w c
            cache[c] <- r
            r
    let stocks =
        r.Goods
        |> Map.map (fun g gr ->
            gr.System.Cells
            |> List.map (fun cell ->
                let old = Map.tryFind g s.Stocks |> Option.bind (Map.tryFind cell.Town)
                let eq = gr.Steady |> Option.map (fun st -> st.Stocks[cell.Var]) |> Option.defaultValue cell.Target
                cell.Town, old |> Option.defaultValue eq)
            |> Map.ofList)
    { s with Config = c; Result = r; Stocks = stocks }

let private advance (w: World) (chId: string) (s: State) =
    Map.add chId ((Map.tryFind chId s.Config |> Option.defaultValue 0) + 1) s.Config

/// 量の表示：1未満は小数2桁（食料は1日に 0.01 袋ほど）
let private fmt (x: float) = x.ToString((if abs x < 1.0 then "0.00" else "0.0"), Globalization.CultureInfo.InvariantCulture)
let private money (x: float) = "$" + x.ToString("0.00", Globalization.CultureInfo.InvariantCulture)

let private cargoText (w: World) (p: Player) =
    if p.Cargo.IsEmpty then "—"
    else p.Cargo |> Map.toList |> List.map (fun (g, c) -> $"{(goodOf w g).Name} {fmt c.Qty}") |> String.concat "・"

let private prices (w: World) (s: State) =
    [ for KeyValue(g, towns) in s.Stocks do
          for KeyValue(t, _) in towns do
              match cellOf s g t with
              | Some(c, st) -> yield (t, g), Market.priceAt c st
              | None -> () ]
    |> Map.ofList

/// その日の見えない商人の流れ（1刻みの流量 × 刻みの数で1日に直した近似）。
let private flowsToday (w: World) (s: State) =
    [ for KeyValue(g, gr) in s.Result.Goods do
          let env (v: string) = s.Stocks[g][v.Substring 2]
          for f in gr.System.Flows do
              let q = Expr.eval env f.Expr * float gr.System.SubSteps
              let name ep = match ep with Market.Inner t -> t | Market.Outer e -> e
              if abs q > 1e-9 then
                  let a, b = if q > 0.0 then name f.A, name f.B else name f.B, name f.A
                  yield { From = a; To = b; Good = g; Quantity = abs q } ]

/// 開始の状態：開始日までの出来事を済ませた形の平衡から始める（助走が要らない）。
let start (w: World) (cache: Collections.Generic.Dictionary<Config, Analysis.ConfigResult>) (date: DateOnly) (town: string) (moneyAtStart: float) : State =
    let c = atDate w date
    let empty =
        { Date = date; Day = 0; Config = c; Result = Unchecked.defaultof<_>; Stocks = Map.empty
          Buffalo = w.Buffalo |> List.map (fun b -> b.Id, 0.0) |> Map.ofList
          Built = Map.empty
          Player = { Money = moneyAtStart; Town = town; Outfit = w.Player.Outfits.Head; Cargo = Map.empty; Trip = None; Route = None; Known = Map.empty }
          Knowledge = Omniscient
          History = [] }
    let s = withConfig w cache c empty
    let steady =
        s.Result.Goods
        |> Map.map (fun _ gr -> gr.Steady.Value.Stocks |> Seq.map (fun (KeyValue(v, x)) -> v.Substring 2, x) |> Map.ofSeq)
    { s with
        Stocks = steady
        // 開始より前も平衡だったとして、噂の元になる過去の在庫を埋める
        History = List.replicate 90 steady
        Buffalo = w.Buffalo |> List.map (fun b -> b.Id, Buffalo.equilibriumShare w s.Result.State b * b.Capacity) |> Map.ofList }

/// 町に泊まる1日の費用：食事（旅の食料をその町の値段で × 倍率）＋宿代＋身の回りの費用＋家畜の餌（放牧の分と飼料）。
let townDayCost (w: World) (rig: Rig) (priceHere: string -> float) =
    let ts = w.Player.TownStay
    let board = w.Player.Ration |> Map.toList |> List.sumBy (fun (g, q) -> float q * priceHere g)
    board * ts.BoardMultiplier + float ts.LodgingPerDay + float w.Player.PersonalPerDay + float rig.UpkeepPerDay
    + (rig.GrainPerDay |> Map.toList |> List.sumBy (fun (g, q) -> q * priceHere g))

/// 行商人の1日。
///   旅の途中：1日進み、積んでいる食料と飼料を1日分食べる。
///   寄る所に着いた（道筋の途中）：予定どおりにこの町で売り買いして、次に寄る所へ出る。
///   道筋の終わり（または始め）：予定の売りを済ませ、編成を考え、新しい道筋を選んで、この町での売り買いをして出る。
///     道筋の見込み（1日あたり）が町で待つ1日の費用より悪ければ待つ（食料の分を残して積荷を売る）。
/// 町の在庫への売り買いは、返す在庫に書き込む。
let private act (w: World) (s: State) (p0: Player) : Player * Map<string, Map<string, float>> * string list =
    let actions = Collections.Generic.List<string>()
    let mutable p = p0
    let mutable stocks = s.Stocks
    let sCur () = { s with Stocks = stocks }
    let setStock g town v = stocks <- stocks |> Map.add g (stocks[g] |> Map.add town v)
    let weightOf g = float (goodOf w g).WeightLb
    let removeCargo g q =
        match Map.tryFind g p.Cargo with
        | Some cg ->
            let q = min q cg.Qty
            let basis = if cg.Qty > 0.0 then cg.Cost * q / cg.Qty else 0.0
            p <- { p with Cargo = if cg.Qty - q < 1e-9 then p.Cargo.Remove g else p.Cargo.Add(g, { Qty = cg.Qty - q; Cost = cg.Cost - basis }) }
            q, basis
        | None -> 0.0, 0.0
    let addCargo g q v =
        let old = Map.tryFind g p.Cargo |> Option.defaultValue { Qty = 0.0; Cost = 0.0 }
        p <- { p with Cargo = p.Cargo.Add(g, { Qty = old.Qty + q; Cost = old.Cost + v }) }
    // 旅の1日：積んでいる食料と飼料を食べる。足りなければ道中で買う（元の値段）
    let eat () =
        let rig = Rig.ofOutfit w p.Outfit
        for g, perDay in Trip.provisionsPerDay w rig do
            let got, _ = removeCargo g perDay
            if perDay - got > 1e-9 then
                let v = (perDay - got) * float (goodOf w g).BasePrice
                p <- { p with Money = p.Money - v }
                actions.Add($"{(goodOf w g).Name}が足りず、道中で {fmt (perDay - got)} を買う {money v}")
    match p.Trip with
    | Some(leg, left) when left > 1 ->
        eat ()
        p <- { p with Trip = Some(leg, left - 1) }
    | Some(leg, _) ->
        eat ()
        p <- { p with Town = leg.To; Trip = None }
        actions.Add($"{townName w p.Town}に着く")
    | None -> ()
    let here = p.Town
    let rig () = Rig.ofOutfit w p.Outfit
    let priceHere g =
        match cellOf (sCur ()) g here with
        | Some(c, st) -> Market.priceAt c st
        | None -> float (goodOf w g).BasePrice
    // 寄る所 k での予定の売り
    let sellAt (pl: Route.RoutePlan) k =
        let sold = Collections.Generic.List<string>()
        let mutable revenue = 0.0
        for KeyValue((g, kk), q) in pl.Sells do
            if kk = k then
                match cellOf (sCur ()) g here with
                | Some(c, st) ->
                    let q, basis = removeCargo g q
                    if q > 1e-9 then
                        let r = Trip.sellRevenue c st q
                        setStock g here (st + q)
                        revenue <- revenue + r
                        p <- { p with Money = p.Money + r }
                        sold.Add($"{(goodOf w g).Name} {fmt q}（平均 {money (r / q)}・仕入れとの差 {money (r - basis)}）")
                | None -> ()
        if sold.Count > 0 then actions.Add("売る：" + String.concat "・" sold + $"　売上 {money revenue}")
    // 寄る所 k での予定の買い（食料を含む）と出発
    let buyAndGo (pl: Route.RoutePlan) k =
        let bought = Collections.Generic.List<string>()
        let mutable spent = 0.0
        for KeyValue((g, kk), q) in pl.Buys do
            if kk = k then
                let costOf q = match cellOf (sCur ()) g here with Some(c, st) -> Trip.buyCost c st q | None -> q * float (goodOf w g).BasePrice
                // 着いてみて見積もりより高ければ、見積もりの代金に収まる分だけ買う（所持金も超えない）。
                // 食料は旅に要るので、所持金の範囲で予定どおり買う
                let isFood = Trip.provisionsPerDay w (rig ()) |> List.exists (fun (x, _) -> x = g)
                let est = Map.tryFind (g, k) pl.BuyEst |> Option.defaultValue infinity
                let limit = if isFood then max 0.0 p.Money else min (max 0.0 p.Money) (est * 1.05)
                let q =
                    if costOf q <= limit then q
                    else
                        let rec bisect lo hi n = if n = 0 then lo else (let m = (lo + hi) / 2.0 in if costOf m <= limit then bisect m hi (n - 1) else bisect lo m (n - 1))
                        bisect 0.0 q 40
                if q > 1e-9 then
                    let v = costOf q
                    match cellOf (sCur ()) g here with
                    | Some(_, st) -> setStock g here (st - q)
                    | None -> ()
                    spent <- spent + v
                    p <- { p with Money = p.Money - v }
                    addCargo g q v
                    bought.Add($"{(goodOf w g).Name} {fmt q}（平均 {money (v / q)}）")
        if bought.Count > 0 then actions.Add("買う：" + String.concat "・" bought + $"　代金 {money spent}")
        let path = pl.Paths[k]
        let days = pl.LegDays[k]
        let c = Trip.costs w (rig ()) priceHere { path with Days = float days }
        let cargoLb = p.Cargo |> Map.toList |> List.sumBy (fun (g, cg) -> cg.Qty * weightOf g)
        let freight = c.RailMiles * float w.Modes.Rail.PlayerFreightPerLbMile * cargoLb
        let next = pl.Stops[k + 1]
        let via = path.Legs |> List.map (fun l -> if l.Mode = "rail" then "鉄道" else "陸路") |> List.distinct |> String.concat "・"
        p <- { p with Money = p.Money - (c.Fixed - c.FoodCost) - freight; Trip = Some({ From = here; To = next; Days = path.Days }, days); Route = Some(pl, k + 1) }
        actions.Add($"→ {townName w next}へ出発（{via}・{days} 日・旅費 {money (c.Fixed - c.FoodCost + freight)}）")
    match p.Trip, p.Route with
    | Some _, _ -> ()
    | None, Some(pl, k) when k < pl.Paths.Length ->
        // 道筋の途中の寄る所：予定どおり（値段は見て、知っている値段を新しくする）
        if s.Knowledge = Fog then p <- observe w (sCur ()) p
        sellAt pl k
        buyAndGo pl k
    | None, route ->
        // 道筋の終わり：予定の売りを済ませる
        match route with
        | Some(pl, k) -> sellAt pl k
        | None -> ()
        p <- { p with Route = None }
        if s.Knowledge = Fog then p <- observe w (sCur ()) p
        let cur = { sCur () with Player = p }
        let lookup =
            match s.Knowledge with
            | Fog -> fogLookup cur here
            | Omniscient -> planLookup cur here
        // 扱う財が1つも無い町には寄らない（通り過ぎるのはよい）
        let usable t = w.Goods |> List.exists (fun g -> g.IsCargo && (lookup g.Id t).IsSome)
        let aboard = p.Cargo |> Map.map (fun _ c -> c.Qty)
        // 比べる元：積んでいる物を全部ここで売った売上。道筋の得は、これより良くなる分で測る
        let baseline =
            aboard |> Map.toList |> List.sumBy (fun (g, q) -> match cellOf cur g here with Some(c, st) -> Trip.sellRevenue c st q | None -> 0.0)
        // 待つ日にも宿・食事・餌の代金がかかるので、旅はそれより損が小さければ出る価値がある
        let waitCostOf rig = townDayCost w rig priceHere
        // その編成と所持金での一番良い道筋と、その1日あたりの見込み
        let bestPlan (rig: Rig) (money: float) =
            let waitCost = waitCostOf rig
            let fast = Collections.Generic.Dictionary<string, Map<string, Trip.Path>>()
            let slow = Collections.Generic.Dictionary<string, Map<string, Trip.Path>>()
            let get (d: Collections.Generic.Dictionary<_, _>) trailOnly t =
                match d.TryGetValue t with
                | true, x -> x
                | _ ->
                    let x = Trip.shortestPathsBy trailOnly w cur.Result.State rig t
                    d[t] <- x
                    x
            // 町どうしの道は、鉄道を使う道と陸路だけの道のうち「旅費 ＋ 日数 × 待つ1日の費用」の小さい方
            // （鉄道は編成ごと貨車に載せるので、大きな編成ほど運賃が高い）
            let legValue (path: Trip.Path) =
                let c = Trip.costs w rig priceHere path
                c.Fixed - c.FoodCost + path.Days * waitCost
            let shortest t =
                let a = get fast false t
                let b = get slow true t
                a |> Map.map (fun dest pa ->
                    match Map.tryFind dest b with
                    | Some pb when legValue pb < legValue pa -> pb
                    | _ -> pa)
            let plans =
                if Rig.isUsable rig then
                    Route.routes shortest usable here 3 4
                    |> List.map (fun (stops, paths) -> Route.plan w lookup money rig aboard stops paths)
                    |> List.filter (fun pl -> pl.Feasible && pl.Days > 0.0)
                else []
            plans
            |> List.map (fun pl -> pl, (pl.Profit - baseline) / pl.Days)
            |> List.sortByDescending (fun (pl, v) -> v, pl.Stops)
            |> List.tryHead
        let current = bestPlan (rig ()) p.Money
        // 編成の買い替え：次の編成との差（足りない荷馬車と家畜を買い、余る物を売る）をこの町の市場で清算する。
        // 正味の代金の2倍の所持金があり、替えた後の一番良い道筋の1日あたりの見込みが今より良ければ替える。
        let outfits = w.Player.Outfits
        let upgraded =
            match outfits |> List.tryFindIndex (fun x -> x.Id = p.Outfit.Id) with
            | Some i when i + 1 < outfits.Length ->
                let next = outfits[i + 1]
                let ids = Set.union (p.Outfit.Parts |> Map.keys |> Set.ofSeq) (next.Parts |> Map.keys |> Set.ofSeq)
                let deals =
                    [ for id in ids do
                          let n0 = Map.tryFind id p.Outfit.Parts |> Option.defaultValue 0
                          let n1 = Map.tryFind id next.Parts |> Option.defaultValue 0
                          if n1 <> n0 then
                              let q = float (n1 - n0)
                              match cellOf (sCur ()) id here with
                              | Some(c, st) when q < 0.0 -> yield Some(id, q, -(Trip.sellRevenue c st -q), st)
                              | Some(c, st) when st - q >= c.Floor -> yield Some(id, q, Trip.buyCost c st q, st)
                              | _ -> yield None ]
                if deals |> List.forall Option.isSome then
                    let deals = deals |> List.choose id
                    let net = deals |> List.sumBy (fun (_, _, v, _) -> v)
                    let nextRig = Rig.ofOutfit w next
                    let better =
                        p.Money >= 2.0 * net
                        && (match bestPlan nextRig (p.Money - net), current with
                            | Some(_, vn), Some(_, vc) -> vn > vc
                            | Some _, None -> true
                            | None, _ -> false)
                    if better then
                        for id, q, _, st in deals do
                            setStock id here (st - q)
                        let detail =
                            deals
                            |> List.map (fun (id, q, v, _) ->
                                let g = goodOf w id
                                if q > 0.0 then $"{g.Name} {int q} を買う {money v}" else $"{g.Name} {int -q} を売る {money -v}")
                            |> String.concat "・"
                        p <- { p with Money = p.Money - net; Outfit = next }
                        actions.Add($"{next.Name}に替える（{detail}・正味 {money net}）")
                    better
                else false
            | _ -> false
        let rig = rig ()
        let waitCost = waitCostOf rig
        let chosen = if upgraded then bestPlan rig p.Money else current
        match chosen with
        | Some(pl, perDay) when perDay > -waitCost ->
            let ahead =
                [ for k in 1 .. pl.Paths.Length do
                      let part (m: Map<string * int, float>) verb =
                          m |> Map.toList |> List.filter (fun ((_, kk), _) -> kk = k)
                          |> List.map (fun ((g, _), q) -> $"{(goodOf w g).Name} {fmt q}")
                          |> function [] -> [] | xs -> [ String.concat "・" xs + " を" + verb ]
                      let what = part pl.Sells "売る" @ part pl.Buys "買う"
                      yield townName w pl.Stops[k] + (if what.IsEmpty then "" else "で" + String.concat "、" what) ]
                |> String.concat " → "
            actions.Add($"道筋を決める：{ahead}（{fmt pl.Days} 日・見込みの利益 {money (pl.Profit - baseline)}・1日あたり {money perDay}）")
            sellAt pl 0
            buyAndGo pl 0
        | _ ->
            // 待つ：食料と飼料の 30 日分を残して、積荷をここで売る
            let keep = Trip.provisionsPerDay w rig |> List.map (fun (g, d) -> g, 30.0 * d) |> Map.ofList
            let sells =
                [ for KeyValue(g, cg) in p.Cargo do
                      let q = cg.Qty - (Map.tryFind g keep |> Option.defaultValue 0.0)
                      if q > 1e-6 && (cellOf cur g here).IsSome then yield (g, 0), q ]
                |> Map.ofList
            if not sells.IsEmpty then
                sellAt { Stops = [ here ]; Paths = []; LegDays = []; Buys = Map.empty; Sells = sells; BuyEst = Map.empty; Days = 0.0; Fixed = 0.0
                         Freight = 0.0; Revenue = 0.0; Cost = 0.0; Profit = 0.0; Feasible = true } 0
            // 待つ日も宿に泊まって食べ、家畜に餌をやる
            p <- { p with Money = p.Money - waitCost }
            actions.Add($"{townName w here}で待つ（待つより得な旅が無い・宿・食事・餌 {money waitCost}）")
    p, stocks, List.ofSeq actions

/// 1ターン（1日）進める。
let step (w: World) (cache: Collections.Generic.Dictionary<Config, Analysis.ConfigResult>) (s: State) : State * Row =
    let events = Collections.Generic.List<string>()
    let actions = Collections.Generic.List<string>()
    // 1. 史実の日付の出来事（鉄道以外）
    let mutable s = s
    for ch in w.Chains do
        if ch.Rail.IsNone then
            let mutable go = true
            while go do
                let n = Map.tryFind ch.Id s.Config |> Option.defaultValue 0
                if n < ch.Events.Length then
                    let ev = ch.Events[n]
                    let done' = applied w s.Config |> List.map _.Id |> Set.ofList
                    if parseDate ev.Date <= s.Date && ev.Requires |> List.forall done'.Contains then
                        s <- withConfig w cache (advance w ch.Id s) s
                        events.Add($"{ch.Name}：{ev.Name}")
                    else go <- false
                else go <- false
    // 2. 行商人
    let p, stocks, acts = act w s s.Player
    actions.AddRange acts
    s <- { s with Player = p; Stocks = stocks }
    // 3. 町の在庫を1日進める（流れの記録は進める前の在庫で取る）
    let flows = flowsToday w s
    let stocks =
        s.Result.Goods
        |> Map.map (fun g gr ->
            let sys = gr.System
            let arr = sys.Vars |> Array.map (fun v -> s.Stocks[g][v.Substring 2])
            Array.zip (sys.Vars |> Array.map (fun v -> v.Substring 2)) (Market.stepDay sys arr) |> Map.ofArray)
    s <- { s with Stocks = stocks }
    // 4. 鉄道の工事
    let railLog = Collections.Generic.List<string>()
    for ch in w.Chains do
        match ch.Rail with
        | Some rb when s.Date >= parseDate rb.StartDate ->
            let n = Map.tryFind ch.Id s.Config |> Option.defaultValue 0
            if n < ch.Events.Length then
                let ev = ch.Events[n]
                let sat =
                    match ev.CampTown with
                    | Some town ->
                        let xs =
                            [ for KeyValue(g, _) in rb.CampDemand do
                                  match cellOf s g town with
                                  | Some(c, st) -> yield Market.satisfactionAt c st
                                  | None -> yield 0.0 ]
                        if xs.IsEmpty then 1.0 else List.average xs
                    | None -> 1.0
                let v = float rb.MinMilesPerDay + float (rb.MaxMilesPerDay - rb.MinMilesPerDay) * sat
                let built = (Map.tryFind ch.Id s.Built |> Option.defaultValue 0.0) + v
                if built >= float ev.TrackMiles then
                    s <- withConfig w cache (advance w ch.Id s) { s with Built = Map.add ch.Id 0.0 s.Built }
                    events.Add($"{ch.Name}：{ev.Name}（史実 {ev.Date}）")
                    railLog.Add($"{ch.Name} {ev.Name} 完成")
                else
                    s <- { s with Built = Map.add ch.Id built s.Built }
                    let camp = ev.CampTown |> Option.map (townName w) |> Option.defaultValue "—"
                    let satText = sat.ToString("0.00", Globalization.CultureInfo.InvariantCulture)
                    railLog.Add($"{ch.Name}「{ev.Name}」{fmt built}/{fmt (float ev.TrackMiles)} マイル（{fmt v}/日・野営地 {camp} 充足 {satText}）")
        | _ -> ()
    // 5. バッファロー
    let buffalo =
        w.Buffalo |> List.map (fun b -> b.Id, Buffalo.step w s.Result.State b s.Buffalo[b.Id]) |> Map.ofList
    s <- { s with Buffalo = buffalo }
    let where =
        match s.Player.Trip with
        | Some(leg, left) -> $"{townName w leg.From} → {townName w leg.To}（残り {left} 日）"
        | None -> townName w s.Player.Town
    let row =
        { Day = s.Day; Date = s.Date; Where = where; Actions = List.ofSeq actions; Events = List.ofSeq events
          Money = s.Player.Money; Cargo = cargoText w s.Player; Rail = List.ofSeq railLog
          Flows = flows |> List.sortByDescending (fun f -> f.Quantity * float (goodOf w f.Good).BasePrice)
          Prices = prices w s
          Buffalo = s.Buffalo |> Map.map (fun _ v -> v)
          Info =
            if s.Knowledge = Fog then
                let towns = s.Player.Known |> Map.toList |> List.groupBy (fun ((t, _), _) -> t)
                let ages = towns |> List.map (fun (_, xs) -> xs |> List.map (fun (_, k) -> s.Day - k.AsOf) |> List.min)
                if ages.IsEmpty then "—" else $"{towns.Length} 町・平均 {List.averageBy float ages:F0} 日前"
            else "" }
    { s with Date = s.Date.AddDays 1; Day = s.Day + 1; History = List.truncate 90 (s.Stocks :: s.History) }, row

let run (w: World) (knowledge: Knowledge) (date: DateOnly) (town: string) (moneyAtStart: float) (days: int) : Row list =
    let cache = Collections.Generic.Dictionary<Config, Analysis.ConfigResult>(HashIdentity.Structural)
    let s0 = { start w cache date town moneyAtStart with Knowledge = knowledge }
    (s0, [ 1..days ])
    ||> List.mapFold (fun s _ -> let s', row = step w cache s in row, s')
    |> fst
