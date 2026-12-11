/// 人や AI が行商人を動かすための操作（ボットの代わり）。
///
/// 世界の規則は Sim と同じ（1日の進め方は Sim.stepWith、食べる・届ける・噂・新聞・電信は Sim の関数）。
/// 行商人に見えるのは、プレイヤーが知りうることだけ：今いる町の値段、覚えている値段（新聞・電信・前に寄った町）と噂、
/// 地図と道、自分の持ち物。町の在庫・平衡・これから起きる出来事は見せない。
///
/// 町にいる間の操作（売り買い・新聞・電信・編成の買い替え・運送の引き受け・預ける）は日を使わない。
/// 日を使うのは「出発する」（着くまで進む）と「待つ」だけ。
module Frontier.Core.Game

open System
open System.Text
open Frontier.Core.Model
open Frontier.Core.Sim

let startDate = DateOnly(1865, 7, 1)
let endDate = DateOnly(1872, 1, 1)

type Session =
    { World: World
      Cache: Collections.Generic.Dictionary<Config.Config, Analysis.ConfigResult>
      mutable State: State }

let private inv = Globalization.CultureInfo.InvariantCulture
let private num (x: float) = x.ToString((if abs x < 0.1 then "0.####" else "0.##"), inv)
let private lb (x: float) = x.ToString("0", inv) + " lb"
let private ds (d: DateOnly) = d.ToString("yyyy-MM-dd", inv)
let private dayDate (day: int) = startDate.AddDays day

/// 新しいゲーム：1865-07-01 にオマハから、霧の中で、全ての仕組みあり。出来事の時期と強さは種で決まる
let newGame (w: World) (seed: int) (moneyAtStart: float) : Session * string list =
    let cache = Collections.Generic.Dictionary<Config.Config, Analysis.ConfigResult>(HashIdentity.Structural)
    let s0 = withSeed w seed { Sim.start w cache startDate "omaha" moneyAtStart with Knowledge = Fog; Features = allFeatures }
    let p, heard = observe w s0 s0.Player
    { World = w; Cache = cache; State = { s0 with Player = p } }, heard

let isOver (g: Session) = g.State.Date >= endDate || g.State.Player.Retired.IsSome

let private here (g: Session) = g.State.Player.Town

let private priceAt (g: Session) (town: string) (good: string) =
    match cellOf g.State good town with
    | Some(c, st) -> Some(Market.priceAt c st)
    | None -> None

let private priceHereOrBase (g: Session) (good: string) =
    priceAt g (here g) good |> Option.defaultValue (float (goodOf g.World good).BasePrice)

let private cargoLb (g: Session) =
    let p = g.State.Player
    (p.Cargo |> Map.toList |> List.sumBy (fun (id, c) -> c.Qty * float (goodOf g.World id).WeightLb)) + (p.Consign |> List.sumBy _.Lb)

let private rigNow (g: Session) = currentRig g.World g.State.Date g.State.Player

/// 財を Id か名前で探す
let private findGood (g: Session) (key: string) =
    g.World.Goods |> List.tryFind (fun x -> x.Id = key || x.Name = key)

/// 町を Id か名前で探す
let private findTown (g: Session) (key: string) =
    g.World.Towns |> List.tryFind (fun t -> t.Id = key || t.Name = key) |> Option.map _.Id

/// 1日進める。旅の途中なら1日歩いて食べ、着けば荷を届けて噂を聞く。町にいれば宿に泊まる（宿・食事・家畜の餌）
let private playerActor : Actor =
    fun w s p ->
        if p.Retired.IsSome then p, s.Stocks, []
        else
            match p.Trip with
            | Some(leg, left) ->
                let p, ate = eatDay w s.Date p
                let p = if p.Stored.IsSome then { p with Stats = { p.Stats with RailOnlyDays = p.Stats.RailOnlyDays + 1 } } else p
                if left > 1 then { p with Trip = Some(leg, left - 1) }, s.Stocks, ate
                else
                    let p = { p with Town = leg.To; Trip = None; Stats = { p.Stats with Visited = p.Stats.Visited.Add leg.To } }
                    let p, delivered = deliverHere w s.Day p
                    let p, heard = observe w s p
                    let rumor = if heard.IsEmpty then [] else [ "噂を聞く：" + String.concat "／" heard ]
                    p, s.Stocks, ate @ [ $"{townName w p.Town}に着く" ] @ delivered @ rumor
            | None ->
                let priceHere good =
                    match cellOf s good p.Town with
                    | Some(c, st) -> Market.priceAt c st
                    | None -> float (goodOf w good).BasePrice
                let cost = townDayCost w (currentRig w s.Date p) priceHere
                let p = { p with Money = p.Money - cost }
                let p, heard = observe w s p
                p, s.Stocks, [ $"{townName w p.Town}に泊まる {money cost}" ] @ (if heard.IsEmpty then [] else [ "噂を聞く：" + String.concat "／" heard ])

let private advanceDay (g: Session) =
    let s, row = stepWith playerActor g.World g.Cache g.State
    g.State <- s
    row.Actions

/// 結果：表示する文と、ゲームの状態を変えたか（変えた操作だけ記録に残す）
type Outcome = { Text: string; Changed: bool }

let private ok (sb: StringBuilder) = { Text = sb.ToString(); Changed = true }
let private info (sb: StringBuilder) = { Text = sb.ToString(); Changed = false }
let private fail (msg: string) = { Text = "できない：" + msg; Changed = false }

let private grassWord (x: float) = if x >= 0.9 then "草あり" elif x >= 0.4 then "草は少し" elif x > 0.0 then "草は枯れかけ" else "草なし（雪の下）"

// ───────── 見る（日を使わない・記録しない） ─────────

