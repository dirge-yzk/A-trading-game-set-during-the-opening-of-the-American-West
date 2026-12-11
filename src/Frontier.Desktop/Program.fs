module Frontier.Desktop.Program

open System
open System.IO
open System.Text.Json
open System.Security.Cryptography
open System.Collections.Generic
open Avalonia
open Avalonia.Controls
open Avalonia.Controls.ApplicationLifetimes
open Avalonia.Layout
open Avalonia.Media
open Avalonia.Controls.Shapes
open Avalonia.Themes.Fluent
open Frontier.Core
open Frontier.Core.Model

let brush s = SolidColorBrush(Color.Parse s)
let money (v: float) = sprintf "$%.2f" v
let text size value = TextBlock(Text = value, FontSize = size, TextWrapping = TextWrapping.Wrap, Foreground = brush "#40382B")
let button value action =
    let b = Button(Content = value, Margin = Thickness(0., 3.), Foreground = brush "#40382B", Background = brush "#F2EAD6")
    b.Click.Add(fun _ -> action ())
    b

// Persist data only; the compiled economic functions are rebuilt on load.
type SaveGame =
    { Version: int
      DataHash: string
      Date: DateOnly
      Day: int
      Config: Config.Config
      Stocks: Map<string, Map<string, float>>
      Buffalo: Map<string, float>
      Built: Map<string, float>
      Player: Sim.Player
      History: Map<string, Map<string, float>> list
      RailHistory: (Config.Config * Map<string, float>) list
      Shocks: Sim.ShockRun list
      Log: string list }

