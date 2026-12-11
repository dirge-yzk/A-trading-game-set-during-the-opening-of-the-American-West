/// 世界の形：一方通行の出来事のどこまでが済んでいるか。
/// 出来事は全て一方通行なので、起こりうる形は有限個で、全部を数え上げられる。
module Frontier.Core.Config

open System
open Frontier.Core.Model

/// 鎖ごとに、済んだ出来事の数。
type Config = Map<string, int>

let parseDate (s: string) = DateOnly.ParseExact(s, "yyyy-MM-dd")

let applied (w: World) (c: Config) : Event list =
    [ for ch in w.Chains do
          yield! ch.Events |> List.truncate (Map.tryFind ch.Id c |> Option.defaultValue 0) ]

/// 前提が全て満たされている形か。
let isReachable (w: World) (c: Config) =
    let done' = applied w c |> List.map _.Id |> Set.ofList
    applied w c |> List.forall (fun ev -> ev.Requires |> List.forall done'.Contains)

/// 起こりうる世界の形を全て数え上げる。
let enumerate (w: World) : Config list =
    let rec go (chains: Chain list) : Config list =
        match chains with
        | [] -> [ Map.empty ]
        | ch :: rest ->
            [ for tail in go rest do
                  for n in 0 .. ch.Events.Length -> Map.add ch.Id n tail ]
    go w.Chains |> List.filter (isReachable w)

/// 史実の日付までに済んでいた出来事の形（開始年をずらすときの初期の形）。
let atDate (w: World) (date: DateOnly) : Config =
    w.Chains
    |> List.map (fun ch -> ch.Id, ch.Events |> List.takeWhile (fun ev -> parseDate ev.Date <= date) |> List.length)
    |> Map.ofList

/// 史実の順路：全ての出来事を史実の日付の順に1つずつ済ませていった形の並び。
/// 各要素は（その形になった日付、直前に済んだ出来事、形）。
let historicalPath (w: World) (start: DateOnly) : (DateOnly * Event option * Config) list =
    let c0 = atDate w start
    let later =
        [ for ch in w.Chains do
              for i, ev in List.indexed ch.Events do
                  if i >= Map.find ch.Id c0 then yield ch.Id, i, ev ]
        |> List.sortBy (fun (_, _, ev) -> parseDate ev.Date)
    let folder (_, _, c: Config) (chId, i, ev: Event) = parseDate ev.Date, Some ev, Map.add chId (i + 1) c
    List.scan folder (start, None, c0) later

let describe (w: World) (c: Config) =
    w.Chains
    |> List.map (fun ch ->
        let n = Map.tryFind ch.Id c |> Option.defaultValue 0
        if n = 0 then $"{ch.Name}：未着手" else $"{ch.Name}：{(List.item (n - 1) ch.Events).Name}")
    |> String.concat "／"

/// 形から読み出した世界の状態。
type State =
    { Config: Config
      /// 存在する町
      Towns: Set<string>
      /// 鉄道が開いた街道
      RailOpen: Set<string>
      /// 行商人が通れない陸路（冬の峠など。行商人の旅だけに効き、見えない商人の流れは季節の倍率で別に弱める）
      TrailClosed: Set<string>
      /// 外の市場の値段（出来事による上書き込み）
      ExtPrice: string -> string -> float<usd / qty> option
      /// 町・財ごとの目標在庫の倍率（出来事による）
      TargetScale: string -> string -> float
      /// 工事中の野営地：（鎖、町、1日の需要）
      Camps: (Chain * string * Map<string, float<qty / day>>) list }

let state (w: World) (c: Config) : State =
    let evs = applied w c
    let founded =
        w.Chains |> List.collect _.Events |> List.collect _.Effects
        |> List.choose (function FoundTown t -> Some t | _ -> None) |> Set.ofList
    let foundedNow = evs |> List.collect _.Effects |> List.choose (function FoundTown t -> Some t | _ -> None) |> Set.ofList
    let towns = w.Towns |> List.map _.Id |> Set.ofList |> fun all -> Set.union (Set.difference all founded) foundedNow
    let rail = evs |> List.collect _.Effects |> List.choose (function OpenRail r -> Some r | _ -> None) |> Set.ofList
    let extOverride =
        evs |> List.collect _.Effects
        |> List.choose (function SetExternalPrice(e, g, p) -> Some((e, g), p) | _ -> None)
        |> Map.ofList // 後の出来事が上書き
    let scales =
        evs |> List.collect _.Effects
        |> List.choose (function ScaleTarget(t, g, f) -> Some((t, g), f) | _ -> None)
        |> List.fold (fun (m: Map<_, float>) (key, f) -> Map.add key (f * (Map.tryFind key m |> Option.defaultValue 1.0)) m) Map.empty
    let extPrice e g =
        match Map.tryFind (e, g) extOverride with
        | Some p -> Some p
        | None -> w.Externals |> List.tryFind (fun x -> x.Id = e) |> Option.bind (fun x -> Map.tryFind g x.Prices)
    let camps =
        [ for ch in w.Chains do
              match ch.Rail with
              | Some rb ->
                  let n = Map.tryFind ch.Id c |> Option.defaultValue 0
                  if n < ch.Events.Length then
                      match ch.Events[n].CampTown with
                      | Some t when towns.Contains t -> yield ch, t, rb.CampDemand
                      | _ -> ()
              | None -> () ]
    { Config = c
      Towns = towns
      RailOpen = rail
      TrailClosed = Set.empty
      ExtPrice = extPrice
      TargetScale = fun t g -> Map.tryFind (t, g) scales |> Option.defaultValue 1.0
      Camps = camps }
