/// 1つの世界の形について、全ての財の系を組み、検査し、平衡を出す。
module Frontier.Core.Analysis

open Frontier.Core.Model
open Frontier.Core.Config

type GoodResult =
    { System: Market.System
      Check: Check.Report
      Steady: Solve.Result option }

type ConfigResult =
    { State: State
      Goods: Map<string, GoodResult>
      BuffaloViolations: string list }

let tolerance = 1e-9

let run (w: World) (c: Config) : ConfigResult =
    let st = state w c
    let goods =
        w.Goods
        |> List.map (fun g ->
            let n = Check.requiredSubSteps (Market.build w st g 1)
            let sys = Market.build w st g n
            let chk = Check.check sys
            let chk = { chk with Violations = chk.Violations @ Check.priceIsDecreasing sys }
            let steady = if chk.Rho < 1.0 then Some(Solve.steady sys chk.Rho tolerance) else None
            g.Id, { System = sys; Check = chk; Steady = steady })
        |> Map.ofList
    { State = st
      Goods = goods
      BuffaloViolations = w.Buffalo |> List.choose (Buffalo.check w st) }

/// 平衡での価格（その町にその財の市場が無ければ None）。
let price (r: ConfigResult) (good: string) (town: string) =
    match Map.tryFind good r.Goods with
    | Some { System = sys; Steady = Some s } -> Solve.price sys s town
    | _ -> None

let cell (r: ConfigResult) (good: string) (town: string) =
    match Map.tryFind good r.Goods with
    | Some { System = sys; Steady = Some s } ->
        sys.Cells |> List.tryFind (fun c -> c.Town = town) |> Option.map (fun c -> c, s.Stocks[c.Var])
    | _ -> None