let status (g: Session) : Outcome =
    let w, s, p = g.World, g.State, g.State.Player
    let sb = StringBuilder()
    let line (x: string) = sb.AppendLine x |> ignore
    line $"■ {ds (s.Date)}　ゲームの終わり：{ds (endDate.AddDays(-1))}"
    let grass = grazingOf w s.Date
    let back = daysUntilGrassOf w s.Date
    let grassNote =
        if grass >= 0.5 then ""
        else $"・草が戻る（家畜の飼料が普段どおりになる）までおよそ {back} 日（{ds (s.Date.AddDays back)} ごろ）。それまでは旅でも町でも、草の無い分の飼料が要る"
    line $"季節：{s.Date.Month} 月・{grassWord grass}{grassNote}"
    match p.Retired with
    | Some(e, worth) when s.Date >= endDate -> line $"1871 年が終わった：資産 {money worth}・結末「{e.Name}」{e.Text}"
    | Some(e, worth) -> line $"引退した：資産 {money worth}・結末「{e.Name}」{e.Text}"
    | None -> ()
    match p.Trip with
    | Some(leg, left) -> line $"旅の途中：{townName w leg.From} → {townName w leg.To}（あと {left} 日）"
    | None -> line $"いる所：{townName w p.Town}（{p.Town}）"
    line $"所持金：{money p.Money}　資産（所持金＋積荷と編成をここで売った額＋土地を売った手取り＋軍の保証金）：{money (netWorth w s p)}"
    let rig = rigNow g
    match p.Stored with
    | Some st -> line $"編成：{p.Outfit.Name} を {townName w st.Town} に預けている（今日の預け賃 {money (storedCostOn w s.Date st)}・冬は干し草の分が増える。旅の間は旅費に、町にいる間は泊まる費用に入っている）。今は人と積荷だけで鉄道に乗る（貨車1両 {lb (float rig.CapacityLb)} まで）"
    | None ->
        let parts = p.Outfit.Parts |> Map.toList |> List.map (fun (id, n) -> (goodOf w id).Name + " " + string n) |> String.concat "・"
        line $"編成：{p.Outfit.Name}（{parts}）"
        line $"  積める重さ {lb (float rig.CapacityLb)}・陸路の速さ（今の季節）{num (float rig.MilesPerDay)} マイル/日"
    let perDay = Trip.provisionsPerDay w rig
    line ("  旅の1日に食べる物：" + (perDay |> List.map (fun (id, q) -> $"{(goodOf w id).Name}（{id}）{num q}") |> String.concat "・")
          + $"　（積荷から食べる。足りなければ道中で基準の値段の {num w.Player.RoadsideMarkup} 倍で買う）")
    let priceHere = priceHereOrBase g
    if p.Trip.IsNone then line $"  この町に泊まる1日の費用（宿・食事・家畜の飼料）：{money (townDayCost w rig priceHere)}"
    line $"積荷：{lb (cargoLb g)} / {lb (float rig.CapacityLb)}"
    for KeyValue(id, c) in p.Cargo do
        let gd = goodOf w id
        line $"  {gd.Name}（{id}）{num c.Qty} {gd.Unit}・{lb (c.Qty * float gd.WeightLb)}・仕入れの平均 {money (if c.Qty > 0.0 then c.Cost / c.Qty else 0.0)}"
    if not p.Lots.IsEmpty then
        line ("町の土地：" + (p.Lots |> Map.toList |> List.map (fun (t, h) -> $"{townName w t} {h.Count} 区画") |> String.concat "・") + "（lots で値段）")
    for c in p.Army do
        line $"軍の契約 {c.Id}：{townName w c.Town}へ {(goodOf w c.Good).Name} {num c.Delivered}/{num c.Qty}・期限 {ds (dayDate c.DueDay)}・保証金 {money c.Bond}"
    for c in p.Consign do
        line $"  運送の荷：{(goodOf w c.Good).Name} {num c.Qty}（{lb c.Lb}）を {townName w c.To} へ・期限 {ds (startDate.AddDays(c.DueDay))}・届けたときの残りの報酬 {money c.FeeLeft}"
    if p.Trip.IsNone then
        line ""
        line $"■ {townName w p.Town} の市場（今の値段。買うほど上がり、売るほど下がる。quote で量ごとの代金を見る）"
        for gd in w.Goods do
            match priceAt g p.Town gd.Id with
            | Some pr ->
                let kind = if gd.IsCargo then "" else "（編成の部品）"
                line $"  {gd.Name}（{gd.Id}）{kind}：{money pr} / {gd.Unit}・{num (float gd.WeightLb)} lb"
            | None -> ()
        match Map.tryFind p.Town s.LotValue with
        | Some v -> line $"  町の土地：1区画 {money v}（lots で詳しく）"
        | None -> ()
        let news = w.Services.News
        let svc =
            [ if List.contains p.Town news.NewspaperTowns then yield $"新聞あり（{money (float news.NewspaperPrice)}）"
              if (telegraphOffices w s.Result.State).Contains p.Town then yield $"電信局あり（1通 {money (float news.TelegraphPerTown)}）" ]
        if not svc.IsEmpty then line ("  " + String.concat "・" svc)
    info sb

/// 覚えている値段（新聞・電信・寄った町）と噂
let known (g: Session) : Outcome =
    let w, s, p = g.World, g.State, g.State.Player
    let sb = StringBuilder()
    let line (x: string) = sb.AppendLine x |> ignore
    line "■ 覚えている値段（その時点の値段。今は変わっているかもしれない）"
    let byTown = p.Known |> Map.toList |> List.groupBy (fun ((t, _), _) -> t) |> List.sortBy fst
    for town, xs in byTown do
        if town <> p.Town || p.Trip.IsSome then
            let exact = xs |> List.filter (fun (_, k) -> k.Exact)
            let rumors = xs |> List.filter (fun (_, k) -> not k.Exact)
            if not exact.IsEmpty then
                let age = exact |> List.map (fun (_, k) -> s.Day - k.AsOf) |> List.min
                let items =
                    [ for (t, gid), k in exact do
                          match cellOf s gid t with
                          | Some(c, _) when (goodOf w gid).IsCargo -> yield $"{(goodOf w gid).Name}（{gid}）{money (Market.priceAt c k.Stock)}"
                          | _ -> () ]
                line ($"{townName w town}（{town}）・{age} 日前：" + String.concat "・" items)
            if not rumors.IsEmpty then
                let items =
                    [ for (t, gid), k in rumors do
                          match cellOf s gid t with
                          | Some(c, _) ->
                              let word = if k.Stock < c.Normal then "高い" else "安い"
                              yield $"{(goodOf w gid).Name}が{word}（{s.Day - k.AsOf} 日前）"
                          | None -> () ]
                line ($"{townName w town}（{town}）の噂：" + String.concat "・" items)
    if byTown.IsEmpty then line "（まだ何も知らない）"
    line "噂は「その財がその町の普段の値段より 1 割以上高い／安い」という話で、数字は分からない（「N 日前」は噂が届くのにかかった日数で、道のりで決まる）。"
    info sb

let private pathsFrom (g: Session) (mode: string) =
    let w, s, p = g.World, g.State, g.State.Player
    let rig = rigNow g
    let pm =
        if p.Stored.IsSome then Trip.RailOnly
        else
            match mode with
            | "trail" -> Trip.TrailOnly
            | "rail" -> Trip.RailOnly
            | _ -> Trip.AnyMode
    Trip.shortestPathsBy pm w { travelState w s with TrailClosed = Trip.closedOn w s.Date rig } rig p.Town

