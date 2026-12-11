/// data/ の世界について、静的な検査が通ることと、保証された性質が実際に成り立つことを確かめる。
/// 乱数の点で確かめるのは「解析が正しいか」の見張りであって、保証そのものは Check.fs の解析が出す。
module Frontier.Tests.WorldTests

open System
open System.IO
open Xunit
open Frontier.Core
open Frontier.Core.Model

let rec private findData (dir: DirectoryInfo) =
    let p = Path.Combine(dir.FullName, "data", "goods.json")
    if File.Exists p then Path.Combine(dir.FullName, "data")
    elif isNull dir.Parent then failwith "data/ が見つからない"
    else findData dir.Parent

let world = lazy (Data.load (findData (DirectoryInfo AppContext.BaseDirectory)))
let all = lazy (Config.enumerate world.Value |> List.map (fun c -> c, Analysis.run world.Value c))

let private norm1 (a: float[]) (b: float[]) = Array.fold2 (fun s x y -> s + abs (x - y)) 0.0 a b

let private randomIn (rnd: Random) (sys: Market.System) =
    sys.Cells |> List.map (fun c -> c.Floor + rnd.NextDouble() * (c.Ceil - c.Floor)) |> Array.ofList

[<Fact>]
let ``データの参照に誤りが無い`` () = Assert.Empty(Data.validate world.Value)

[<Fact>]
let ``起こりうる全ての形で静的な検査が通る`` () =
    let errs =
        [ for c, r in all.Value do
              for KeyValue(g, gr) in r.Goods do
                  for v in gr.Check.Violations do
                      yield $"{Config.describe world.Value c}／{g}：{v}"
              yield! r.BuffaloViolations ]
    Assert.True(errs.IsEmpty, String.concat "\n" errs)

[<Fact>]
let ``保証の見張り：単調・縮小・定義域の不変を乱数の点で確かめる`` () =
    let rnd = Random 4
    for c, r in all.Value do
        for KeyValue(_, gr) in r.Goods do
            let sys = gr.System
            if not sys.Cells.IsEmpty then
                for i in 1 .. 30 do
                    // 季節・出来事の倍率も幅の中から引く（1 回目は幅の下端、2 回目は上端）。保証は倍率を止めた1日ごとの写像について
                    let pv =
                        sys.Params |> Array.map (fun p -> if i = 1 then p.Lo elif i = 2 then p.Hi else p.Lo + rnd.NextDouble() * (p.Hi - p.Lo))
                    let F = Market.stepArrayWith sys pv
                    let s = randomIn rnd sys
                    let t = randomIn rnd sys
                    let fs, ft = F s, F t
                    // 縮小
                    // 許容は相対で取る（ρ が 1 に近いと、在庫の大きさ × 丸め誤差が絶対の許容を超える）
                    let n = norm1 s t
                    Assert.True(norm1 fs ft <= gr.Check.Rho * n + 1e-9 + 1e-12 * n, $"{Config.describe world.Value c}／{sys.Good.Id}：縮小が破れた（{norm1 fs ft / n} > ρ {gr.Check.Rho}）")
                    // 定義域の不変
                    sys.Cells |> List.iteri (fun i c -> Assert.True(fs[i] >= c.Floor - 1e-9 && fs[i] <= c.Ceil + 1e-9, $"{sys.Good.Id}/{c.Town}：定義域の外へ出た"))
                    // 単調：成分ごとに大きい点は、行き先も成分ごとに大きい
                    let u = Array.map2 max s t
                    let fu = F u
                    Array.iteri (fun i x -> Assert.True(fu[i] >= x - 1e-9, $"{sys.Good.Id}：単調性が破れた")) fs

