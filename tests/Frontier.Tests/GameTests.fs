/// 手で動かす操作（Game.fs）の見張り：規則どおりにお金と積荷と在庫が動くこと、同じ操作の列は同じ結果になること。
module Frontier.Tests.GameTests

open Xunit
open Frontier.Core

let private w () = WorldTests.world.Value

let private play (cmds: (Game.Session -> Game.Outcome) list) =
    let g, _ = Game.newGame (w ()) 1 300.0
    let outs = cmds |> List.map (fun c -> c g)
    g, outs

[<Fact>]
let ``買うと所持金が減り積荷が増え、売ると戻る（売り買いの差は在庫の動いた分だけ）`` () =
    let g, outs = play [ (fun g -> Game.buy g "flour" 3.0); (fun g -> Game.sell g "flour" None) ]
    Assert.All(outs, fun o -> Assert.True(o.Changed, o.Text))
    let p = g.State.Player
    Assert.True(p.Cargo.IsEmpty)
    // 同じ日に買って売ると、値段の積分は同じ在庫の区間を往復するので、ほぼ元に戻る
    Assert.InRange(p.Money, 300.0 - 1e-6, 300.0 + 1e-6)

[<Fact>]
let ``積みきれない・お金が足りない操作は断り、状態を変えない`` () =
    let g, outs = play [ (fun g -> Game.buy g "flour" 9.0); (fun g -> Game.buy g "whiskey" 3.0) ]
    Assert.All(outs, fun o -> Assert.False(o.Changed, o.Text))
    Assert.Equal(300.0, g.State.Player.Money)

[<Fact>]
let ``出発すると着くまで日が進み、旅費と食料がかかる`` () =
    let g, outs =
        play [ (fun g -> Game.buy g "grain" 3.0); (fun g -> Game.buy g "flour" 0.2); (fun g -> Game.buy g "bacon" 0.1)
               (fun g -> Game.buy g "groceries" 0.04); (fun g -> Game.buy g "salt" 0.01); (fun g -> Game.go g "fort_kearny" "any") ]
    Assert.All(outs, fun o -> Assert.True(o.Changed, o.Text))
    let s = g.State
    Assert.Equal("fort_kearny", s.Player.Town)
    Assert.True(s.Player.Trip.IsNone)
    Assert.True(s.Date > Game.startDate.AddDays 10)
    // 飼料の穀物を食べた
    Assert.True(s.Player.Cargo["grain"].Qty < 3.0)

[<Fact>]
let ``同じ操作の列は同じ結果になる（セーブの再生）`` () =
    let cmds =
        [ (fun g -> Game.buy g "merchandise" 2.0); (fun g -> Game.buy g "grain" 3.0); (fun g -> Game.go g "julesburg" "any")
          (fun g -> Game.sell g "merchandise" None); (fun g -> Game.wait g 5) ]
    let a, _ = play cmds
    let b, _ = play cmds
    Assert.Equal(a.State.Player.Money, b.State.Player.Money)
    Assert.Equal(a.State.Date, b.State.Date)
    Assert.Equal<Map<string, Map<string, float>>>(a.State.Stocks, b.State.Stocks)

[<Fact>]
let ``途中の状態を保存して読み戻し、続きを動かすと、そのまま動かした場合と同じになる`` () =
    let first =
        [ (fun g -> Game.buy g "merchandise" 2.0); (fun g -> Game.buy g "grain" 3.0); (fun g -> Game.go g "julesburg" "any") ]
    let rest = [ (fun (g: Game.Session) -> Game.sell g "merchandise" None); (fun g -> Game.wait g 40); (fun g -> Game.buyLot g 1) ]
    let a, _ = play (first @ rest)
    let b0, _ = play first
    let path = System.IO.Path.GetTempFileName()
    Game.writeSnapshot path "k" b0
    let key, b = (Game.tryReadSnapshot path (w ())).Value
    System.IO.File.Delete path
    Assert.Equal("k", key)
    for c in rest do c b |> ignore
    Assert.Equal((Game.status a).Text, (Game.status b).Text)
    Assert.Equal<Map<string, Map<string, float>>>(a.State.Stocks, b.State.Stocks)
    Assert.Equal(a.State.Player, b.State.Player)