/// 旅の間に食べる物の合計（日ごとの季節で数える。秋から冬へは草が減って穀物が増える）
let private foodForTrip (g: Session) (days: int) =
    let w, s, p = g.World, g.State, g.State.Player
    [ for d in 0 .. days - 1 do yield! Trip.provisionsPerDay w (currentRig w (s.Date.AddDays d) p) ]
    |> List.groupBy fst
    |> List.map (fun (id, xs) -> id, xs |> List.sumBy snd)

/// 旅費（食料を除く）と鉄道の運賃、水の重さ、日数
let private tripCost (g: Session) (path: Trip.Path) =
    let w = g.World
    let rig = rigNow g
    let days = max 1 (int (ceil (path.Days - 1e-9)))
    let c = Trip.costs w rig (priceHereOrBase g) { path with Days = float days }
    let perLb = c.RailMiles * float w.Modes.Rail.PlayerFreightPerLbMile
    days, c.Fixed - c.FoodCost + perLb * cargoLb g, c.WaterLb, perLb

let routes (g: Session) (mode: string) : Outcome =
    let w, s, p = g.World, g.State, g.State.Player
    if p.Trip.IsSome then fail "旅の途中" else
    let sb = StringBuilder()
    let line (x: string) = sb.AppendLine x |> ignore
    let rig = rigNow g
    let modeText = match mode with "trail" -> "陸路だけ" | "rail" -> "鉄道だけ" | _ -> "鉄道が通っていれば鉄道（編成ごと乗る）"
    line $"■ {townName w p.Town} から行ける町（{modeText}。今日出発したとき）"
    for dest, path in pathsFrom g mode |> Map.toList |> List.sortBy (fun (_, x) -> x.Days) do
        if dest <> p.Town then
            let days, cost, water, perLb = tripCost g path
            let via =
                path.Legs
                |> List.map (fun l ->
                    let m = if l.Mode = "rail" then "鉄道" else "陸路"
                    $"{townName w l.To}（{m} {num l.Miles} mi）")
                |> String.concat " → "
            let food = foodForTrip g days |> List.map (fun (id, q) -> $"{id} {num q}") |> String.concat "・"
            let what = if p.Stored.IsSome then "人の運賃・預け賃・運賃" else "家畜の餌・摩耗・身の回り・運賃"
            let perCwt = if perLb > 0.0 then $"・積荷 100 lb ごとに運賃 +{money (perLb * 100.0)}" else ""
            line ($"{townName w dest}（{dest}）：{days} 日・旅費 {money cost}（{what}。食料は別）{perCwt}・食料 {food}" + (if water > 0.0 then $"・水 {lb water}" else "")
                  + (if cargoLb g + water > float rig.CapacityLb + 1e-6 then "（今の積荷と水では積める重さを越える）" else ""))
            line $"    道：{via}"
    let closed = Trip.closedOn w s.Date rig
    if not closed.IsEmpty then
        line ("今の季節にこの編成で通れない陸路：" + (w.Routes |> List.filter (fun r -> closed.Contains r.Id) |> List.map (fun r -> $"{townName w r.A}〜{townName w r.B}") |> String.concat "・"))
    line "go <町> [any|trail|rail] で出発する。旅費は出発のときに払う。食料は積荷から食べる。"
    line "鉄道の運賃は「編成の重さ＋今の積荷の重さ」で決まる。旅費は今の積荷で出しているので、この後に買い足すと「積荷 100 lb ごと」の分だけ上がる。"
    line "食料は旅の日ごとの季節で数えている（秋から冬へは草が減るので、家畜の穀物が日ごとに増える）。"
    if p.Stored.IsSome then line "編成を預けている間の預け賃は、旅の間は旅費に、町にいる間は泊まる費用に入っている。"
    info sb

let quote (g: Session) (goodKey: string) (qty: float) : Outcome =
    match findGood g goodKey with
    | None -> fail $"財 {goodKey} が無い"
    | Some gd ->
        match cellOf g.State gd.Id (here g) with
        | None -> fail $"{townName g.World (here g)}には {gd.Name} の市場が無い"
        | Some(c, st) ->
            let sb = StringBuilder()
            let canBuy = max 0.0 (st - c.Floor)
            if qty <= canBuy then
                let v = Trip.buyCost c st qty
                sb.AppendLine $"{gd.Name} {num qty} を買う：{money v}（平均 {money (v / qty)}）" |> ignore
            else sb.AppendLine $"{gd.Name} {num qty} を買う：できない（この町の在庫で買えるのは {num canBuy} まで）" |> ignore
            let r = Trip.sellRevenue c st qty
            sb.AppendLine $"{gd.Name} {num qty} を売る：{money r}（平均 {money (r / qty)}）" |> ignore
            info sb

/// 今の編成から next に替えるときの部品の売り買い（部品ごとに Ok(財, 量, 代金, 今の在庫) か、できない理由）
let private outfitDeals (g: Session) (next: Outfit) =
    let w, s, p = g.World, g.State, g.State.Player
    let ids = Set.union (p.Outfit.Parts |> Map.keys |> Set.ofSeq) (next.Parts |> Map.keys |> Set.ofSeq)
    [ for pid in ids do
          let n0 = Map.tryFind pid p.Outfit.Parts |> Option.defaultValue 0
          let n1 = Map.tryFind pid next.Parts |> Option.defaultValue 0
          if n1 <> n0 then
              let q = float (n1 - n0)
              match cellOf s pid p.Town with
              | Some(c, st) when q < 0.0 -> yield Ok(pid, q, -(Trip.sellRevenue c st -q), st)
              | Some(c, st) when st - q >= c.Floor -> yield Ok(pid, q, Trip.buyCost c st q, st)
              | Some _ -> yield Error $"{(goodOf w pid).Name} がここでは足りない"
              | None -> yield Error $"{townName w p.Town}には {(goodOf w pid).Name} の市場が無い" ]

let outfits (g: Session) : Outcome =
    let w, s, p = g.World, g.State, g.State.Player
    let sb = StringBuilder()
    let line (x: string) = sb.AppendLine x |> ignore
    line "■ 編成（荷馬車と家畜。替えるときは、この町の市場で足りない部品を買い、余る部品を売る）"
    for o in w.Player.Outfits do
        let rig = Trip.inSeason w s.Date (Rig.ofOutfit w o)
        let parts = o.Parts |> Map.toList |> List.map (fun (id, n) -> $"{(goodOf w id).Name} {n}") |> String.concat "・"
        let food = Trip.provisionsPerDay w rig |> List.map (fun (id, q) -> $"{id} {num q}") |> String.concat "・"
        let mark =
            if o.Id = p.Outfit.Id then "（今の編成）"
            elif p.Stored.IsSome then ""
            else
                match outfitDeals g o |> List.tryPick (function Error e -> Some e | _ -> None) with
                | Some e -> $"（ここでは替えられない：{e}）"
                | None -> ""
        line $"{o.Id}{mark}：{o.Name}（{parts}）・積める {lb (float rig.CapacityLb)}・陸路 {num (float rig.MilesPerDay)} マイル/日（今の季節）・旅の1日 {food}"
    if p.Outfit.Id.EndsWith "-part" || not (w.Player.Outfits |> List.exists (fun o -> o.Id = p.Outfit.Id)) then
        line $"今の編成：{p.Outfit.Name}"
    line "outfit <id> で替える（代金はこの町の値段で清算。部品の市場が無い町では替えられない）。"
    info sb