[<Fact>]
let ``出来事の時期と強さは種ごとに違い、幅の中に収まる`` () =
    let w = world.Value
    let runs = [ for seed in 1 .. 20 -> Sim.drawShocks w seed ]
    for sh in w.Variation.Shocks do
        let mine = runs |> List.map (List.find (fun r -> r.Shock.Id = sh.Id))
        let starts = mine |> List.map _.Start |> List.distinct
        Assert.True(sh.DateJitterDays = 0 || starts.Length > 1, $"{sh.Id}：始まりの日が種で変わらない")
        let h = DateOnly.ParseExact(sh.Date, "yyyy-MM-dd")
        for r in mine do
            Assert.True(abs (r.Start.DayNumber - h.DayNumber) <= sh.DateJitterDays, $"{sh.Id}：始まりがずれの幅の外")
            Assert.True(abs ((r.End.DayNumber - r.Start.DayNumber) - sh.DurationDays) <= sh.DurationJitterDays, $"{sh.Id}：長さが幅の外")
            match sh.TargetFactor with
            | Some f -> Assert.InRange(r.Target, f.Min, f.Max)
            | None -> Assert.Equal(1.0, r.Target)

[<Fact>]
let ``木を読む更新と速い更新は同じ値を返す`` () =
    let rnd = Random 5
    for _, r in all.Value |> List.truncate 20 do
        for KeyValue(_, gr) in r.Goods do
            let sys = gr.System
            let s = randomIn rnd sys
            let byTree = Market.stepByTree sys (Array.zip sys.Vars s |> Map.ofArray)
            let fast = Market.stepArray sys s
            Array.iteri (fun i v -> Assert.Equal(byTree[v], fast[i], 9)) sys.Vars

[<Fact>]
let ``平衡はただ1つ：床から始めても上端から始めても同じ所へ行く`` () =
    for _, r in all.Value |> List.truncate 30 do
        for KeyValue(_, gr) in r.Goods do
            match gr.Steady with
            | Some st ->
                let sys = gr.System
                let F = Market.stepArray sys
                let rec run (s: float[]) n = if n = 0 then s else run (F s) (n - 1)
                let lo = sys.Cells |> List.map _.Floor |> Array.ofList
                let hi = sys.Cells |> List.map _.Ceil |> Array.ofList
                let star = sys.Vars |> Array.map (fun v -> st.Stocks[v])
                // ρ^n で縮む：両端からの距離が理論どおりに減っていること
                let n = 3000
                for s0 in [ lo; hi ] do
                    let d = norm1 (run s0 n) star
                    let theory = (gr.Check.Rho ** float n) * norm1 s0 star + st.ErrorBound * 2.0
                    Assert.True(d <= theory + 1e-6, $"{sys.Good.Id}：平衡へ近づく速さが理論より遅い（{d} > {theory}）")
            | None -> failwith "平衡が出ていない"

[<Fact>]
let ``頭打ちの回復でも平衡は直線の式と同じ：行商人がいなければ世界は変わらない`` () =
    let w = world.Value
    let lin = { w with Goods = w.Goods |> List.map (fun g -> { g with RecoverySlowShare = Some 1.0 }) }
    for c, r in all.Value |> List.truncate 30 do
        let rl = Analysis.run lin c
        for KeyValue(g, gr) in r.Goods do
            let a, b = gr.Steady.Value, rl.Goods[g].Steady.Value
            for KeyValue(v, x) in a.Stocks do
                Assert.True(abs (x - b.Stocks[v]) <= 1e-6 * max 1.0 x, $"{Config.describe w c}／{g}／{v}：{x} と {b.Stocks[v]}")

[<Fact>]
let ``平衡の誤差の上限は小さい`` () =
    for _, r in all.Value do
        for KeyValue(_, gr) in r.Goods do
            let st = gr.Steady.Value
            let scale = gr.System.Cells |> List.sumBy _.Ref |> max 1.0
            Assert.True(st.ErrorBound <= 1e-6 * scale, $"{gr.System.Good.Id}：誤差の上限 {st.ErrorBound}")

[<Fact>]
let ``バッファローは単調に平衡へ近づく`` () =
    let w = world.Value
    for c, r in all.Value do
        for b in w.Buffalo do
            let target = Buffalo.equilibriumShare w r.State b * b.Capacity
            for start in [ 0.05; 0.5; 1.0 ] do
                let mutable n = start * b.Capacity
                let mutable prev = n
                for _ in 1 .. 2000 do
                    n <- Buffalo.step w r.State b n
                    // 平衡を飛び越えない（振動しない）
                    Assert.True((prev - target) * (n - target) >= -1e-12, "バッファローが平衡を飛び越えた")
                    prev <- n
                Assert.InRange(n, 0.0, b.Capacity + 1e-9)

