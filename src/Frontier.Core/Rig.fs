/// 編成（荷馬車と家畜の組）から、旅の性質を出す。
///
///   積める重さ = min(荷馬車の容量の和, 家畜の引ける総重量の和 − 荷馬車の自重の和)
///   速さ       = 一番遅い家畜の速さ
///   餌代・水   = 家畜の和（水は人の分も足す）。ラバの穀物は旅の日数分を出発地で買って積む
///   摩耗       = 荷馬車の和
/// 家畜が足りなければ積める重さが減り、0 以下なら動けない。
module Frontier.Core.Rig

open Frontier.Core.Model

let private goodOf (w: World) id = w.Goods |> List.find (fun g -> g.Id = id)

let stats (w: World) (name: string) (parts: Map<string, int>) : Rig =
    let items = parts |> Map.toList |> List.filter (fun (_, n) -> n > 0) |> List.map (fun (id, n) -> goodOf w id, float n)
    let animals = items |> List.choose (fun (g, n) -> g.Draft |> Option.map (fun d -> d, n))
    let draftIds = items |> List.choose (fun (g, _) -> g.Draft |> Option.map (fun d -> g.Id, float d.MilesPerDay))
    let wagons = items |> List.choose (fun (g, n) -> g.Vehicle |> Option.map (fun v -> v, n))
    let cap = wagons |> List.sumBy (fun (v, n) -> float v.CapacityLb * n)
    let tare = wagons |> List.sumBy (fun (v, n) -> float v.TareLb * n)
    let pull = animals |> List.sumBy (fun (d, n) -> float d.PullLb * n)
    { Name = name
      CapacityLb = max 0.0 (min cap (pull - tare)) * 1.0<lb>
      MilesPerDay = (if animals.IsEmpty then 0.0 else animals |> List.map (fun (d, _) -> float d.MilesPerDay) |> List.min) * 1.0<mi/day>
      UpkeepPerDay = (animals |> List.sumBy (fun (d, n) -> float d.FeedPerDay * n)) * 1.0<usd/day>
      GrainPerDay =
        animals
        |> List.choose (fun (d, n) -> d.Grain |> Option.map (fun gr -> gr.Good, float gr.QtyPerDay * n))
        |> List.groupBy fst
        |> List.map (fun (g, xs) -> g, xs |> List.sumBy snd)
        |> Map.ofList
      NoGrassPerDay =
        animals
        |> List.choose (fun (d, n) -> d.NoGrass |> Option.map (fun gr -> gr.Good, float gr.QtyPerDay * n))
        |> List.groupBy fst
        |> List.map (fun (g, xs) -> g, xs |> List.sumBy snd)
        |> Map.ofList
      NoGrassShare = 0.0
      Draft = draftIds
      WaterLbPerDay = (float w.Player.WaterLbPerDay + (animals |> List.sumBy (fun (d, n) -> float d.WaterLbPerDay * n))) * 1.0<lb/day>
      WearCostPerMile = (wagons |> List.sumBy (fun (v, n) -> float v.WearCostPerMile * n)) * 1.0<usd/mi>
      RailWeightLb = (items |> List.sumBy (fun (g, n) -> float g.WeightLb * n)) * 1.0<lb>
      RailFarePerMile = 0.0<usd/mi> }

let ofOutfit (w: World) (o: Outfit) = stats w o.Name o.Parts

/// 動ける編成か（積める重さと速さが正）。
let isUsable (r: Rig) = r.CapacityLb > 0.0<lb> && r.MilesPerDay > 0.0<mi/day>
