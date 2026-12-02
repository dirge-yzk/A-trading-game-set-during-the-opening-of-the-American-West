/// バッファロー：地域ごとの遅い変数。
///
/// 更新式（1日）：B' = B + r·B·(1 − B/K) − h·B
/// 狩りの強さ h は「鉄道の届き具合 × 外の市場での皮の値段」で決まり、ゲーム内の毛皮の在庫を読まない。
/// ＝「数が減る → 値段が上がる → もっと狩る」の輪をそもそも作らない。
///
/// 保証：r + h ≤ 1 なら、この写像は [0, K] の上で単調増加（傾き ≥ 1 − r − h ≥ 0）で [0, K] を保つ。
/// 1次元の単調な写像なので、振動もカオスも起きず、平衡 B* = K·max(0, 1 − h/r) へ単調に近づく。
module Frontier.Core.Buffalo

open Frontier.Core.Model
open Frontier.Core.Config

let railAccess (w: World) (st: State) (b: BuffaloRegion) =
    let present = b.Towns |> List.filter st.Towns.Contains
    if present.IsEmpty then 0.0
    else
        let served t =
            w.Routes |> List.exists (fun r -> st.RailOpen.Contains r.Id && r.Rail.IsSome && (r.A = t || r.B = t))
        float (present |> List.filter served |> List.length) / float present.Length

let hidePriceRatio (st: State) (b: BuffaloRegion) =
    match st.ExtPrice b.HideMarket b.RobeGood with
    | Some p -> p / b.BaseHidePrice
    | None -> 1.0

let hunt (w: World) (st: State) (b: BuffaloRegion) : float</day> =
    b.BaseHuntPerDay + b.RailHuntPerDay * railAccess w st b * hidePriceRatio st b

/// 平衡での数の割合 B*/K。
let equilibriumShare (w: World) (st: State) (b: BuffaloRegion) =
    max 0.0 (1.0 - hunt w st b / b.GrowthPerDay)

/// 平衡へ近づく速さの時定数（日）。平衡のまわりで差は 1 − |r − h| 倍ずつ縮む。
let timeConstantDays (w: World) (st: State) (b: BuffaloRegion) =
    let rate = abs (float (b.GrowthPerDay - hunt w st b))
    if rate = 0.0 then infinity else 1.0 / rate

/// 単調性の条件 r + h ≤ 1。破れていれば説明を返す。
let check (w: World) (st: State) (b: BuffaloRegion) : string option =
    let h = hunt w st b
    if float (b.GrowthPerDay + h) > 1.0 then
        Some $"バッファロー {b.Id}：r + h = {float (b.GrowthPerDay + h):g} > 1（単調でなくなり振動しうる）"
    elif b.GrowthPerDay <= 0.0</day> || h < 0.0</day> then
        Some $"バッファロー {b.Id}：増殖率か狩りの強さが負"
    else None

/// 1日の更新（ゲームの実行用）。
let step (w: World) (st: State) (b: BuffaloRegion) (n: float) =
    let r = float b.GrowthPerDay
    let h = float (hunt w st b)
    n + r * n * (1.0 - n / b.Capacity) - h * n

/// 町の毛皮の目標在庫に掛ける倍率。
let robeTargetShare (w: World) (st: State) (town: string) (good: string) =
    w.Buffalo
    |> List.tryFind (fun b -> b.RobeGood = good && List.contains town b.Towns)
    |> Option.map (fun b -> max b.MinShare (equilibriumShare w st b))
    |> Option.defaultValue 1.0