[<Fact>]
let ``鉄道の完成の保証された幅に史実の完成日が入る`` () =
    let w = world.Value
    let start = DateOnly(1865, 7, 1)
    let path = Config.historicalPath w start |> List.map (fun (d, ev, c) -> d, ev, c, Analysis.run w c)
    for ch in w.Chains do
        match Railroad.estimate w path ch with
        | Some est ->
            let last = (List.last ch.Events).Date |> Config.parseDate
            Assert.InRange(last, est.Earliest, est.Latest)
        | None -> ()

[<Fact>]
let ``売買の積分は数値積分と一致する`` () =
    let _, r = all.Value.Head
    for KeyValue(_, gr) in r.Goods do
        for c in gr.System.Cells do
            let s = c.Ref
            let q = 0.3 * (s - c.Floor)
            let n = 10000
            let h = q / float n
            let numeric = [ 0 .. n - 1 ] |> List.sumBy (fun i -> Market.priceAt c (s - (float i + 0.5) * h) * h)
            Assert.Equal(1.0, Trip.buyCost c s q / numeric, 6)
            let numericSell = [ 0 .. n - 1 ] |> List.sumBy (fun i -> Market.priceAt c (s + (float i + 0.5) * h) * h)
            Assert.Equal(1.0, Trip.sellRevenue c s q / numericSell, 6)

[<Fact>]
let ``扱う町は流れでつながる：扱わない町を挟んでも孤立しない`` () =
    let errs =
        [ for c, r in all.Value do
              for KeyValue(g, gr) in r.Goods do
                  let sys = gr.System
                  let ends = sys.Cells |> List.map (fun x -> Market.Inner x.Town)
                  if ends.Length >= 2 then
                      // 流れの辺で町どうしの連結成分を出す（外の市場も節点に入れる）
                      let edges = sys.Flows |> List.map (fun f -> f.A, f.B)
                      let rec grow (seen: Set<Market.Endpoint>) =
                          let next =
                              edges
                              |> List.collect (fun (a, b) ->
                                  [ if seen.Contains a then yield b
                                    if seen.Contains b then yield a ])
                              |> Set.ofList
                              |> Set.union seen
                          if next.Count = seen.Count then seen else grow next
                      let comp = grow (Set.singleton ends.Head)
                      for e in ends do
                          if not (comp.Contains e) then yield $"{Config.describe world.Value c}／{g}：{e} が孤立" ]
    Assert.True(errs.IsEmpty, String.concat "\n" (errs |> List.truncate 20))

[<Fact>]
let ``編成：積める重さは荷馬車の容量と家畜の力の小さい方、速さは一番遅い家畜`` () =
    let w = world.Value
    let goodOf id = w.Goods |> List.find (fun g -> g.Id = id)
    for o in w.Player.Outfits do
        let r = Rig.ofOutfit w o
        let parts = o.Parts |> Map.toList |> List.map (fun (id, n) -> goodOf id, float n)
        let cap = parts |> List.sumBy (fun (g, n) -> g.Vehicle |> Option.map (fun v -> float v.CapacityLb * n) |> Option.defaultValue 0.0)
        let tare = parts |> List.sumBy (fun (g, n) -> g.Vehicle |> Option.map (fun v -> float v.TareLb * n) |> Option.defaultValue 0.0)
        let pull = parts |> List.sumBy (fun (g, n) -> g.Draft |> Option.map (fun d -> float d.PullLb * n) |> Option.defaultValue 0.0)
        let speed = parts |> List.choose (fun (g, _) -> g.Draft |> Option.map (fun d -> float d.MilesPerDay)) |> List.min
        Assert.Equal(min cap (pull - tare), float r.CapacityLb, 6)
        Assert.Equal(speed, float r.MilesPerDay, 6)
        Assert.True(Rig.isUsable r, $"{o.Name} が動けない")