let offers (g: Session) : Outcome =
    let w, s, p = g.World, g.State, g.State.Player
    if p.Trip.IsSome then fail "旅の途中" else
    let sb = StringBuilder()
    let os = offersAt w s p.Town
    if os.IsEmpty then sb.AppendLine "この町には運送の依頼が無い" |> ignore
    else
        sb.AppendLine "■ 運送の依頼（荷主の荷を運ぶ。前金は引き受けたとき、残りは届けたとき。期限を過ぎるとその日に荷主が荷を引き取り、前金を返して弁償）" |> ignore
        for o in os |> List.sortBy (fun o -> o.To, o.Good) do
            sb.AppendLine $"{o.To}/{o.Good}：{(goodOf w o.Good).Name} 最大 {num o.Qty}（{lb (o.Qty * o.LbPerUnit)}）を {townName w o.To} へ・{o.DeadlineDays} 日以内・報酬 1単位 {money o.FeePerUnit}（前金 {num (o.Advance * 100.0)}%%）" |> ignore
        sb.AppendLine "accept <行き先/財> [量] で引き受ける（例 accept denver/flour 20）。" |> ignore
    info sb

// ───────── する（町の中・日を使わない） ─────────

let private inTown (g: Session) =
    if isOver g then Some "ゲームは終わった"
    elif g.State.Player.Trip.IsSome then Some "旅の途中"
    else None

let private setStock (g: Session) good town v =
    let s = g.State
    g.State <- { s with Stocks = s.Stocks |> Map.add good (s.Stocks[good] |> Map.add town v) }

let buy (g: Session) (goodKey: string) (qty: float) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
    match findGood g goodKey with
    | None -> fail $"財 {goodKey} が無い"
    | Some gd when not gd.IsCargo -> fail $"{gd.Name} は編成の部品（outfit で替える）"
    | Some gd ->
        match cellOf g.State gd.Id (here g) with
        | None -> fail $"{townName g.World (here g)}には {gd.Name} の市場が無い"
        | Some(c, st) ->
            if qty <= 0.0 then fail "量は正の数で"
            elif st - qty < c.Floor then fail $"{gd.Name} はここで {num (max 0.0 (st - c.Floor))} までしか買えない"
            else
                let v = Trip.buyCost c st qty
                let p = g.State.Player
                let cap = float (rigNow g).CapacityLb
                if v > p.Money + 1e-9 then fail $"代金 {money v} が所持金 {money p.Money} より多い"
                elif cargoLb g + qty * float gd.WeightLb > cap + 1e-6 then
                    fail $"積みきれない：積荷 {lb (cargoLb g)} ＋ {lb (qty * float gd.WeightLb)} > 積める重さ {lb cap}"
                else
                    setStock g gd.Id (here g) (st - qty)
                    let p = putCargo { p with Money = p.Money - v } gd.Id qty v
                    let ration = Trip.provisionsPerDay g.World (rigNow g) |> List.exists (fun (id, _) -> id = gd.Id)
                    let p = if ration then p else { p with Stats = { p.Stats with HauledLb = p.Stats.HauledLb + qty * float gd.WeightLb } }
                    g.State <- { g.State with Player = p }
                    let sb = StringBuilder()
                    sb.AppendLine $"{gd.Name} {num qty} を買った：{money v}（平均 {money (v / qty)}）。所持金 {money p.Money}・積荷 {lb (cargoLb g)} / {lb (float (rigNow g).CapacityLb)}" |> ignore
                    ok sb

let sell (g: Session) (goodKey: string) (qty: float option) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
    match findGood g goodKey with
    | None -> fail $"財 {goodKey} が無い"
    | Some gd ->
        let p = g.State.Player
        match Map.tryFind gd.Id p.Cargo, cellOf g.State gd.Id (here g) with
        | None, _ -> fail $"{gd.Name} を積んでいない"
        | _, None -> fail $"{townName g.World (here g)}には {gd.Name} の市場が無い"
        | Some cg, Some(c, st) ->
            let q = match qty with Some q -> min q cg.Qty | None -> cg.Qty
            if q <= 0.0 then fail "量は正の数で"
            else
                let p, q, basis = takeCargo p gd.Id q
                let r = Trip.sellRevenue c st q
                setStock g gd.Id (here g) (st + q)
                let p = { p with Money = p.Money + r }
                g.State <- { g.State with Player = p }
                let sb = StringBuilder()
                sb.AppendLine $"{gd.Name} {num q} を売った：{money r}（平均 {money (r / q)}・仕入れとの差 {money (r - basis)}）。所持金 {money p.Money}" |> ignore
                ok sb

let newspaper (g: Session) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        let news = w.Services.News
        if not (List.contains p.Town news.NewspaperTowns) then fail $"{townName w p.Town}では新聞を売っていない"
        elif p.Money < float news.NewspaperPrice then fail "所持金が足りない"
        else
            let p, msg = buyNewspaper w s p
            g.State <- { s with Player = p }
            let sb = StringBuilder()
            sb.AppendLine msg |> ignore
            sb.AppendLine "値段は known で見る（新聞の値段は、町から届くまでの日数だけ古い）。" |> ignore
            ok sb

let telegraph (g: Session) (townKeys: string list) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        let offices = telegraphOffices w s.Result.State
        if not (offices.Contains p.Town) then fail $"{townName w p.Town}には電信局が無い"
        else
            let towns = townKeys |> List.map (fun k -> k, findTown g k)
            match towns |> List.tryFind (fun (_, t) -> match t with Some t -> not (offices.Contains t) || t = p.Town | None -> true) with
            | Some(k, _) ->
                let names = offices |> Set.toList |> List.filter (fun t -> t <> p.Town) |> List.map (fun t -> townName w t + "（" + t + "）") |> String.concat "・"
                fail $"{k} には問い合わせられない（電信局のある町：{names}）"
            | None ->
                let ts = towns |> List.choose snd
                let fee = float w.Services.News.TelegraphPerTown * float ts.Length
                if ts.IsEmpty then fail "問い合わせる町を書く"
                elif p.Money < fee then fail "所持金が足りない"
                else
                    let p, msg = askTelegraph w s p ts
                    g.State <- { s with Player = p }
                    let sb = StringBuilder()
                    sb.AppendLine msg |> ignore
                    sb.AppendLine "値段は known で見る（前日の値段）。" |> ignore
                    ok sb

