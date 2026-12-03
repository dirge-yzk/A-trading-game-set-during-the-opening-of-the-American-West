/// 1日を1ターンとして世界を回す（見るための道具。保証には使わない）。
///
/// 1ターンの順番：
///   1. 史実の日付の出来事（鉄道以外の鎖）を済ませる
///   2. 行商人：旅の途中なら1日進む。着いたら売る。町にいれば、荷馬車の買い替えを考え、次の旅を選んで仕入れて出発する
///   3. 町の在庫を1日進める（見えない商人の流れ・在庫の回復・工事の野営地の消費）
///   4. 鉄道の工事を進める（速さは野営地の充足率で決まる）。区間ができたら次の形へ
///   5. バッファローを1日進める
/// 乱数は使わない。何度回しても同じ結果になる。
///
/// 行商人の方針（欲張り）：1日あたりの見込み利益が一番大きい旅を選ぶ。空荷で別の町へ移ってから仕入れる旅も比べる。
/// 行き先の値段は「その日の値段」と「平衡の値段」の安い方で見積もる。
/// 知っていること（Knowledge）：
///   Omniscient … 神の目線。全ての町のその日の在庫と平衡を知っている（比べるための物）
///   Fog        … 戦場の霧。今いる町のその日の値段と、隣の町（道1本でつながる町）の噂だけが入る。
///                噂は「距離 / 噂の速さ」日前の値段（乱数は使わない＝古いことが霧）。一度知った値段は覚えているが古くなる。
///                計画は知っている値段だけで立てる（知らない町へは仕入れに行かない・売りにも行かない）
/// 旅の見込み（1日あたり）が「町で待つ1日の費用（宿・食事・餌）」より悪ければ待つ。少し損をする旅でも、待つより損が小さければ出る。次の編成との差額の2倍の所持金があれば、その町の市場で荷馬車と家畜を売り買いして替える。
module Frontier.Core.Sim

open System
open Frontier.Core.Model
open Frontier.Core.Config

type Cargo = { Good: string; Quantity: float; Cost: float }

type Knowledge =
    | Omniscient
    | Fog
    /// 全ての町のその日の値段を知っている（平衡は知らない）。エージェントの実験用
    | Current

/// 知っている在庫（＝値段）と、それがいつの物か（ターンの番号）
type Known = { Stock: float; AsOf: int }

type Player =
    { Money: float
      Town: string
      /// 今の編成（荷馬車と家畜）
      Outfit: Outfit
      Cargo: Cargo option
      /// 旅の途中なら（計画, 残りの日数）
      Trip: (Trip.Plan * int) option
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
      Info: string
      /// 実験：エージェントの商人の所持金の合計と、所持金が尽きた商人の数
      MerchantMoney: float
      MerchantsBroke: int }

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
      History: Map<string, Map<string, float>> list
      /// 実験：見えない商人をエージェント（行商人と同じ欲張りの判断）にするとき、その商人たち
      Merchants: Player list
      MerchantKnowledge: Knowledge
      /// false なら町どうしの流れを消す（外の市場との流れは残す）
      InnerFlows: bool }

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

/// 戦場の霧の見積もり：今いる町だけその日の在庫、ほかの町は知っている在庫（知らなければ計画に使えない）。
let fogLookup (s: State) (here: string) : Trip.CellLookup =
    fun good town ->
        match cellOf s good town with
        | Some(c, st) when town = here -> Some(c, st)
        | Some(c, _) -> Map.tryFind (town, good) s.Player.Known |> Option.map (fun k -> c, k.Stock)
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
            let r =
                if s.InnerFlows then r
                else
                    let inner (f: Market.Flow) = match f.A, f.B with Market.Inner _, Market.Inner _ -> true | _ -> false
                    { r with Goods = r.Goods |> Map.map (fun _ gr -> { gr with System = Market.restrict (inner >> not) gr.System }) }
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

