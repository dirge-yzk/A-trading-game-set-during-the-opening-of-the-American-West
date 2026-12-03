/// 何か所かに寄る旅の計画（積み合わせ）。シミュレーションの行商人が使う（保証には使わない）。
///
/// 道筋：今いる町（寄る所 0）から、寄る所 1, 2, … n へ順に行く。寄る所どうしは最短の道。区間の日数は切り上げ（1日1ターン）。
/// 寄る所ごとに、積んでいる物を売り、別の物を買える。1つの財を同じ町で売りと買いの両方はしない。
///
/// 食料（人の食料とラバの飼料）も積荷：町の市場で買って積み、旅の1日ごとに食べて減る。
///   区間 k で食べる分は、積んでいる物から先に充て、足りない分は寄る所 0〜k のうち積める所で一番安い町で買う（そこから区間 k まで積む）。
///   食料だけで積みきれない道筋は選べない（Feasible = false）。
/// 区間ごとに、積める重さ ＝ 編成の積める重さ − 水（その区間の一番長い乾いた所を越える分）。食料は積荷として重さを数える。
/// 所持金は、出発のたびに（旅費と運賃を払った後で）0 を下回らないこと。前の町の売上で次の町の仕入れができる。
///
/// 割り当て（欲張り）：「i で買って j で売る」「積んでいる物を j で売る」を一山（積める重さの 1/40）ずつ、
/// 一番得が大きい物から足していく。得が無くなるか、積めなくなるか、お金が尽きたら止める。
/// 一山ごとの得は、その町でのそれまでの売り買いの量を踏まえた差分で出す（同じ町で同じ財を多く扱うほど得が減る）。
module Frontier.Core.Route

open Frontier.Core.Model

type RoutePlan =
    { /// 寄る所（0 は今いる町）
      Stops: string list
      /// Paths[k]：寄る所 k から k+1 への道
      Paths: Trip.Path list
      /// 区間ごとの日数（切り上げ）
      LegDays: int list
      /// （財, 寄る所）→ 買う量（食料を含む）
      Buys: Map<string * int, float>
      /// （財, 寄る所）→ 売る量
      Sells: Map<string * int, float>
      /// （財, 寄る所）→ 買う代金の見積もり（着いて値段が高ければ、この代金に収まる分だけ買う）
      BuyEst: Map<string * int, float>
      Days: float
      /// 食料を除く旅費（餌・摩耗・身の回り・編成の運賃）
      Fixed: float
      /// 積荷（食料を含む）の鉄道運賃
      Freight: float
      Revenue: float
      /// 仕入れの代金（食料を含む）
      Cost: float
      /// 売上 − 仕入れ − 旅費 − 運賃（積んでいた物の仕入れ値は数えない）
      Profit: float
      /// 所持金で払えるか（出発のたびに 0 を下回らないか）
      Feasible: bool }