let changeOutfit (g: Session) (id: string) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        match w.Player.Outfits |> List.tryFind (fun o -> o.Id = id) with
        | None -> fail $"編成 {id} が無い（outfits で一覧）"
        | Some _ when p.Stored.IsSome -> fail "編成を預けている（retrieve で受け取ってから）"
        | Some next when next.Id = p.Outfit.Id -> fail "今の編成と同じ"
        | Some next ->
            let deals = outfitDeals g next
            match deals |> List.tryPick (function Error e -> Some e | _ -> None) with
            | Some e -> fail e
            | None ->
                let deals = deals |> List.choose (function Ok d -> Some d | _ -> None)
                let net = deals |> List.sumBy (fun (_, _, v, _) -> v)
                if net > p.Money + 1e-9 then fail $"正味の代金 {money net} が所持金 {money p.Money} より多い"
                else
                    for pid, q, _, st in deals do setStock g pid p.Town (st - q)
                    g.State <- { g.State with Player = { p with Money = p.Money - net; Outfit = next } }
                    let detail =
                        deals
                        |> List.map (fun (pid, q, v, _) -> if q > 0.0 then $"{(goodOf w pid).Name} {int q} を買う {money v}" else $"{(goodOf w pid).Name} {int -q} を売る {money -v}")
                        |> String.concat "・"
                    let sb = StringBuilder()
                    sb.AppendLine $"{next.Name}に替えた（{detail}・正味 {money net}）。所持金 {money (p.Money - net)}" |> ignore
                    ok sb

/// key：「行き先/財」（offers の一覧の左の名前。町と財は Id か名前）
let accept (g: Session) (key: string) (qty: float option) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        let os = offersAt w s p.Town
        let found =
            match key.Split('/') with
            | [| t; gk |] ->
                match findTown g t, findGood g gk with
                | Some town, Some gd -> os |> List.tryFind (fun o -> o.To = town && o.Good = gd.Id)
                | _ -> None
            | _ -> None
        match found with
        | None -> fail $"依頼 {key} は今この町に無い（offers で一覧。「行き先/財」で書く。例 denver/flour）"
        | Some o ->
            let q = match qty with Some q -> min q o.Qty | None -> o.Qty
            let room = float (rigNow g).CapacityLb - cargoLb g
            if q <= 0.0 then fail "量は正の数で"
            elif q * o.LbPerUnit > room + 1e-6 then fail $"積めない：{lb (q * o.LbPerUnit)} > 空き {lb room}（量を減らす：最大 {num (max 0.0 room / o.LbPerUnit)}）"
            else
                let fee = q * o.FeePerUnit
                let a = fee * o.Advance
                let c = { Id = o.Id; Good = o.Good; To = o.To; Qty = q; Lb = q * o.LbPerUnit; FeeLeft = fee - a; Advance = a; DueDay = s.Day + o.DeadlineDays }
                let p =
                    { p with
                        Money = p.Money + a
                        Consign = p.Consign @ [ c ]
                        Taken = p.Taken.Add((p.Town, o.To, o.Good), s.Day + w.Services.Freight.OfferWindowDays)
                        Stats = { p.Stats with HauledLb = p.Stats.HauledLb + c.Lb; ConsignFees = p.Stats.ConsignFees + a } }
                g.State <- { s with Player = p }
                let sb = StringBuilder()
                sb.AppendLine $"運送を引き受けた：{(goodOf w o.Good).Name} {num q}（{lb c.Lb}）を {townName w o.To} へ・期限 {ds (startDate.AddDays(c.DueDay))}・前金 {money a}・残り {money (fee - a)}" |> ignore
                ok sb

let store (g: Session) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        if p.Stored.IsSome then fail "もう預けている"
        else
            let st = storeAt w s.Date p.Town p.Outfit (priceHereOrBase g)
            g.State <- { s with Player = { p with Stored = Some st } }
            let sb = StringBuilder()
            sb.AppendLine $"{p.Outfit.Name}を{townName w p.Town}に預けた（1日 {money st.CostPerDay}・草の無い日は最大 {money st.WinterExtraPerDay} 増える）。これからは人と積荷だけで鉄道に乗る（貨車1両 {lb (float w.Services.RailTravel.CarloadLb)} まで・人の運賃 {money (float w.Services.RailTravel.PassengerFarePerMile)}/マイル）。編成はこの町でしか受け取れない。" |> ignore
            ok sb

let retrieve (g: Session) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        match p.Stored with
        | None -> fail "預けていない"
        | Some st when st.Town <> p.Town -> fail $"編成は {townName w st.Town} に預けてある"
        | Some _ ->
            g.State <- { s with Player = { p with Stored = None } }
            let sb = StringBuilder()
            sb.AppendLine $"{p.Outfit.Name}を受け取った" |> ignore
            ok sb

let retire (g: Session) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        if not p.Consign.IsEmpty then fail "運送の荷を届けてから"
        elif not p.Army.IsEmpty then fail "軍の契約を果たしてから（保証金が預けたまま）"
        else
            let sb = StringBuilder()
            for KeyValue(id, _) in p.Cargo do
                if (cellOf g.State id p.Town).IsSome then
                    let o = sell g id None
                    sb.Append o.Text |> ignore
            let p = g.State.Player
            let worth = netWorth w g.State p
            let e = endingOf w worth
            g.State <- { g.State with Player = { p with Retired = Some(e, worth) } }
            sb.AppendLine $"引退した：資産 {money worth}・結末「{e.Name}」{e.Text}" |> ignore
            ok sb

// ───────── お金の使い道：町の土地と軍の納入契約 ─────────

let private lotSpecOf (g: Session) town = g.World.Investments.Lots.Towns |> List.tryFind (fun lt -> lt.Town = town)

