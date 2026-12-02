/// 鉄道の工事。ルートと順番は史実で固定し、速さだけを経済で決める。
///
///   速さ = 最小 + (最大 − 最小) × 野営地の充足率の平均（0〜1）
///
/// 保証：区間 n の日数は [線路の長さ / 最大, 線路の長さ / 最小] に必ず入る。
/// よって開通の日は「着工日 + Σ 長さ / 最大」から「着工日 + Σ 長さ / 最小」の間に必ず入る。
/// 見込み：各区間を工事している形の平衡での充足率から速さを出し、日数を足し上げる
/// （在庫は区間の日数よりずっと速く平衡へ寄る、という近似。上下の保証とは別物）。
module Frontier.Core.Railroad

open System
open Frontier.Core.Model
open Frontier.Core.Config

type Stage =
    { Event: Event
      /// 史実の完成日
      Historical: DateOnly
      /// 見込みの完成日
      Expected: DateOnly
      Satisfaction: float
      MilesPerDay: float }

type Estimate =
    { Chain: Chain
      Start: DateOnly
      Stages: Stage list
      /// 保証された完成日の幅
      Earliest: DateOnly
      Latest: DateOnly }

let private addDays (d: DateOnly) (days: float) = d.AddDays(int (Math.Round days))

/// 区間 n を工事している形での、野営地の充足率。
let satisfaction (w: World) (r: Analysis.ConfigResult) (ch: Chain) =
    match ch.Rail with
    | None -> 1.0
    | Some rb ->
        match r.State.Camps |> List.tryFind (fun (c, _, _) -> c.Id = ch.Id) with
        | None -> 1.0
        | Some(_, town, demand) ->
            let sats =
                [ for KeyValue(g, _) in demand do
                      match Analysis.cell r g town with
                      | Some(c, s) -> yield Market.satisfactionAt c s
                      | None -> yield 0.0 ] // 野営地の町にその財の市場が無い＝届かない
            if sats.IsEmpty then 1.0 else List.average sats

/// historical：史実の順路の各形の解析（Config.historicalPath と同じ並び）。
let estimate (w: World) (path: (DateOnly * Event option * Config * Analysis.ConfigResult) list) (ch: Chain) : Estimate option =
    match ch.Rail with
    | None -> None
    | Some rb ->
        let start = parseDate rb.StartDate
        let minV = float rb.MinMilesPerDay
        let maxV = float rb.MaxMilesPerDay
        let total = ch.Events |> List.sumBy (fun e -> float e.TrackMiles)
        let stageCfg n =
            path |> List.tryFind (fun (_, _, c, _) -> (Map.tryFind ch.Id c |> Option.defaultValue 0) = n)
        let stages =
            ch.Events
            |> List.indexed
            |> List.mapFold
                (fun (at: DateOnly) (n, ev) ->
                    let sat =
                        match stageCfg n with
                        | Some(_, _, _, r) -> satisfaction w r ch
                        | None -> 1.0 // 開始の時点で済んでいた区間
                    let v = minV + (maxV - minV) * sat
                    let fin = addDays at (float ev.TrackMiles / v)
                    { Event = ev; Historical = parseDate ev.Date; Expected = fin; Satisfaction = sat; MilesPerDay = v }, fin)
                start
            |> fst
        Some
            { Chain = ch
              Start = start
              Stages = stages
              Earliest = addDays start (total / maxV)
              Latest = addDays start (total / minV) }
