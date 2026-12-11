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