[<Fact>]
let ``道筋の計画：食料が足り、どの区間も積める重さを超えない`` () =
    let _, r = all.Value.Head
    let w = world.Value
    // 季節で変えた編成（1 月：草が無く遅い、7 月：水が多く要る）でも確かめる
    for outfit, date in List.allPairs w.Player.Outfits [ DateOnly(1866, 1, 15); DateOnly(1866, 7, 15) ] do
        let rig = Trip.inSeason w date (Rig.ofOutfit w outfit)
        let lookup = Analysis.cell r
        let shortest t = Trip.shortestPaths w r.State rig t
        for stops, paths in Route.routes shortest (fun _ -> true) "omaha" 3 3 do
            let pl = Route.plan w lookup 1000.0 rig Map.empty [] stops paths
            let n = if pl.Feasible then paths.Length else 0
            let weight g = float (w.Goods |> List.find (fun x -> x.Id = g)).WeightLb
            let perDay = Trip.provisionsPerDay w rig
            for k in 0 .. n - 1 do
                // 区間 k を出るときに積んでいる量 ＝ k までに買った量 − k までに売った量 − k より前の区間で食べた量
                let aboard g =
                    let sumTo (m: Map<string * int, float>) upto = m |> Map.toList |> List.sumBy (fun ((gg, kk), q) -> if gg = g && kk <= upto then q else 0.0)
                    let eaten = perDay |> List.sumBy (fun (gg, d) -> if gg = g then d * float (List.sum (List.truncate k pl.LegDays)) else 0.0)
                    sumTo pl.Buys k - sumTo pl.Sells k - eaten
                for g, d in perDay do
                    Assert.True(aboard g >= d * float pl.LegDays[k] - 1e-6, $"{g} が区間 {k} で足りない")
                let lb = w.Goods |> List.sumBy (fun g -> max 0.0 (aboard g.Id) * weight g.Id)
                let water = (Trip.costs w rig (fun _ -> 1.0) paths[k]).WaterLb
                Assert.True(lb <= float rig.CapacityLb - water + 1e-6, $"区間 {k} で {lb} ポンド")

[<Fact>]
let ``旅の季節：草の無い月は飼料を積み、陸路は遅く、閉じた道は通れない`` () =
    let w = world.Value
    let _, r = all.Value.Head
    let ox = w.Player.Outfits |> List.find (fun o -> o.Parts.ContainsKey "ox") |> Rig.ofOutfit w
    let jan, jul = Trip.inSeason w (DateOnly(1866, 1, 15)) ox, Trip.inSeason w (DateOnly(1866, 7, 15)) ox
    let grain (r: Rig) = Trip.provisionsPerDay w r |> List.filter (fun (g, _) -> g = "grain") |> List.sumBy snd
    let t = w.Variation.Seasons.Travel
    if t.Grazing[0] < 1.0 then Assert.True(grain jan > grain jul, "1 月に飼料が増えない")
    match Map.tryFind "ox" t.TrailSpeed with
    | Some xs when xs[0] < xs[6] -> Assert.True(jan.MilesPerDay < jul.MilesPerDay, "1 月に遅くならない")
    | _ -> ()
    // 牛を連れた編成だけが閉じる道は、ラバの編成には閉じない
    for c in t.Closures do
        if List.contains "ox" c.Draft && not (List.contains "mule" c.Draft) then
            let mule = w.Player.Outfits |> List.find (fun o -> o.Parts.ContainsKey "mule" && not (o.Parts.ContainsKey "ox")) |> Rig.ofOutfit w
            let m = c.Months.Head
            let d = DateOnly(1866, m, 15)
            Assert.True(c.Routes |> List.forall (Trip.closedOn w d ox).Contains, "牛の編成に道が閉じない")
            Assert.True(c.Routes |> List.forall (fun r -> not ((Trip.closedOn w d mule).Contains r)), "ラバの編成にも道が閉じた")
    // 閉じた道：陸路しかない道を1本閉じると、その道は最短の道に使われない
    match w.Routes |> List.tryFind (fun x -> x.Rail.IsNone && x.Trail.IsSome && r.State.Towns.Contains x.A && r.State.Towns.Contains x.B) with
    | Some route ->
        let st = { r.State with TrailClosed = Set.singleton route.Id }
        for KeyValue(_, path) in Trip.shortestPaths w st jul route.A do
            Assert.True(path.Legs |> List.forall (fun l -> l.Route <> route.Id), $"閉じた道 {route.Id} を通った")
    | None -> ()