type MainWindow() as this =
    inherit Window(Title = "西部の行商人", Width = 1280., Height = 820., MinWidth = 900., MinHeight = 650.)
    let dataDir = Path.Combine(AppContext.BaseDirectory, "data")
    let world = Data.load dataDir
    let dataHash =
        Directory.GetFiles(dataDir, "*.json")
        |> Array.sort
        |> Array.map (fun path -> Path.GetFileName path + ":" + Convert.ToHexString(SHA256.HashData(File.ReadAllBytes path)))
        |> String.concat ";"
    let savePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FrontierTrader", "save.json")
    let cache = Dictionary<Config.Config, Analysis.ConfigResult>(HashIdentity.Structural)
    let mutable state = { Sim.start world cache (DateOnly(1865, 7, 1)) "omaha" 300. with Knowledge = Sim.Fog; Shocks = Sim.drawShocks world 1 }
    let mutable selected = state.Player.Town
    let mutable history: string list = []
    let mutable railReport = ""
    let mutable message = "オマハから旅を始める。"
    let mutable refresh = fun () -> ()
    let name id = world.Towns |> List.find (fun t -> t.Id = id) |> fun t -> t.Name
    let quantity id = state.Player.Cargo |> Map.tryFind id |> Option.map (fun c -> c.Qty) |> Option.defaultValue 0.
    let price id = Sim.cellOf state id state.Player.Town |> Option.map (fun (c,s) -> Market.priceAt c s) |> Option.defaultValue 0.
    let weight () = (world.Goods |> List.sumBy (fun g -> quantity g.Id * float g.WeightLb)) + (state.Player.Consign |> List.sumBy (fun c -> c.Lb))
    let rig () = Sim.currentRig world state.Player
    let report msg =
        message <- msg
        history <- List.truncate 30 ((string state.Date + "  " + msg) :: history)
        refresh ()
    let trade id q buy =
        match Sim.cellOf state id state.Player.Town with
        | Some(c, stock) when Double.IsFinite q && q > 0. ->
            let g = world.Goods |> List.find (fun g -> g.Id = id)
            let old: Sim.Cargo = state.Player.Cargo |> Map.tryFind id |> Option.defaultValue { Qty = 0.; Cost = 0. }
            let valid = if buy then q <= stock - c.Floor && weight () + q * float g.WeightLb <= float (rig ()).CapacityLb else q <= old.Qty && stock + q <= c.Ceil
            if not valid then report "在庫・積載容量・保有量の制限を超えています。"
            else
                let value = if buy then Trip.buyCost c stock q else Trip.sellRevenue c stock q
                if not (Double.IsFinite value) || (buy && value > state.Player.Money) then report "資金不足または無効な取引です。"
                else
                    let nextQty = if buy then old.Qty + q else old.Qty - q
                    let nextCost = if buy then old.Cost + value else old.Cost * nextQty / old.Qty
                    let cargo = if nextQty < 1e-9 then state.Player.Cargo.Remove id else state.Player.Cargo.Add(id, { Qty = nextQty; Cost = nextCost })
                    let p = { state.Player with Cargo = cargo; Money = state.Player.Money + (if buy then -value else value) }
                    state <- { state with Player = p; Stocks = state.Stocks.Add(id, state.Stocks[id].Add(p.Town, stock + (if buy then -q else q))) }
                    report (g.Name + (if buy then " 購入 " else " 売却 ") + money value)
        | _ -> report "取引できません。"
    let tick () =
        let manual _ (s: Sim.State) (p: Sim.Player) = p, s.Stocks, []
        let next, row = Sim.stepWith manual world cache state
        state <- next
        railReport <- String.concat "\n" row.Rail
        String.concat " / " row.Events
    let wait () =
        let cost = Sim.townDayCost world (rig ()) price
        if state.Player.Money < cost then report "滞在費が不足しています。"
        else
            state <- { state with Player = { state.Player with Money = state.Player.Money - cost } }
            let events = tick ()
            report ("1日滞在 " + money cost + " " + events)
    let market = StackPanel(Spacing = 5.)
    let towns = StackPanel(Spacing = 3.)
    let status = text 15. ""
    let detail = text 14. ""
    let map = Canvas(Width = 660., Height = 330., Background = brush "#DED0AF")
    let marketInfo = StackPanel(Spacing = 6.)
    let ledger = text 13. ""
    let contracts = StackPanel(Spacing = 6.)
    let equipment = StackPanel(Spacing = 6.)
    let mutable retired = false
    let log = text 13. ""
    let header = text 24. "西部の行商人  /  FRONTIER TRADER"
    let routeInfo = text 14. ""
    let plan () =
        let mode = if state.Player.Stored.IsSome then Trip.RailOnly else Trip.AnyMode
        Trip.shortestPathsBy mode world (Sim.travelState state) (rig ()) state.Player.Town |> Map.tryFind selected
    let getNews (wire: bool) =
        let svc = world.Services.News
        let st = state.Result.State
        let offices = Sim.telegraphOffices world st
        let here = state.Player.Town
        let allowed = if wire then selected <> here && offices.Contains here && offices.Contains selected else List.contains here svc.NewspaperTowns
        let cost = if wire then float svc.TelegraphPerTown else float svc.NewspaperPrice
        if not allowed || state.Player.Money < cost then report "情報サービスが利用できないか、資金が不足しています。"
        else
            let lags = if wire then Map.ofList [selected, 1] else Sim.newsLag world st here
            let mutable known = state.Player.Known
            for KeyValue(t, lag) in lags do
                if t <> here then
                    match List.tryItem (max 0 (lag - 1)) state.History with
                    | Some past ->
                        for KeyValue(g, stocks) in past do
                            match Map.tryFind t stocks with
                            | Some stock ->
                                let day = state.Day - lag
                                match Map.tryFind (t,g) known with
                                | Some old when old.AsOf > day -> ()
                                | _ -> known <- known.Add((t,g), { Stock = stock; AsOf = day; Exact = true })
                            | None -> ()
                    | None -> ()
            let p = state.Player
            state <- { state with Player = { p with Known = known; Money = p.Money - cost; Stats = { p.Stats with InfoSpent = p.Stats.InfoSpent + cost } } }
            report ((if wire then "電信 " else "新聞 ") + money cost)
    let accept (o: Frontier.Core.Route.Offer) q =
        if not (Double.IsFinite q) || q <= 0. || q > o.Qty || weight () + q * o.LbPerUnit > float (rig ()).CapacityLb then report "受注数量・積載容量を確認してください。"
        else
            let p = state.Player
            let fee = q * o.FeePerUnit
            let advance = fee * o.Advance
            let c: Sim.Consignment = { Id = o.Id; Good = o.Good; To = o.To; Qty = q; Lb = q * o.LbPerUnit; FeeLeft = fee - advance; Advance = advance; DueDay = state.Day + o.DeadlineDays }
            state <- { state with Player = { p with Money = p.Money + advance; Consign = c :: p.Consign; Taken = p.Taken.Add((p.Town,o.To,o.Good),state.Day + world.Services.Freight.OfferWindowDays); Stats = { p.Stats with ConsignFees = p.Stats.ConsignFees + advance; HauledLb = p.Stats.HauledLb + c.Lb } } }
            report ("運送受注：" + name o.To + " 前金 " + money advance)
    let settle () =
        let p = state.Player
        let due, rest = p.Consign |> List.partition (fun c -> c.To = p.Town)
        let mutable cash = 0.
        let mutable doneCount = 0
        let mutable lateCount = 0
        for c in due do
            if state.Day <= c.DueDay then
                cash <- cash + c.FeeLeft
                doneCount <- doneCount + 1
            else
                let good = world.Goods |> List.find (fun g -> g.Id = c.Good)
                cash <- cash - c.Advance - c.Qty * float good.BasePrice * world.Services.Freight.LatePenaltyShare
                lateCount <- lateCount + 1
        state <- { state with Player = { p with Money = p.Money + cash; Consign = rest; Stats = { p.Stats with ConsignDone = p.Stats.ConsignDone + doneCount; ConsignLate = p.Stats.ConsignLate + lateCount; ConsignFees = p.Stats.ConsignFees + cash } } }
        if due.IsEmpty then "" else " / 契約精算 " + money cash
    let changeOutfit (outfit: Outfit) =
        let p = state.Player
        let nextRig = Rig.ofOutfit world outfit
        if p.Stored.IsSome || not (Rig.isUsable nextRig) || weight () > float nextRig.CapacityLb then report "新しい編成では積荷を運べません。"
        else
            let ids = Set.union (p.Outfit.Parts |> Map.keys |> Set.ofSeq) (outfit.Parts |> Map.keys |> Set.ofSeq)
            let mutable stocks = state.Stocks
            let mutable cash = p.Money
            let mutable valid = true
            for id in ids do
                let old = p.Outfit.Parts |> Map.tryFind id |> Option.defaultValue 0
                let next = outfit.Parts |> Map.tryFind id |> Option.defaultValue 0
                let q = float (next - old)
                if q <> 0. then
                    match Sim.cellOf state id p.Town with
                    | Some(c,stock) when stock-q >= c.Floor && stock-q <= c.Ceil ->
                        cash <- cash + (if q > 0. then -(Trip.buyCost c stock q) else Trip.sellRevenue c stock (-q))
                        stocks <- stocks.Add(id, stocks[id].Add(p.Town, stock-q))
                    | _ -> valid <- false
            if not valid || cash < 0. || not (Double.IsFinite cash) then report "必要な家畜・荷馬車、または資金が不足しています。"
            else
                state <- { state with Stocks = stocks; Player = { p with Outfit = outfit; Money = cash } }
                report ("編成を変更：" + outfit.Name)
    let toggleStorage () =
        let p = state.Player
        match p.Stored with
        | Some st when st.Town = p.Town ->
            if weight () > float (Rig.ofOutfit world p.Outfit).CapacityLb then report "積荷が編成の容量を超えています。"
            else
                state <- { state with Player = { p with Stored = None } }
                report "編成を受け取った。"
        | Some st -> report ("編成は " + name st.Town + " に預けられています。")
        | None ->
            let rail = world.Routes |> List.exists (fun r -> state.Result.State.RailOpen.Contains r.Id && (r.A = p.Town || r.B = p.Town))
            let fee = Sim.liveryCost world p.Outfit price
            if not rail || weight () > float world.Services.RailTravel.CarloadLb then report "この町では編成を預けて鉄道旅行できません。"
            else
                state <- { state with Player = { p with Stored = Some { Town = p.Town; CostPerDay = fee } } }
                report ("編成を預けた。1日 " + money fee)
    let save () =
        try
            let s = state
            let snapshot: SaveGame =
                { Version = 1; DataHash = dataHash; Date = s.Date; Day = s.Day; Config = s.Config; Stocks = s.Stocks; Buffalo = s.Buffalo
                  Built = s.Built; Player = s.Player; History = s.History; RailHistory = s.RailHistory; Shocks = s.Shocks; Log = history }
            let json = JsonSerializer.Serialize(snapshot, Data.jsonOptions)
            Directory.CreateDirectory(Path.GetDirectoryName savePath) |> ignore
            File.WriteAllText(savePath + ".tmp", json)
            File.Move(savePath + ".tmp", savePath, true)
            report "ゲームを保存した。"
        with ex -> report ("保存できません：" + ex.Message)
    let load () =
        try
            let v = JsonSerializer.Deserialize<SaveGame>(File.ReadAllText savePath, Data.jsonOptions)
            if v.Version <> 1 || v.DataHash <> dataHash then failwith "セーブのバージョンまたは仕様データが異なります。"
            if v.Day < 0 || v.Player.Trip.IsSome || v.Player.Route.IsSome || not (Double.IsFinite v.Player.Money) then failwith "セーブ状態が不正です。"
            if not (Config.isReachable world v.Config) then failwith "世界の構成が不正です。"
            let result = Analysis.run world v.Config
            if not (result.State.Towns.Contains v.Player.Town) then failwith "現在地が不正です。"
            for KeyValue(g,gr) in result.Goods do
                for cell in gr.System.Cells do
                    let stock = v.Stocks[g][cell.Town]
                    if not (Double.IsFinite stock) || stock < cell.Floor - 1e-8 || stock > cell.Ceil + 1e-8 then failwith "市場在庫が不正です。"
            let next = { state with Date = v.Date; Day = v.Day; Config = v.Config; Result = result; Stocks = v.Stocks; Buffalo = v.Buffalo; Built = v.Built; Player = v.Player; History = v.History; RailHistory = v.RailHistory; Shocks = v.Shocks }
            cache[v.Config] <- result
            state <- next
            history <- v.Log
            selected <- state.Player.Town
            retired <- state.Player.Retired.IsSome
            railReport <- ""
            report "ゲームを読み込んだ。"
        with ex -> report ("読み込めません：" + ex.Message)
    let retire () =
        if not state.Player.Consign.IsEmpty then report "受注中の運送契約を完了してください。"
        else
            let worth = Sim.netWorth world state state.Player
            let ending = Sim.endingOf world worth
            retired <- true
            state <- { state with Player = { state.Player with Retired = Some(ending,worth) } }
            report ("引退：" + ending.Name + " " + money worth + " / " + ending.Text)
    let travel () =
        match plan () with
        | Some path when selected <> state.Player.Town ->
            let days = max 1 (int (ceil path.Days))
            let costs = Trip.costs world (rig ()) price { path with Days = float days }
            let fee = costs.Fixed - costs.FoodCost + costs.RailMiles * float world.Modes.Rail.PlayerFreightPerLbMile * weight ()
            let provisions = Trip.provisionsPerDay world (rig ()) |> List.groupBy fst |> List.map (fun (g,xs) -> g, float days * List.sumBy snd xs)
            if provisions |> List.exists (fun (g,q) -> quantity g + 1e-9 < q) then report "食料・飼料が不足しています。市場で補給してください。"
            elif weight () + costs.WaterLb > float (rig ()).CapacityLb then report "水を積む容量が不足しています。"
            elif fee > state.Player.Money then report "旅費が不足しています。"
            else
                let mutable cargo = state.Player.Cargo
                for g,q in provisions do
                    if q > 0. then
                        let c = cargo[g]
                        let left = max 0. (c.Qty - q)
                        cargo <- if left < 1e-9 then cargo.Remove g else cargo.Add(g, { Qty = left; Cost = c.Cost * left / c.Qty })
                state <- { state with Player = { state.Player with Cargo = cargo; Money = state.Player.Money - fee } }
                let events = [ for _ in 1..days do yield tick () ] |> List.filter (String.IsNullOrWhiteSpace >> not)
                state <- { state with Player = { state.Player with Town = selected; Stats = { state.Player.Stats with Visited = state.Player.Stats.Visited.Add selected; Miles = state.Player.Stats.Miles + List.sumBy (fun (l: Trip.LegUse) -> l.Miles) path.Legs } } }
                let settled = settle ()
                report (name selected + " に到着（" + string days + "日） " + String.concat " / " events + settled)
        | _ -> report "移動先を選択してください。"
    do
        this.Background <- brush "#E9DFC8"
        let root = DockPanel(Margin = Thickness(16.))
        let top = StackPanel(Spacing = 6., Margin = Thickness(0.,0.,0.,12.))
        top.Children.Add header
        top.Children.Add status
        let saveButtons = StackPanel(Orientation = Orientation.Horizontal, Spacing = 8.)
        saveButtons.Children.Add(button "保存" save)
        saveButtons.Children.Add(button "読込" load)
        top.Children.Add saveButtons
        DockPanel.SetDock(top, Dock.Top)
        root.Children.Add top
        let bottom = Border(Background = brush "#D8C9A9", Padding = Thickness(12.), Child = log)
        DockPanel.SetDock(bottom, Dock.Bottom)
        root.Children.Add bottom
        let grid = Grid(ColumnDefinitions = ColumnDefinitions("250,*,400"))
        let left = StackPanel(Spacing = 8., Margin = Thickness(8.))
        left.Children.Add(text 19. "街道・目的地")
        left.Children.Add(ScrollViewer(Content = towns, MaxHeight = 480.))
        left.Children.Add routeInfo
        left.Children.Add(button "出発する" travel)
        left.Children.Add(button "町で1日待つ" wait)
        grid.Children.Add(ScrollViewer(Content = left))
        let center = StackPanel(Spacing = 8., Margin = Thickness(12.))
        center.Children.Add(text 20. "西部の地図 / 交易回廊")
        center.Children.Add(Viewbox(Child = map, Stretch = Stretch.Uniform, MaxHeight = 330.))
        center.Children.Add detail
        let infoButtons = StackPanel(Orientation = Orientation.Horizontal, Spacing = 8.)
        infoButtons.Children.Add(button "新聞を購入" (fun () -> getNews false))
        infoButtons.Children.Add(button "選択町へ電信" (fun () -> getNews true))
        center.Children.Add infoButtons
        center.Children.Add(ScrollViewer(Content = marketInfo, MaxHeight = 200.))
        let centerScroll = ScrollViewer(Content = center)
        Grid.SetColumn(centerScroll, 1)
        grid.Children.Add centerScroll
        let right = StackPanel(Spacing = 8., Margin = Thickness(8.))
        right.Children.Add(text 20. "市場・積荷")
        let tabs = TabControl(MinHeight = 420.)
        tabs.Items.Add(TabItem(Header = "市場", Content = ScrollViewer(Content = market)))
        tabs.Items.Add(TabItem(Header = "運送契約", Content = ScrollViewer(Content = contracts)))
        tabs.Items.Add(TabItem(Header = "編成", Content = ScrollViewer(Content = equipment)))
        let ledgerPanel = StackPanel(Spacing = 8.)
        ledgerPanel.Children.Add(button "引退する" retire)
        ledgerPanel.Children.Add ledger
        tabs.Items.Add(TabItem(Header = "台帳", Content = ScrollViewer(Content = ledgerPanel)))
        right.Children.Add tabs
        let scroll = ScrollViewer(Content = right)
        Grid.SetColumn(scroll, 2)
        grid.Children.Add scroll
        root.Children.Add grid
        this.Content <- root
        refresh <- fun () ->
            grid.IsEnabled <- not retired
            status.Text <- sprintf "%O  |  %s  |  現金 %s  |  積荷 %.1f / %.0f lb" state.Date (name state.Player.Town) (money state.Player.Money) (weight ()) (float (rig ()).CapacityLb)
            log.Text <- message
            ledger.Text <- "総資産（契約債務未控除） " + money (Sim.netWorth world state state.Player) + "\n\n" + String.concat "\n" history
            towns.Children.Clear()
            for t in world.Towns do
                if state.Result.State.Towns.Contains t.Id then
                    towns.Children.Add(button ((if t.Id = selected then "● " else "○ ") + t.Name) (fun () -> selected <- t.Id; refresh ()))
            routeInfo.Text <-
                match plan () with
                | Some p ->
                    let days = int (ceil p.Days)
                    let c = Trip.costs world (rig ()) price { p with Days = float days }
                    let fee = c.Fixed - c.FoodCost + c.RailMiles * float world.Modes.Rail.PlayerFreightPerLbMile * weight ()
                    let supplies = Trip.provisionsPerDay world (rig ()) |> List.groupBy fst |> List.map (fun (g,xs) -> let q = float days * List.sumBy snd xs in sprintf "%s %.2f / %.2f" (world.Goods |> List.find (fun x -> x.Id = g) |> fun x -> x.Name) (quantity g) q)
                    sprintf "%s → %s\n約 %d 日 / 旅費 %s\n水 %.1f lb\n%s" (name state.Player.Town) (name selected) days (money fee) c.WaterLb (String.concat "\n" supplies)
                | None -> "利用できる経路がありません。"
            let openLines = world.Routes |> List.filter (fun r -> state.Result.State.RailOpen.Contains r.Id && (world.Towns |> List.exists (fun t -> t.Id = r.A)) && (world.Towns |> List.exists (fun t -> t.Id = r.B))) |> List.map (fun r -> name r.A + " ━ " + name r.B)
            detail.Text <- "現在地：" + name state.Player.Town + "\n目的地：" + name selected + "\n\n開通済み鉄道\n" + (if openLines.IsEmpty then "未開通" else String.concat "\n" openLines)
            map.Children.Clear()
            let active = world.Towns |> List.filter (fun t -> state.Result.State.Towns.Contains t.Id)
            let minLon = world.Towns |> List.minBy (fun t -> t.Lon) |> fun t -> t.Lon
            let maxLon = world.Towns |> List.maxBy (fun t -> t.Lon) |> fun t -> t.Lon
            let minLat = world.Towns |> List.minBy (fun t -> t.Lat) |> fun t -> t.Lat
            let maxLat = world.Towns |> List.maxBy (fun t -> t.Lat) |> fun t -> t.Lat
            let point (t: Town) = Point(65. + 530. * (t.Lon-minLon) / max 0.01 (maxLon-minLon), 35. + 245. * (maxLat-t.Lat) / max 0.01 (maxLat-minLat))
            let pts = active |> List.map (fun t -> t.Id, point t) |> Map.ofList
            let chosen = plan () |> Option.map (fun p -> p.Legs |> List.map (fun l -> l.Route) |> Set.ofList) |> Option.defaultValue Set.empty
            for r in world.Routes do
                match Map.tryFind r.A pts, Map.tryFind r.B pts, Market.activeLeg (Sim.travelState state) r with
                | Some a, Some b, Some(mode,_) ->
                    let line = Line(StartPoint = a, EndPoint = b, Stroke = brush (if chosen.Contains r.Id then "#B47735" elif mode = "rail" then "#4B5847" else "#A79571"), StrokeThickness = (if chosen.Contains r.Id || mode = "rail" then 3. else 1.5))
                    map.Children.Add line
                | _ -> ()
            for t in active do
                let pt = pts[t.Id]
                let node = button (if t.Id = state.Player.Town then "● " + t.Name else t.Name) (fun () -> selected <- t.Id; refresh ())
                node.FontSize <- 11.
                node.Padding <- Thickness(4.,2.)
                node.Background <- brush (if t.Id = selected then "#C9A66A" else "#F2EAD6")
                Canvas.SetLeft(node, pt.X - 23.)
                Canvas.SetTop(node, pt.Y - 10.)
                map.Children.Add node
            detail.Text <- detail.Text + "\n" + railReport
            marketInfo.Children.Clear()
            marketInfo.Children.Add(text 15. ("相場記録：" + name selected))
            for g in world.Goods do
                if g.IsCargo then
                    match Map.tryFind (selected,g.Id) state.Player.Known, Sim.cellOf state g.Id selected with
                    | Some k, Some(c,_) when selected <> state.Player.Town ->
                        let v = Market.priceAt c k.Stock
                        marketInfo.Children.Add(text 12. (sprintf "%s  %s  /  %d日前" g.Name (money v) (state.Day-k.AsOf)))
                    | _, Some(c,stock) when selected = state.Player.Town ->
                        marketInfo.Children.Add(text 12. (g.Name + "  " + money (Market.priceAt c stock)))
                    | _ -> ()
            if marketInfo.Children.Count = 1 then marketInfo.Children.Add(text 12. "情報なし。新聞・電信で調べる。")
            equipment.Children.Clear()
            equipment.Children.Add(text 16. ("現在の編成：" + (rig ()).Name))
            equipment.Children.Add(button (if state.Player.Stored.IsSome then "編成を受け取る" else "編成を預けて鉄道で移動") toggleStorage)
            equipment.Children.Add(text 13. (sprintf "速度 %.1f mi/日 / 積載 %.0f lb" (float (rig ()).MilesPerDay) (float (rig ()).CapacityLb)))
            for o in world.Player.Outfits do
                let rr = Rig.ofOutfit world o
                equipment.Children.Add(text 13. (sprintf "%s / %.0f lb / %.1f mi/日" o.Name (float rr.CapacityLb) (float rr.MilesPerDay)))
                let b = button "この編成に変更" (fun () -> changeOutfit o)
                b.IsEnabled <- state.Player.Stored.IsNone && o.Id <> state.Player.Outfit.Id
                equipment.Children.Add b
            contracts.Children.Clear()
            for c in state.Player.Consign do
                contracts.Children.Add(text 13. (sprintf "受注中：%s  %.1f lb / 残り%d日 / 残金%s" (name c.To) c.Lb (c.DueDay-state.Day) (money c.FeeLeft)))
            for o in Sim.offersAt world state state.Player.Town do
                let g = world.Goods |> List.find (fun g -> g.Id = o.Good)
                contracts.Children.Add(text 13. (sprintf "%s → %s  最大%.2f口 / %d日 / %s毎口" g.Name (name o.To) o.Qty o.DeadlineDays (money o.FeePerUnit)))
                let q = TextBox(Text = "1", Width = 80.)
                let controls = StackPanel(Orientation = Orientation.Horizontal, Spacing = 6.)
                controls.Children.Add q
                controls.Children.Add(button "受注" (fun () -> match Double.TryParse q.Text with | true, v -> accept o v | _ -> report "数量を入力してください。"))
                contracts.Children.Add controls
            market.Children.Clear()
            for g in world.Goods do
                if g.IsCargo then
                    match Sim.cellOf state g.Id state.Player.Town with
                    | None -> ()
                    | Some(c,stock) ->
                        let row = StackPanel(Spacing = 3.)
                        row.Children.Add(text 14. (sprintf "%s  %s / 口   所持 %.2f" g.Name (money (Market.priceAt c stock)) (quantity g.Id)))
                        let controls = StackPanel(Orientation = Orientation.Horizontal, Spacing = 6.)
                        let amount = TextBox(Text = "1", Width = 70.)
                        let execute buy () =
                            match Double.TryParse amount.Text with
                            | true, q -> trade g.Id q buy
                            | _ -> report "数量を数値で入力してください。"
                        controls.Children.Add amount
                        controls.Children.Add(button "購入" (execute true))
                        controls.Children.Add(button "売却" (execute false))
                        row.Children.Add controls
                        market.Children.Add row
        refresh ()

type App() =
    inherit Application()
    override this.Initialize() = this.Styles.Add(FluentTheme())
    override this.OnFrameworkInitializationCompleted() =
        match this.ApplicationLifetime with
        | :? IClassicDesktopStyleApplicationLifetime as desktop -> desktop.MainWindow <- MainWindow()
        | _ -> ()
        base.OnFrameworkInitializationCompleted()

[<EntryPoint; STAThread>]
let main args =
    AppBuilder.Configure<App>().UsePlatformDetect().LogToTrace().StartWithClassicDesktopLifetime(args)
