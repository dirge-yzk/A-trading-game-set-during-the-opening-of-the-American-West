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
            // 1段目：直線の回復で組み、平衡＝普段の在庫を出す。2段目：普段の在庫のまわりで頭打ちの回復で組む。
            // 回復の傾きはどちらも −k 以上なので、刻みの数は同じでよい。
            let n = Check.requiredSubSteps (Market.build w st g 1 None)
            let first = Market.build w st g n None
            let rho1 = (Check.check first).Rho
            let normal =
                if rho1 < 1.0 then
                    let s0 = Solve.steady first rho1 tolerance
                    Some(first.Cells |> List.map (fun c -> c.Town, s0.Stocks[c.Var]) |> Map.ofList)
                else None
            let sys = match normal with Some _ -> Market.build w st g n normal | None -> first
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