let private fmt (x: float) = x.ToString("0.0", Globalization.CultureInfo.InvariantCulture)
let private money (x: float) = "$" + x.ToString("0.00", Globalization.CultureInfo.InvariantCulture)

let private cargoText (w: World) (p: Player) =
    match p.Cargo with
    | Some c -> $"{(goodOf w c.Good).Name} {fmt c.Quantity}"
    | None -> "—"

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
          Player = { Money = moneyAtStart; Town = town; Outfit = w.Player.Outfits.Head; Cargo = None; Trip = None; Known = Map.empty }
          Knowledge = Omniscient
          History = []
          Merchants = []
          MerchantKnowledge = Fog
          InnerFlows = true }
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

/// 行商人（またはエージェントの商人）の1日：着いたら売り、編成を考え、次の旅を選んで仕入れて出発する。
/// 町の在庫への売り買いは、返す在庫に書き込む。
let private act (w: World) (s: State) (p0: Player) : Player * Map<string, Map<string, float>> * string list =
    let actions = Collections.Generic.List<string>()
    let mutable p = p0
    let mutable stocks = s.Stocks
    let sCur () = { s with Stocks = stocks }
    match p.Trip with
    | Some(plan, left) when left > 1 -> p <- { p with Trip = Some(plan, left - 1) }
    | Some(plan, _) ->
        // 着いて売る
        p <- { p with Town = plan.Dest; Trip = None }
        match p.Cargo with
        | Some cargo ->
            match cellOf (sCur ()) cargo.Good p.Town with
            | Some(c, st) ->
                let revenue = Trip.sellRevenue c st cargo.Quantity
                stocks <- stocks |> Map.add cargo.Good (stocks[cargo.Good] |> Map.add p.Town (st + cargo.Quantity))
                actions.Add(
                    $"{townName w p.Town}に着き、{(goodOf w cargo.Good).Name} {fmt cargo.Quantity} を売る（平均 {money (revenue / cargo.Quantity)}・売上 {money revenue}・仕入れとの差 {money (revenue - cargo.Cost)}）")
                p <- { p with Money = p.Money + revenue; Cargo = None }
            | None ->
                actions.Add($"{townName w p.Town}に着いたが、{(goodOf w cargo.Good).Name}の市場が無い（積んだまま）")
        | None -> actions.Add($"{townName w p.Town}に着く")
    | None -> ()
    if p.Trip.IsNone && p.Cargo.IsNone then
        // 編成の買い替え：次の編成との差（足りない荷馬車と家畜を買い、余る物を売る）をこの町の市場で清算する。
        // 正味の代金の2倍の所持金があれば替える（残りは運転資金）。
        let outfits = w.Player.Outfits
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
                          match cellOf (sCur ()) id p.Town with
                          | Some(c, st) when q < 0.0 -> yield Some(id, q, -(Trip.sellRevenue c st -q), st)
                          | Some(c, st) when st - q >= c.Floor -> yield Some(id, q, Trip.buyCost c st q, st)
                          | _ -> yield None ]
            if deals |> List.forall Option.isSome then
                let deals = deals |> List.choose id
                let net = deals |> List.sumBy (fun (_, _, v, _) -> v)
                if p.Money >= 2.0 * net then
                    for id, q, _, st in deals do
                        stocks <- stocks |> Map.add id (stocks[id] |> Map.add p.Town (st - q))
                    let detail =
                        deals
                        |> List.map (fun (id, q, v, _) ->
                            let g = goodOf w id
                            if q > 0.0 then $"{g.Name} {int q} を買う {money v}" else $"{g.Name} {int -q} を売る {money -v}")
                        |> String.concat "・"
                    p <- { p with Money = p.Money - net; Outfit = next }
                    actions.Add($"{next.Name}に替える（{detail}・正味 {money net}）")
        | _ -> ()
        // 次の旅を選ぶ：(a) ここで仕入れて出る旅 と (b) 空荷で別の町へ移ってから仕入れる旅 を、
        // 1日あたりの見込み利益（移る日数と費用も入れる）で比べる
        if s.Knowledge = Fog then p <- observe w (sCur ()) p
        let cur = { sCur () with Player = p }
        let lookup origin =
            match s.Knowledge with
            | Fog -> fogLookup cur p.Town
            | Current -> cellOf cur
            | Omniscient -> planLookup cur origin
        let priceHere g =
            match cellOf cur g p.Town with
            | Some(c, st) -> Market.priceAt c st
            | None -> float (goodOf w g).BasePrice
        let rig = Rig.ofOutfit w p.Outfit
        let paths = Trip.shortestPaths w cur.Result.State rig p.Town
        // 待つ日にも宿・食事・餌の代金がかかるので、旅はそれより損が小さければ出る価値がある
        let waitCost = townDayCost w rig priceHere
        let bestFrom (origin: string) (originPaths: Map<string, Trip.Path>) (budget: float) =
            [ for KeyValue(dest, path) in originPaths do
                  if dest <> origin then
                      for g in w.Goods |> List.filter _.IsCargo do
                          match Trip.planWith w (lookup origin) budget rig origin dest path g with
                          | Some pl when pl.Quantity > 1e-6 && pl.Profit > -waitCost * pl.Days -> yield pl
                          | _ -> () ]
            |> List.sortByDescending (fun x -> x.PerDay, x.Dest, x.Good)
            |> List.tryHead
        let direct = bestFrom p.Town paths p.Money |> Option.map (fun pl -> pl.PerDay, None, pl)
        let moves =
            [ for KeyValue(t, mv) in paths do
                  if t <> p.Town then
                      let moveCost = (Trip.costs w rig priceHere mv).Fixed
                      if moveCost < p.Money then
                          let tPaths = Trip.shortestPaths w cur.Result.State rig t
                          match bestFrom t tPaths (p.Money - moveCost) with
                          | Some pl ->
                              let perDay = (pl.Profit - moveCost) / (mv.Days + pl.Days)
                              if perDay > -waitCost then yield perDay, Some(t, mv, moveCost), pl
                          | None -> () ]
        let choice =
            (Option.toList direct @ moves) |> List.sortByDescending (fun (v, _, pl) -> v, pl.Dest, pl.Good) |> List.tryHead
        match choice with
        | None ->
            // 待つ日も宿に泊まって食べ、家畜に餌をやる
            p <- { p with Money = p.Money - waitCost }
            actions.Add($"{townName w p.Town}で待つ（待つより得な旅が無い・宿・食事・餌 {money waitCost}）")
        | Some(_, Some(t, mv, moveCost), pl) ->
            let days = max 1 (int (ceil (mv.Days - 1e-9)))
            let empty = { pl with Origin = p.Town; Dest = t; Quantity = 0.0; Days = mv.Days; FixedCost = moveCost; Profit = -moveCost }
            actions.Add(
                $"{townName w p.Town}から空荷で{townName w t}へ移る（{days} 日・旅費 {money moveCost}）。そこで{(goodOf w pl.Good).Name}を仕入れて{townName w pl.Dest}へ運ぶつもり（見込みの利益 {money pl.Profit}）")
            p <- { p with Money = p.Money - moveCost; Trip = Some(empty, days) }
        | Some(_, None, pl) ->
            match cellOf cur pl.Good p.Town with
            | Some(c, st) ->
                let cost = Trip.buyCost c st pl.Quantity
                let other = pl.FixedCost
                let path = paths[pl.Dest]
                let freight =
                    (path.Legs |> List.sumBy (fun l -> if l.Mode = "rail" then l.Miles else 0.0))
                    * float w.Modes.Rail.PlayerFreightPerLbMile * pl.Quantity * float (goodOf w pl.Good).WeightLb
                stocks <- stocks |> Map.add pl.Good (stocks[pl.Good] |> Map.add p.Town (st - pl.Quantity))
                let days = max 1 (int (ceil (pl.Days - 1e-9)))
                let via = path.Legs |> List.map (fun l -> if l.Mode = "rail" then "鉄道" else "陸路") |> List.distinct |> String.concat "・"
                actions.Add(
                    $"{townName w p.Town}で{(goodOf w pl.Good).Name} {fmt pl.Quantity} を買う（平均 {money (cost / pl.Quantity)}）→ {townName w pl.Dest}へ出発（{via}・{days} 日・旅費 {money (other + freight)}・見込みの利益 {money pl.Profit}）")
                p <-
                    { p with
                        Money = p.Money - cost - other - freight
                        Cargo = Some { Good = pl.Good; Quantity = pl.Quantity; Cost = cost + other + freight }
                        Trip = Some(pl, days) }
            | None -> ()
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
    // 2b. 実験：エージェントの商人（順に動き、前の商人の売り買いを見てから動く）
    if not s.Merchants.IsEmpty then
        let mutable cur = s
        let ms =
            [ for m in s.Merchants do
                  let m', st', _ = act w { cur with Knowledge = s.MerchantKnowledge } m
                  cur <- { cur with Stocks = st' }
                  yield m' ]
        s <- { cur with Merchants = ms }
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
        | Some(pl, left) -> $"{townName w pl.Origin} → {townName w pl.Dest}（残り {left} 日）"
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
            else ""
          MerchantMoney = s.Merchants |> List.sumBy _.Money
          MerchantsBroke = s.Merchants |> List.filter (fun m -> m.Money < 0.0) |> List.length }
    { s with Date = s.Date.AddDays 1; Day = s.Day + 1; History = List.truncate 90 (s.Stocks :: s.History) }, row

/// 実験の設定：見えない商人をエージェントにするとき。
type AgentSetup =
    { Count: int
      Knowledge: Knowledge
      Outfit: string
      Money: float
      /// 町どうしの流れを残すか（false ならエージェントだけが町どうしの物を動かす）
      KeepInnerFlows: bool }

let runWith (w: World) (knowledge: Knowledge) (agents: AgentSetup option) (date: DateOnly) (town: string) (moneyAtStart: float) (days: int) : Row list =
    let cache = Collections.Generic.Dictionary<Config, Analysis.ConfigResult>(HashIdentity.Structural)
    let s0 =
        match agents with
        | None -> { start w cache date town moneyAtStart with Knowledge = knowledge }
        | Some a ->
            let s = start w cache date town moneyAtStart
            let s =
                if a.KeepInnerFlows then s
                else
                    cache.Clear()
                    // 町どうしの流れを消した系に組み直す（在庫は流れのある平衡から始める＝それまでの世界）
                    { (withConfig w cache s.Config { s with InnerFlows = false }) with Stocks = s.Stocks }
            let towns = s.Result.State.Towns |> Set.toList
            let outfit = w.Player.Outfits |> List.find (fun o -> o.Id = a.Outfit)
            { s with
                Knowledge = knowledge
                MerchantKnowledge = a.Knowledge
                Merchants =
                  [ for i in 0 .. a.Count - 1 ->
                        { Money = a.Money; Town = towns[i % towns.Length]; Outfit = outfit; Cargo = None; Trip = None; Known = Map.empty } ] }
    (s0, [ 1..days ])
    ||> List.mapFold (fun s _ -> let s', row = step w cache s in row, s')
    |> fst

let run (w: World) (knowledge: Knowledge) (date: DateOnly) (town: string) (moneyAtStart: float) (days: int) : Row list =
    let cache = Collections.Generic.Dictionary<Config, Analysis.ConfigResult>(HashIdentity.Structural)
    let s0 = { start w cache date town moneyAtStart with Knowledge = knowledge }
    (s0, [ 1..days ])
    ||> List.mapFold (fun s _ -> let s', row = step w cache s in row, s')
    |> fst