/// 町の土地：この町の区画の値段と、持っている区画
let lots (g: Session) : Outcome =
    let w, s, p = g.World, g.State, g.State.Player
    let sb = StringBuilder()
    let line (x: string) = sb.AppendLine x |> ignore
    let spec = w.Investments.Lots
    line $"■ 町の土地（区画）。買うときは今の値段、売るときは {num (spec.SellDiscount * 100.0)}%% 引き（周旋屋の手数料と、急いで売る分）。1つの町で {spec.MaxPerTown} 区画まで"
    line "  値段は町の景気で動く：鉄道の線路の終点（工事の野営地）になると上がり、終点が先へ移ると下がる。町が育つ出来事（鉄道の乗り換え・支線）で上がる。"
    line "  変わり目のあと、値段は1か月ほどかけて新しい水準へ寄っていく。"
    match p.Trip, Map.tryFind p.Town s.LotValue with
    | None, Some v -> line $"{townName w p.Town}：1区画 {money v}（売れば {money (v * (1.0 - spec.SellDiscount))}）。buylot [数] で買う・selllot [数] で売る"
    | None, None ->
        if (lotSpecOf g p.Town).IsSome then line $"{townName w p.Town}：まだ区画の売り出しが無い（町ができていない）"
        else line $"{townName w p.Town}：区画の売り買いは無い（砦や鉱山の町など）"
    | Some _, _ -> ()
    if p.Lots.IsEmpty then line "持っている区画は無い"
    else
        line "持っている区画（値段は代理人の手紙で分かる今の値段）："
        for KeyValue(t, h) in p.Lots do
            let v = Map.tryFind t s.LotValue |> Option.defaultValue 0.0
            line $"  {townName w t}（{t}）{h.Count} 区画・買った代金 {money h.Cost}・今の値段 1区画 {money v}・売れば合わせて {money (float h.Count * v * (1.0 - spec.SellDiscount))}"
    let all = w.Investments.Lots.Towns |> List.map _.Town |> List.map (fun t -> $"{townName w t}（{t}）" + (if t = p.Town && p.Trip.IsNone then "＝ここ" else ""))
    line ("区画を売り買いできる町：" + String.concat "・" all + "（その町にいるときだけ売り買いできる。町ができる前は売り出しが無い）")
    info sb

let buyLot (g: Session) (n: int) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        match Map.tryFind p.Town s.LotValue with
        | None -> fail $"{townName w p.Town}では区画を売っていない（lots で一覧）"
        | Some v ->
            let have = Map.tryFind p.Town p.Lots |> Option.defaultValue { Count = 0; Cost = 0.0 }
            let maxN = w.Investments.Lots.MaxPerTown
            if n < 1 then fail "数は 1 以上"
            elif have.Count + n > maxN then fail $"1つの町で {maxN} 区画まで（今 {have.Count} 区画）"
            elif float n * v > p.Money + 1e-9 then fail $"代金 {money (float n * v)} が所持金 {money p.Money} より多い"
            else
                let cost = float n * v
                g.State <- { s with Player = { p with Money = p.Money - cost; Lots = p.Lots.Add(p.Town, { Count = have.Count + n; Cost = have.Cost + cost }) } }
                let sb = StringBuilder()
                sb.AppendLine $"{townName w p.Town}の区画を {n} 買った（1区画 {money v}・合わせて {money cost}）。持っている区画 {have.Count + n}。所持金 {money (p.Money - cost)}" |> ignore
                ok sb

let sellLot (g: Session) (n: int option) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        match Map.tryFind p.Town p.Lots, lotSalePrice w s p.Town with
        | None, _ -> fail $"{townName w p.Town}の区画は持っていない"
        | _, None -> fail $"{townName w p.Town}では区画を売れない"
        | Some h, Some per ->
            let n = defaultArg n h.Count
            if n < 1 || n > h.Count then fail $"売れるのは 1〜{h.Count} 区画"
            else
                let got = float n * per
                let basis = h.Cost * float n / float h.Count
                let lots = if n = h.Count then p.Lots.Remove p.Town else p.Lots.Add(p.Town, { Count = h.Count - n; Cost = h.Cost - basis })
                g.State <- { s with Player = { p with Money = p.Money + got; Lots = lots } }
                let sb = StringBuilder()
                sb.AppendLine $"{townName w p.Town}の区画を {n} 売った（1区画 {money per}・合わせて {money got}・買った代金との差 {money (got - basis)}）。所持金 {money (p.Money + got)}" |> ignore
                ok sb

