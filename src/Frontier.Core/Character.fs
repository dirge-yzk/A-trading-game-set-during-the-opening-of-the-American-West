/// 町の特色：平衡の値段から、町ごとの「名物（安い物）」「高い物」「物価の水準」を出し、
/// 似すぎた町の組を見つける。シミュレーションは使わない（平衡は Analysis で出した物）。
///
///   相対価格 rel(町, 財) = ln(その町の平衡価格 / その財を扱う町の中央値)
///   物価の水準 = 積荷の財の rel の平均
///   町の距離 = 両方の町の財の和集合の上の平均：
///                両方で売っていれば |rel_a − rel_b|、片方でしか売っていなければ 1（品揃えの違いは大きな違い）
module Frontier.Core.Character

open Frontier.Core.Model

type Profile =
    { Town: string
      /// 物価の水準（積荷の財の相対価格の平均。0 なら回廊の中くらい）
      Level: float
      /// 名物：中央値より 15% 以上安い物、作っている物（自給の度合い > 1）、扱う町が 3 つ以下で中央値以下の物
      Specialties: (string * float) list
      /// 中央値より 15% 以上高い物
      Dear: (string * float) list
      /// 扱う財と相対価格
      Rel: Map<string, float> }

type Pair = { A: string; B: string; Distance: float }

let cheapThreshold = log 0.85
let dearThreshold = log 1.15
/// これより近い町の組は「似すぎ」として報告する
let similarThreshold = 0.12

let private median (xs: float list) =
    let a = xs |> List.sort |> Array.ofList
    if a.Length = 0 then nan
    elif a.Length % 2 = 1 then a[a.Length / 2]
    else (a[a.Length / 2 - 1] + a[a.Length / 2]) / 2.0

let profiles (w: World) (r: Analysis.ConfigResult) : Profile list =
    let towns = w.Towns |> List.filter (fun t -> r.State.Towns.Contains t.Id)
    let price g t = Analysis.price r g t
    let medians =
        w.Goods
        |> List.choose (fun g ->
            let ps = towns |> List.choose (fun t -> price g.Id t.Id)
            if ps.IsEmpty then None else Some(g.Id, (median ps, ps.Length)))
        |> Map.ofList
    let rare = medians |> Map.filter (fun _ (_, n) -> n <= 3) |> Map.keys |> Set.ofSeq
    [ for t in towns do
          let rel =
              w.Goods
              |> List.choose (fun g -> price g.Id t.Id |> Option.map (fun p -> g.Id, log (p / fst medians[g.Id])))
              |> Map.ofList
          let cargo = w.Goods |> List.filter _.IsCargo |> List.choose (fun g -> Map.tryFind g.Id rel)
          let produced =
              t.Markets |> List.filter (fun m -> m.Supply > 1.0) |> List.map _.Good |> Set.ofList
          let spec =
              rel
              |> Map.toList
              |> List.filter (fun (g, x) -> x <= cheapThreshold || produced.Contains g || (rare.Contains g && x <= 0.0))
              |> List.sortBy snd
          yield
              { Town = t.Id
                Level = (if cargo.IsEmpty then 0.0 else List.average cargo)
                Specialties = spec
                Dear = rel |> Map.toList |> List.filter (fun (_, x) -> x >= dearThreshold) |> List.sortByDescending snd
                Rel = rel } ]

let distance (a: Profile) (b: Profile) =
    let goods = Set.union (a.Rel |> Map.keys |> Set.ofSeq) (b.Rel |> Map.keys |> Set.ofSeq)
    if goods.IsEmpty then 0.0
    else
        goods
        |> Seq.averageBy (fun g ->
            match Map.tryFind g a.Rel, Map.tryFind g b.Rel with
            | Some x, Some y -> abs (x - y)
            | _ -> 1.0)

/// 全ての町の組を近い順に。
let pairs (ps: Profile list) : Pair list =
    [ for i in 0 .. ps.Length - 1 do
          for j in i + 1 .. ps.Length - 1 do
              yield { A = ps[i].Town; B = ps[j].Town; Distance = distance ps[i] ps[j] } ]
    |> List.sortBy _.Distance

/// 設計の警告：似すぎた町の組と、名物の無い町。
let warnings (w: World) (ps: Profile list) : string list =
    let name id = w.Towns |> List.find (fun t -> t.Id = id) |> _.Name
    [ for p in pairs ps do
          if p.Distance < similarThreshold then
              yield $"{name p.A}と{name p.B}が似すぎ（距離 {p.Distance:F3} < {similarThreshold}）"
      for p in ps do
          if p.Specialties.IsEmpty then yield $"{name p.Town}に名物が無い" ]