/// 道筋の計画を立てる。lookup は値段の見積もり（知らない町・扱わない財は None）。aboard は今積んでいる量。
let plan (w: World) (lookup: Trip.CellLookup) (money: float) (rig: Rig) (aboard: Map<string, float>) (stops: string list) (paths: Trip.Path list) : RoutePlan =
    let n = paths.Length
    let stopsA = Array.ofList stops
    let goods = w.Goods |> List.filter _.IsCargo |> Array.ofList
    let G = goods.Length
    let gIndex = goods |> Array.mapi (fun i g -> g.Id, i) |> Map.ofArray
    let baseOf (g: string) = float (w.Goods |> List.find (fun x -> x.Id = g)).BasePrice
    let priceAt k (g: string) =
        match lookup g stopsA[k] with
        | Some(c, s) -> Market.priceAt c s
        | None -> baseOf g
    let legDays = paths |> List.map (fun p -> max 1 (int (ceil (p.Days - 1e-9)))) |> Array.ofList
    let legs = paths |> List.mapi (fun k p -> Trip.costs w rig (priceAt k) { p with Days = float legDays[k] }) |> Array.ofList
    let fixedOf k = legs[k].Fixed - legs[k].FoodCost
    let cap = legs |> Array.map (fun c -> float rig.CapacityLb - c.WaterLb)
    let rate = float w.Modes.Rail.PlayerFreightPerLbMile
    let railM = legs |> Array.map _.RailMiles
    let cells = Array2D.init G (n + 1) (fun gi k -> lookup goods[gi].Id stopsA[k])
    let wt = goods |> Array.map (fun g -> float g.WeightLb)
    let aboardLeft = goods |> Array.map (fun g -> Map.tryFind g.Id aboard |> Option.defaultValue 0.0)
    let buyT = Array2D.zeroCreate<float> G (n + 1)
    let sellT = Array2D.zeroCreate<float> G (n + 1)
    let rev = Array.zeroCreate<float> (n + 1)
    let cost = Array.zeroCreate<float> (n + 1)
    let load = Array.create n (Array.fold2 (fun a q x -> a + q * x) 0.0 aboardLeft wt)
    let revAt gi k q = match cells[gi, k] with Some(c, s) -> Trip.sellRevenue c s q | None -> 0.0
    let costAt gi k q = match cells[gi, k] with Some(c, s) -> Trip.buyCost c s q | None -> q * baseOf goods[gi].Id
    // 食料：区間 k で食べる分を、積んでいる物 → 寄る所 0〜k の一番安い町、の順に充てる
    for gId, perDay in Trip.provisionsPerDay w rig do
        let gi = gIndex[gId]
        for k in 0 .. n - 1 do
            let need = perDay * float legDays[k]
            let fromAboard = min need aboardLeft[gi]
            aboardLeft[gi] <- aboardLeft[gi] - fromAboard
            // 区間 k で食べ終わるので、その後の区間からは降ろす
            for m in k + 1 .. n - 1 do load[m] <- load[m] - fromAboard * wt[gi]
            let rest = need - fromAboard
            if rest > 1e-12 then
                // 積める所の中で一番安い町。どこにも積めなければ区間 k の出発地で買う（積みきれない＝この道筋は無理）
                let fits i = [ i .. k ] |> List.forall (fun m -> load[m] + rest * wt[gi] <= cap[m] + 1e-9)
                let i =
                    [ 0 .. k ]
                    |> List.filter (fun i -> (i = k || cells[gi, i].IsSome) && fits i)
                    |> List.sortBy (fun i -> costAt gi i (buyT[gi, i] + rest) - costAt gi i buyT[gi, i], i)
                    |> List.tryHead
                    |> Option.defaultValue k
                cost[i] <- cost[i] + costAt gi i (buyT[gi, i] + rest) - costAt gi i buyT[gi, i]
                buyT[gi, i] <- buyT[gi, i] + rest
                for m in i .. k do load[m] <- load[m] + rest * wt[gi]
    // 出発のたびの所持金（寄る所 k で売り買いし、区間 k の旅費と運賃を払った後）が 0 以上か
    let cashOk (dRev: int -> float) (dCost: int -> float) (dLoad: int -> float) =
        let mutable cash = money
        let mutable ok = true
        for k in 0 .. n - 1 do
            cash <- cash + rev[k] + dRev k - cost[k] - dCost k - fixedOf k - (load[k] + dLoad k) * railM[k] * rate
            if cash < 0.0 then ok <- false
        ok
    let lotLb = max 50.0 (float rig.CapacityLb / 40.0)
    // 一山の得がこれより小さい売り買いはしない（細かすぎる売り買いを避ける）
    let minGain = 0.25
    let mutable go = true
    let mutable iter = 0
    while go && iter < 2000 do
        iter <- iter + 1
        // 候補：(得, 財, 買う所 (-1 は積んでいる物), 売る所, 量)
        let mutable best = (minGain, -1, -1, -1, 0.0)
        let consider gain gi i j d =
            let (g0, _, _, _, _) = best
            if gain > g0 then best <- (gain, gi, i, j, d)
        for gi in 0 .. G - 1 do
            // 積んでいる物を j で売る（j の後の区間の運賃が浮く）
            if aboardLeft[gi] > 1e-9 then
                let d = min aboardLeft[gi] (lotLb / wt[gi])
                for j in 0 .. n do
                    if cells[gi, j].IsSome && buyT[gi, j] = 0.0 then
                        let dRev = revAt gi j (sellT[gi, j] + d) - revAt gi j sellT[gi, j]
                        let saved = d * wt[gi] * rate * (Array.sub railM j (n - j) |> Array.sum)
                        consider (dRev + saved) gi -1 j d
            // i で買って j で売る
            for i in 0 .. n - 1 do
                match cells[gi, i] with
                | Some(ci, si) when sellT[gi, i] = 0.0 ->
                    let floorRoom = si - buyT[gi, i] - ci.Floor - 1e-6
                    for j in i + 1 .. n do
                        if cells[gi, j].IsSome && buyT[gi, j] = 0.0 then
                            let room = [ for k in i .. j - 1 -> cap[k] - load[k] ] |> List.min
                            let mutable d = min (lotLb / wt[gi]) (min (room / wt[gi]) floorRoom)
                            let mutable tries = 0
                            while d > 1e-6 && tries < 4 do
                                let dRev = revAt gi j (sellT[gi, j] + d) - revAt gi j sellT[gi, j]
                                let dCost = costAt gi i (buyT[gi, i] + d) - costAt gi i buyT[gi, i]
                                let fr = d * wt[gi] * rate * (Array.sub railM i (j - i) |> Array.sum)
                                let gain = dRev - dCost - fr
                                if gain <= minGain then tries <- 4
                                elif cashOk (fun k -> if k = j then dRev else 0.0) (fun k -> if k = i then dCost else 0.0) (fun k -> if k >= i && k < j then d * wt[gi] else 0.0) then
                                    consider gain gi i j d
                                    tries <- 4
                                else
                                    d <- d / 2.0
                                    tries <- tries + 1
                | _ -> ()
        match best with
        | (_, gi, i, j, d) when gi >= 0 ->
            rev[j] <- rev[j] + revAt gi j (sellT[gi, j] + d) - revAt gi j sellT[gi, j]
            sellT[gi, j] <- sellT[gi, j] + d
            if i < 0 then
                aboardLeft[gi] <- aboardLeft[gi] - d
                for k in j .. n - 1 do load[k] <- load[k] - d * wt[gi]
            else
                cost[i] <- cost[i] + costAt gi i (buyT[gi, i] + d) - costAt gi i buyT[gi, i]
                buyT[gi, i] <- buyT[gi, i] + d
                for k in i .. j - 1 do load[k] <- load[k] + d * wt[gi]
        | _ -> go <- false
    let toMap (a: float[,]) =
        [ for gi in 0 .. G - 1 do
              for k in 0 .. n do
                  if a[gi, k] > 1e-9 then yield (goods[gi].Id, k), a[gi, k] ]
        |> Map.ofList
    let fixedAll = [ 0 .. n - 1 ] |> List.sumBy fixedOf
    let freight = Array.fold2 (fun a l m -> a + l * m * rate) 0.0 load railM
    let revenue = Array.sum rev
    let costs = Array.sum cost
    let buyEst =
        [ for gi in 0 .. G - 1 do
              for k in 0 .. n do
                  if buyT[gi, k] > 1e-9 then yield (goods[gi].Id, k), costAt gi k buyT[gi, k] ]
        |> Map.ofList
    { Stops = stops; Paths = paths; LegDays = List.ofArray legDays; Buys = toMap buyT; Sells = toMap sellT; BuyEst = buyEst
      Days = legDays |> Array.sumBy float
      Fixed = fixedAll; Freight = freight; Revenue = revenue; Cost = costs
      Profit = revenue - costs - fixedAll - freight
      Feasible = cashOk (fun _ -> 0.0) (fun _ -> 0.0) (fun _ -> 0.0) && Array.forall2 (fun l c -> l <= c + 1e-6) load cap }

/// 今いる町から、寄る所を最大 maxStops か所まで並べた道筋を全て作る。
/// 次に寄る所は、その町から近い順に width か所（同じ町には2度寄らない・usable で選んだ町だけ）。
let routes (shortest: string -> Map<string, Trip.Path>) (usable: string -> bool) (here: string) (maxStops: int) (width: int) =
    let rec go (stops: string list) (paths: Trip.Path list) depth =
        [ if not paths.IsEmpty then yield List.rev stops, List.rev paths
          if depth < maxStops then
              let cur = List.head stops
              let next =
                  shortest cur
                  |> Map.toList
                  |> List.filter (fun (t, _) -> t <> cur && not (List.contains t stops) && usable t)
                  |> List.sortBy (fun (t, p) -> p.Days, t)
                  |> List.truncate width
              for t, p in next do
                  yield! go (t :: stops) (p :: paths) (depth + 1) ]
    go [ here ] [] 0