/// 軍の納入契約：今の入札と、結んでいる契約
let army (g: Session) : Outcome =
    let w, s, p = g.World, g.State, g.State.Player
    let a = w.Investments.Army
    let sb = StringBuilder()
    let line (x: string) = sb.AppendLine x |> ignore
    line $"■ 軍の納入契約（プラット管区）。駐屯地へ決まった量の物を期限までに納める。結ぶときに保証金（契約の額の {num (a.BondShare * 100.0)}%%）を預ける。"
    line "  納めるたびにその分の代金を受け取り、全て納めたら保証金が返る。期限までに納め切れなければ保証金は没収（納めた分の代金はそのまま）。"
    line $"  結べるのは、その駐屯地の町か、本部の{townName w a.HqTown}（{a.HqTown}）。納めるのは駐屯地の町で（supply）。"
    let open' = armyLettings w s |> List.filter (fun l -> l.DueDay < (endDate.DayNumber - startDate.DayNumber) && not (p.ArmySigned.Contains l.Id))
    let beyondEnd = armyLettings w s |> List.exists (fun l -> l.DueDay >= (endDate.DayNumber - startDate.DayNumber))
    if open'.IsEmpty && beyondEnd then line "今、出ている入札は無い（期限がゲームの終わりより後になる入札は出さない）"
    elif open'.IsEmpty then line "今、出ている入札は無い（入札は駐屯地ごとに 3 か月おき）"
    else
        line "今の入札："
        for l in open' do
            let gd = goodOf w l.Good
            line $"  {l.Id}：{l.Post.Name}へ {gd.Name}（{l.Good}）{num l.Qty} {gd.Unit}（{lb (l.Qty * float gd.WeightLb)}）・1単位 {money l.Price}・契約の額 {money (l.Qty * l.Price)}・保証金 {money l.Bond}・納める期限 {ds (dayDate l.DueDay)}・結べるのは {ds (dayDate l.OpenUntil)} まで"
        line ("sign <入札> で結ぶ（例 sign " + open'.Head.Id + "）。")
    if not p.Army.IsEmpty then
        line "結んでいる契約："
        for c in p.Army do
            let gd = goodOf w c.Good
            line $"  {c.Id}：{townName w c.Town}（{c.Town}）へ {gd.Name} {num c.Delivered}/{num c.Qty} 納めた・1単位 {money c.Price}・保証金 {money c.Bond}・期限 {ds (dayDate c.DueDay)}"
    info sb

let sign (g: Session) (id: string) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        let a = w.Investments.Army
        match armyLettings w s |> List.tryFind (fun l -> l.Id = id) with
        | None -> fail $"入札 {id} は今は無い（army で一覧）"
        | Some _ when p.ArmySigned.Contains id -> fail "その入札はもう結んだ"
        | Some l when l.DueDay >= endDate.DayNumber - startDate.DayNumber -> fail "その入札の期限はゲームの終わりより後"
        | Some l when p.Town <> l.Post.Town && p.Town <> a.HqTown -> fail $"結べるのは {townName w l.Post.Town} か {townName w a.HqTown}"
        | Some l when l.Bond > p.Money + 1e-9 -> fail $"保証金 {money l.Bond} が所持金 {money p.Money} より多い"
        | Some l ->
            let c = { Id = l.Id; Town = l.Post.Town; Good = l.Good; Qty = l.Qty; Delivered = 0.0; Price = l.Price; Bond = l.Bond; DueDay = l.DueDay }
            g.State <- { s with Player = { p with Money = p.Money - l.Bond; Army = p.Army @ [ c ]; ArmySigned = p.ArmySigned.Add l.Id } }
            let gd = goodOf w l.Good
            let sb = StringBuilder()
            sb.AppendLine $"契約を結んだ：{l.Post.Name}へ {gd.Name} {num l.Qty} {gd.Unit} を {ds (dayDate l.DueDay)} までに・1単位 {money l.Price}。保証金 {money l.Bond} を預けた。所持金 {money (p.Money - l.Bond)}" |> ignore
            ok sb

let supply (g: Session) (id: string) (qty: float option) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        match p.Army |> List.tryFind (fun c -> c.Id = id) with
        | None -> fail $"契約 {id} は結んでいない（army で一覧）"
        | Some c when c.Town <> p.Town -> fail $"納めるのは {townName w c.Town}"
        | Some c ->
            let have = Map.tryFind c.Good p.Cargo |> Option.map _.Qty |> Option.defaultValue 0.0
            let left = c.Qty - c.Delivered
            let q = min left (min have (defaultArg qty left))
            if q <= 1e-9 then fail $"積荷に {(goodOf w c.Good).Name} が無い"
            else
                let p, q, basis = takeCargo p c.Good q
                let pay = q * c.Price
                let delivered = c.Delivered + q
                // 量は表示が小数 2 桁なので、表示で揃って見える差（0.005 未満）は納め終えたとみなす
                let finished = delivered >= c.Qty - 0.005
                let army' = if finished then p.Army |> List.filter (fun x -> x.Id <> id) else p.Army |> List.map (fun x -> if x.Id = id then { x with Delivered = delivered } else x)
                let money' = p.Money + pay + (if finished then c.Bond else 0.0)
                g.State <- { s with Player = { p with Money = money'; Army = army'; Stats = { p.Stats with HauledLb = p.Stats.HauledLb + q * float (goodOf w c.Good).WeightLb } } }
                let sb = StringBuilder()
                sb.AppendLine $"{(goodOf w c.Good).Name} {num q} を納めた：代金 {money pay}（仕入れ {money basis}）・{num delivered}/{num c.Qty}" |> ignore
                if finished then sb.AppendLine $"契約を果たした。保証金 {money c.Bond} が返った" |> ignore
                sb.AppendLine $"所持金 {money money'}" |> ignore
                ok sb

// ───────── 日を使う ─────────

let private finish (g: Session) (sb: StringBuilder) =
    if g.State.Date >= endDate && g.State.Player.Retired.IsNone then
        let p = g.State.Player
        let worth = netWorth g.World g.State p
        let e = endingOf g.World worth
        g.State <- { g.State with Player = { p with Retired = Some(e, worth) } }
        sb.AppendLine $"■ 1871 年が終わった。資産 {money worth}・結末「{e.Name}」{e.Text}" |> ignore

let go (g: Session) (townKey: string) (mode: string) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        let w, s, p = g.World, g.State, g.State.Player
        match findTown g townKey with
        | None -> fail $"町 {townKey} が無い"
        | Some dest when dest = p.Town -> fail "もうその町にいる"
        | Some dest ->
            let rig = rigNow g
            if p.Stored.IsNone && not (Rig.isUsable rig) then fail "この編成では動けない（家畜か荷馬車が無い）"
            else
            match Map.tryFind dest (pathsFrom g mode) with
            | None -> fail $"今は {townName w dest} へ行く道が無い（routes で一覧。冬に閉じる陸路・雪で止まった鉄道・預けているときは鉄道だけ）"
            | Some path ->
                let days, cost, water, _ = tripCost g path
                let load = cargoLb g
                if load + water > float rig.CapacityLb + 1e-6 then
                    fail ($"重すぎる：積荷 {lb load}" + (if water > 0.0 then $"＋水 {lb water}" else "") + $" > 積める重さ {lb (float rig.CapacityLb)}")
                elif cost > p.Money + 1e-9 then fail $"旅費 {money cost} が所持金 {money p.Money} より多い"
                else
                    let sb = StringBuilder()
                    let line (x: string) = sb.AppendLine x |> ignore
                    // 食料が足りるか
                    let short =
                        foodForTrip g days
                        |> List.choose (fun (id, need) ->
                            let have = match Map.tryFind id p.Cargo with Some c -> c.Qty | None -> 0.0
                            if have + 1e-9 < need then Some $"{(goodOf w id).Name} {num (need - have)}" else None)
                    let via = path.Legs |> List.map (fun l -> if l.Mode = "rail" then "鉄道" else "陸路") |> List.distinct |> String.concat "・"
                    line $"{ds (s.Date)} {townName w p.Town} を出発 → {townName w dest}（{via}・{days} 日・旅費 {money cost}）"
                    if not short.IsEmpty then line ($"  食料が足りない分は道中で基準の値段の {num w.Player.RoadsideMarkup} 倍で買うことになる：" + String.concat "・" short)
                    let p =
                        { p with
                            Money = p.Money - cost
                            Trip = Some({ From = p.Town; To = dest; Days = path.Days }, days)
                            Stats = { p.Stats with Miles = p.Stats.Miles + (path.Legs |> List.sumBy _.Miles); IdleDays = 0 } }
                    g.State <- { s with Player = p }
                    // 道中で食料を買った分はまとめて書く
                    let mutable shortDays = 0
                    let mutable shortCost = 0.0
                    while g.State.Player.Trip.IsSome && g.State.Date < endDate do
                        let m0 = g.State.Player.Money
                        let acts = advanceDay g
                        // その日の出来事は、日が進んだ後の日付で書く（着いた日＝status の日付。締め切りと同じ数え方）
                        let d = g.State.Date
                        let bought, other = acts |> List.partition (fun a -> a.Contains "道中で")
                        if not bought.IsEmpty then
                            shortDays <- shortDays + 1
                            shortCost <- shortCost + (if other |> List.exists (fun a -> a.Contains "届ける" || a.Contains "遅れた" || a.Contains "期限が過ぎた") then 0.0 else m0 - g.State.Player.Money)
                        for a in other do line $"{ds d} {a}"
                    if shortDays > 0 then line $"（食料か飼料が足りず、{shortDays} 日は道中で割高に買った：合わせて 約 {money shortCost}）"
                    finish g sb
                    if not (isOver g) then line $"所持金 {money g.State.Player.Money}（status で町の様子、known で覚えている値段）"
                    ok sb

let wait (g: Session) (days: int) : Outcome =
    match inTown g with
    | Some m -> fail m
    | None ->
        if days < 1 || days > 365 then fail "日数は 1〜365"
        else
            let sb = StringBuilder()
            let m0 = g.State.Player.Money
            let mutable last = []
            let events = Collections.Generic.List<string>()
            let mutable n = 0
            let lodging = $"{townName g.World (here g)}に泊まる"
            while n < days && g.State.Date < endDate do
                let acts = advanceDay g
                last <- acts |> List.filter (fun a -> a.StartsWith "噂")
                // 泊まった費用と噂のほか（契約の期限切れ・保証金の没収など）は日付を付けて全部書く
                for a in acts do
                    if not (a.StartsWith "噂" || a.StartsWith lodging) then events.Add $"{ds g.State.Date} {a}"
                n <- n + 1
            sb.AppendLine $"{townName g.World (here g)}で {n} 日待った（宿・食事・家畜の餌 合わせて {money (m0 - g.State.Player.Money)}）。今日は {ds (g.State.Date)}" |> ignore
            for a in events do sb.AppendLine a |> ignore
            for a in last do sb.AppendLine a |> ignore
            finish g sb
            ok sb

let help () =
    """■ 操作（町の中の操作は日を使わない。日を使うのは go と wait だけ）
  status                 今日の様子：所持金・編成・積荷・この町の市場の値段
  known                  覚えている他の町の値段（新聞・電信・寄った町）と噂
  routes [any|trail|rail] 行ける町・日数・旅費・道
  quote <財> <量>        この町で買う代金・売る代金（量が多いほど1単位あたり不利）
  buy <財> <量>          買う（積荷に積む。食料と飼料も積荷）
  sell <財> [量]         売る（量を書かなければ全部）
  go <町> [any|trail|rail] 出発して着くまで進む（旅費は出発のときに払う。途中の町には寄らずに通り過ぎる）
  wait <日数>            町に泊まって待つ（1日ごとに宿・食事・家畜の餌がかかる）
  newspaper              新聞を買う（新聞のある町で）：多くの町の値段が少し古い物として入る
  telegraph <町> ...     電信で問い合わせる（電信局のある町どうしで）：前日の値段
  offers / accept <行き先/財> [量]  運送の依頼を見る・引き受ける（例 accept denver/flour 20）
  outfits / outfit <id>  編成の一覧・替える
  store / retrieve       編成を町に預けて人と積荷だけ鉄道で動く・受け取る
  lots / buylot [数] / selllot [数]  町の土地（区画）を見る・買う・売る
  army / sign <入札> / supply <契約> [量]  軍の納入契約を見る・結ぶ・納める
  retire                 引退する（資産で結末が決まる）
  help                   この一覧
財と町は Id（例 flour、denver）か名前で書く。"""

// ───────── 途中の状態の保存（再生を速くするため） ─────────

/// 保存する状態（解析の結果は世界の形から作り直す。出来事は種から引き直す）
type Snapshot =
    { Date: DateOnly
      Day: int
      Config: Config.Config
      Stocks: Map<string, Map<string, float>>
      Buffalo: Map<string, float>
      Built: Map<string, float>
      Player: Player
      Knowledge: Knowledge
      History: Map<string, Map<string, float>> list
      RailHistory: (Config.Config * Map<string, float>) list
      Features: Features
      Seed: int
      LotValue: Map<string, float>
      LotBoom: Map<string, float> }

open System.Text.Json
open System.Text.Json.Serialization

let private snapshotOptions : JsonSerializerOptions =
    let o = JsonFSharpOptions.Default().ToJsonSerializerOptions()
    o.NumberHandling <- JsonNumberHandling.AllowNamedFloatingPointLiterals
    o

let toSnapshot (g: Session) : Snapshot =
    let s = g.State
    { Date = s.Date; Day = s.Day; Config = s.Config; Stocks = s.Stocks; Buffalo = s.Buffalo; Built = s.Built; Player = s.Player
      Knowledge = s.Knowledge; History = s.History; RailHistory = s.RailHistory; Features = s.Features; Seed = s.Seed
      LotValue = s.LotValue; LotBoom = s.LotBoom }

let ofSnapshot (w: World) (x: Snapshot) : Session =
    let cache = Collections.Generic.Dictionary<Config.Config, Analysis.ConfigResult>(HashIdentity.Structural)
    let state =
        { Date = x.Date; Day = x.Day; Config = x.Config; Result = resultOf w cache x.Config; Stocks = x.Stocks; Buffalo = x.Buffalo; Built = x.Built
          Player = x.Player; Knowledge = x.Knowledge; History = x.History; RailHistory = x.RailHistory; Features = x.Features
          Shocks = drawShocks w x.Seed; Seed = x.Seed; LotValue = x.LotValue; LotBoom = x.LotBoom }
    { World = w; Cache = cache; State = state }

/// key：どの記録（操作の列）・どのデータとプログラムの状態か。違えば使わない
let writeSnapshot (path: string) (key: string) (g: Session) =
    let tmp = path + ".tmp"
    use f = IO.File.Create tmp
    use z = new IO.Compression.GZipStream(f, IO.Compression.CompressionLevel.Fastest)
    let bytes = Text.Encoding.UTF8.GetBytes(key + "\n")
    z.Write(bytes, 0, bytes.Length)
    JsonSerializer.Serialize<Snapshot>(z :> IO.Stream, toSnapshot g, snapshotOptions)
    z.Dispose()
    f.Dispose()
    IO.File.Move(tmp, path, true)

let tryReadSnapshot (path: string) (w: World) : (string * Session) option =
    if not (IO.File.Exists path) then None
    else
        try
            use f = IO.File.OpenRead path
            use z = new IO.Compression.GZipStream(f, IO.Compression.CompressionMode.Decompress)
            use ms = new IO.MemoryStream()
            z.CopyTo ms
            let all = ms.ToArray()
            let nl = Array.IndexOf(all, byte '\n')
            let key = Text.Encoding.UTF8.GetString(all, 0, nl)
            let x = JsonSerializer.Deserialize<Snapshot>(ReadOnlySpan<byte>(all, nl + 1, all.Length - nl - 1), snapshotOptions)
            Some(key, ofSnapshot w x)
        with _ -> None
