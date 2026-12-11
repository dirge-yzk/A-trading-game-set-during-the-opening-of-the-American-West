module Frontier.Desktop.Program

open System
open System.IO
open System.Collections.Generic
open Avalonia
open Avalonia.Controls
open Avalonia.Controls.ApplicationLifetimes
open Avalonia.Layout
open Avalonia.Media
open Avalonia.Themes.Fluent
open Frontier.Core
open Frontier.Core.Model

let brush s = SolidColorBrush(Color.Parse s)
let money (v: float) = sprintf "$%.2f" v
let text size value = TextBlock(Text = value, FontSize = size, TextWrapping = TextWrapping.Wrap)
let button value action =
    let b = Button(Content = value, Margin = Thickness(0., 3.))
    b.Click.Add(fun _ -> action ())
    b

type MainWindow() as this =
    inherit Window(Title = "西部の行商人", Width = 1280., Height = 820., MinWidth = 900., MinHeight = 650.)
    let world = Data.load (Path.Combine(AppContext.BaseDirectory, "data"))
    let cache = Dictionary<Config.Config, Analysis.ConfigResult>(HashIdentity.Structural)
    let mutable state = { Sim.start world cache (DateOnly(1865, 7, 1)) "omaha" 300. with Knowledge = Sim.Fog; Shocks = Sim.drawShocks world 1 }
    let mutable selected = state.Player.Town
    let mutable message = "オマハから旅を始める。"
    let mutable refresh = fun () -> ()
    let name id = world.Towns |> List.find (fun t -> t.Id = id) |> fun t -> t.Name
    let quantity id = state.Player.Cargo |> Map.tryFind id |> Option.map (fun c -> c.Qty) |> Option.defaultValue 0.
    let price id = Sim.cellOf state id state.Player.Town |> Option.map (fun (c,s) -> Market.priceAt c s) |> Option.defaultValue 0.
    let weight () = world.Goods |> List.sumBy (fun g -> quantity g.Id * float g.WeightLb)
    let rig () = Sim.currentRig world state.Player
    let report msg = message <- msg; refresh ()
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
    let log = text 13. ""
    let header = text 24. "西部の行商人  /  FRONTIER TRADER"
    let routeInfo = text 14. ""
    let plan () = Trip.shortestPaths world (Sim.travelState state) (rig ()) state.Player.Town |> Map.tryFind selected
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
                report (name selected + " に到着（" + string days + "日） " + String.concat " / " events)
        | _ -> report "移動先を選択してください。"
    do
        this.Background <- brush "#E9DFC8"
        let root = DockPanel(Margin = Thickness(16.))
        let top = StackPanel(Spacing = 6., Margin = Thickness(0.,0.,0.,12.))
        top.Children.Add header
        top.Children.Add status
        DockPanel.SetDock(top, Dock.Top)
        root.Children.Add top
        let bottom = Border(Background = brush "#D8C9A9", Padding = Thickness(12.), Child = log)
        DockPanel.SetDock(bottom, Dock.Bottom)
        root.Children.Add bottom
        let grid = Grid(ColumnDefinitions = ColumnDefinitions("230,*,360"))
        let left = StackPanel(Spacing = 8., Margin = Thickness(8.))
        left.Children.Add(text 19. "街道・目的地")
        left.Children.Add(ScrollViewer(Content = towns, MaxHeight = 480.))
        left.Children.Add routeInfo
        left.Children.Add(button "出発する" travel)
        left.Children.Add(button "町で1日待つ" wait)
        grid.Children.Add left
        let center = StackPanel(Spacing = 8., Margin = Thickness(12.))
        center.Children.Add(text 20. "西部の地図 / 交易回廊")
        center.Children.Add detail
        Grid.SetColumn(center, 1)
        grid.Children.Add center
        let right = StackPanel(Spacing = 8., Margin = Thickness(8.))
        right.Children.Add(text 20. "市場・積荷")
        right.Children.Add market
        let scroll = ScrollViewer(Content = right)
        Grid.SetColumn(scroll, 2)
        grid.Children.Add scroll
        root.Children.Add grid
        this.Content <- root
        refresh <- fun () ->
            status.Text <- sprintf "%O  |  %s  |  現金 %s  |  積荷 %.1f / %.0f lb" state.Date (name state.Player.Town) (money state.Player.Money) (weight ()) (float (rig ()).CapacityLb)
            log.Text <- message
            towns.Children.Clear()
            for t in world.Towns do
                if state.Result.State.Towns.Contains t.Id then
                    towns.Children.Add(button ((if t.Id = selected then "● " else "○ ") + t.Name) (fun () -> selected <- t.Id; refresh ()))
            routeInfo.Text <-
                match plan () with
                | Some p -> sprintf "%s → %s\n約 %d 日" (name state.Player.Town) (name selected) (int (ceil p.Days))
                | None -> "利用できる経路がありません。"
            let openLines = world.Routes |> List.filter (fun r -> state.Result.State.RailOpen.Contains r.Id) |> List.map (fun r -> name r.A + " ━ " + name r.B)
            detail.Text <- "現在地：" + name state.Player.Town + "\n目的地：" + name selected + "\n\n開通済み鉄道\n" + (if openLines.IsEmpty then "未開通" else String.concat "\n" openLines)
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