[<Fact>]
let ``冬に町で待つと、草の無い分の飼料の代金もかかる`` () =
    let g, _ = play [ (fun g -> Game.changeOutfit g "ox6") ]
    let rig date = Sim.currentRig g.World date g.State.Player
    let price good = (Sim.cellOf g.State good "omaha" |> Option.map (fun (c, st) -> Market.priceAt c st)).Value
    let summer = Sim.townDayCost g.World (rig (System.DateOnly(1865, 7, 1))) price
    let winter = Sim.townDayCost g.World (rig (System.DateOnly(1866, 1, 15))) price
    Assert.True(winter > summer + 0.5, $"夏 {summer}・冬 {winter}")

[<Fact>]
let ``期限を過ぎた運送の荷は、着かなくても期限の次の日に弁償して消える`` () =
    let g, _ = play []
    let s = g.State
    let c : Sim.Consignment = { Id = "x"; Good = "flour"; To = "denver"; Qty = 1.0; Lb = 100.0; FeeLeft = 5.0; Advance = 5.0; DueDay = s.Day + 2 }
    g.State <- { s with Player = { s.Player with Consign = [ c ] } }
    let m0 = g.State.Player.Money
    // 期限の日（今日から2日後）までは持っている
    Game.wait g 3 |> ignore
    Assert.Equal(1, g.State.Player.Consign.Length)
    Game.wait g 1 |> ignore
    Assert.Empty(g.State.Player.Consign)
    Assert.True(g.State.Player.Money < m0 - 5.0)

[<Fact>]
let ``町の土地：買うと資産は売りの値引きの分だけ減り、持てる数には上限がある`` () =
    let g, _ = play []
    g.State <- { g.State with Player = { g.State.Player with Money = 1e4 } }
    let w0 = Sim.netWorth g.World g.State g.State.Player
    let o = Game.buyLot g 1
    Assert.True(o.Changed, o.Text)
    let v = g.State.LotValue["omaha"]
    let w1 = Sim.netWorth g.World g.State g.State.Player
    Assert.Equal(w0 - v * g.World.Investments.Lots.SellDiscount, w1, 6)
    g.State <- { g.State with Player = { g.State.Player with Money = 1e6 } }
    Assert.False((Game.buyLot g g.World.Investments.Lots.MaxPerTown).Changed)
    let s = Game.sellLot g None
    Assert.True(s.Changed, s.Text)
    Assert.True(g.State.Player.Lots.IsEmpty)

[<Fact>]
let ``町の土地：線路の終点になると値上がりし、終点が去ると下がる（ジュールスバーグ）`` () =
    let w = w ()
    let g, _ = Game.newGame w 1 300.0
    let mutable s = g.State
    let mutable peak = 0.0
    while s.Date < System.DateOnly(1869, 1, 1) do
        s <- fst (Sim.step w g.Cache s)
        peak <- max peak s.LotValue["julesburg"]
    let start = g.State.LotValue["julesburg"]
    Assert.True(peak > 3.0 * start, $"始め {start}・最高 {peak}")
    let last = s.LotValue["julesburg"]
    Assert.True(last < 0.2 * peak, $"最後 {last}")

[<Fact>]
let ``軍の納入契約：結ぶと保証金を預け、納め切ると代金と保証金が戻る`` () =
    let g, _ = play []
    g.State <- { g.State with Player = { g.State.Player with Money = 1e5 } }
    let mutable lettings = []
    while lettings.IsEmpty do
        Game.wait g 1 |> ignore
        lettings <- Sim.armyLettings g.World g.State
    let l = lettings.Head
    let m0 = g.State.Player.Money
    let o = Game.sign g l.Id
    Assert.True(o.Changed, o.Text)
    Assert.Equal(m0 - l.Bond, g.State.Player.Money, 6)
    Assert.False((Game.sign g l.Id).Changed)
    // 納める町へ物を持って行ったことにする
    let p = g.State.Player
    g.State <- { g.State with Player = { Sim.putCargo p l.Good l.Qty 0.0 with Town = l.Post.Town } }
    let o = Game.supply g l.Id None
    Assert.True(o.Changed, o.Text)
    Assert.Empty(g.State.Player.Army)
    Assert.Equal(m0 + l.Qty * l.Price, g.State.Player.Money, 6)

let private signFirstLetting () =
    let g, _ = play []
    g.State <- { g.State with Player = { g.State.Player with Money = 1e5 } }
    let mutable lettings = []
    while lettings.IsEmpty do
        Game.wait g 1 |> ignore
        lettings <- Sim.armyLettings g.World g.State
    let l = lettings.Head
    Assert.True((Game.sign g l.Id).Changed)
    g, l

[<Fact>]
let ``軍の納入契約：表示で揃って見える端数の差（食べて減った分など）は納め終えたとみなす`` () =
    let g, l = signFirstLetting ()
    let m0 = g.State.Player.Money
    let p = g.State.Player
    g.State <- { g.State with Player = { Sim.putCargo p l.Good (l.Qty - 0.0013) 0.0 with Town = l.Post.Town } }
    let o = Game.supply g l.Id None
    Assert.True(o.Changed, o.Text)
    Assert.Contains("契約を果たした", o.Text)
    Assert.Empty(g.State.Player.Army)
    Assert.Equal(m0 + (l.Qty - 0.0013) * l.Price + l.Bond, g.State.Player.Money, 6)

[<Fact>]
let ``軍の納入契約：待っている間に期限が過ぎると、没収の知らせが出る`` () =
    let g, l = signFirstLetting ()
    let days = l.DueDay - g.State.Day + 2
    let o = Game.wait g days
    Assert.Empty(g.State.Player.Army)
    Assert.Contains("没収", o.Text)

[<Fact>]
let ``着いた日の表示は status の日付と同じ`` () =
    let g, outs =
        play [ (fun g -> Game.buy g "grain" 3.0); (fun g -> Game.buy g "flour" 0.2); (fun g -> Game.buy g "bacon" 0.1)
               (fun g -> Game.buy g "groceries" 0.04); (fun g -> Game.buy g "salt" 0.01); (fun g -> Game.go g "fort_kearny" "any") ]
    let go = List.last outs
    let today = g.State.Date.ToString("yyyy-MM-dd")
    let arrive = go.Text.Split('\n') |> Array.find (fun l -> l.Contains "に着く")
    Assert.StartsWith(today, arrive)

[<Fact>]
let ``ゲームが自然に終わったときは「引退した」と出さない`` () =
    let g, _ = play []
    g.State <- { g.State with Player = { g.State.Player with Money = 1e6 } }
    while not (Game.isOver g) do Game.wait g 365 |> ignore
    let st = (Game.status g).Text
    Assert.Contains("1871 年が終わった", st)
    Assert.DoesNotContain("引退した", st)

[<Fact>]
let ``町の土地：町が育つ出来事は先回りされる（デンバー・パシフィックの前にデンバーの区画が上がる）`` () =
    let w = w ()
    let g, _ = Game.newGame w 1 300.0
    let mutable s = g.State
    while s.Date < System.DateOnly(1870, 5, 1) do s <- fst (Sim.step w g.Cache s)
    // 出来事（1870-06-24）の前。先回りが無ければ寂れた値段（220）のまま
    let v = s.LotValue["denver"]
    Assert.True(v > 400.0, $"{v}")
