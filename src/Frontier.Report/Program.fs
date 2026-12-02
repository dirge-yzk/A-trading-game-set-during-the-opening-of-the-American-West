/// 設計表の出力。仕様（data/）を変えたら、これを回して reports/ の差分を見る。
///
///   dotnet run --project src/Frontier.Report -- [データのフォルダ] [出力のフォルダ] [開始日 yyyy-MM-dd]
///
/// 出力：
///   reports/checks.md  … 起こりうる全ての世界の形についての静的な検査（単調性・縮小率・バッファロー）
///   reports/history.md … 史実の順路の各形の平衡の価格、鉄道の開通の見込み、儲かる旅、納品契約
module Frontier.Report.Program

open System
open System.Globalization
open System.IO
open System.Text
open Frontier.Core
open Frontier.Core.Model

let inv = CultureInfo.InvariantCulture
let f0 (x: float) = x.ToString("0", inv)
let f1 (x: float) = x.ToString("0.0", inv)
let f2 (x: float) = x.ToString("0.00", inv)
let f3 (x: float) = x.ToString("0.000", inv)
let f4 (x: float) = x.ToString("0.0000", inv)
let money (x: float) = "$" + x.ToString("0.00", inv)
let date (d: DateOnly) = d.ToString("yyyy-MM-dd", inv)

let townName (w: World) id = w.Towns |> List.tryFind (fun t -> t.Id = id) |> Option.map _.Name |> Option.defaultValue id
let goodName (w: World) id = w.Goods |> List.tryFind (fun g -> g.Id = id) |> Option.map _.Name |> Option.defaultValue id

let checksReport (w: World) (all: (Config.Config * Analysis.ConfigResult) list) =
    let sb = StringBuilder()
    let line (s: string) = sb.AppendLine s |> ignore
    line "# 静的な検査（起こりうる全ての世界の形）"
    line ""
    line "シミュレーションを回さず、更新式の木だけから出した値です。全ての形で違反が 0 なら、どの形でも"
    line "（1）在庫の揺れは毎日 ρ 倍以下に縮み、平衡はただ1つ、（2）カオスも持続する振動も起きない、が保証されます。"
    line ""
    line $"- 起こりうる世界の形：{all.Length} 通り"
    let violations =
        [ for c, r in all do
              for KeyValue(_, gr) in r.Goods do
                  for v in gr.Check.Violations do
                      yield $"{Config.describe w c}／{goodName w gr.Check.Good}：{v}"
              for v in r.BuffaloViolations do
                  yield $"{Config.describe w c}：{v}" ]
    line $"- 違反：{violations.Length} 件"
    for v in violations |> List.truncate 50 do
        line $"  - {v}"
    line ""
    line "## 財ごとの縮小率（全ての形での最悪）"
    line ""
    line "| 財 | 最悪の ρ（1日） | 揺れが半分になる日数の上限 | 1日の刻みの数（最大） | 平衡で床に張り付く町がある形の数 |"
    line "|---|---|---|---|---|"
    for g in w.Goods do
        let rows = all |> List.map (fun (_, r) -> r.Goods[g.Id])
        let worst = rows |> List.maxBy _.Check.RhoPerDay
        let subMax = rows |> List.map _.Check.SubSteps |> List.max
        let floorCount = rows |> List.filter (fun gr -> gr.Steady |> Option.exists (fun s -> not s.FloorBound.IsEmpty)) |> List.length
        line $"| {g.Name} | {f3 worst.Check.RhoPerDay} | {f1 worst.Check.HalfLifeDays} | {subMax} | {floorCount} |"
    line ""
    line "## バッファロー（全ての形）"
    line ""
    line "| 地域 | 平衡の割合 B*/K の最小 | 最大 | r + h の最大（≤ 1 なら単調） |"
    line "|---|---|---|---|"
    for b in w.Buffalo do
        let shares = all |> List.map (fun (_, r) -> Buffalo.equilibriumShare w r.State b)
        let rh = all |> List.map (fun (_, r) -> float (b.GrowthPerDay + Buffalo.hunt w r.State b)) |> List.max
        line $"| {b.Name} | {f2 (List.min shares)} | {f2 (List.max shares)} | {f4 rh} |"
    sb.ToString()

let historyReport (w: World) (start: DateOnly) (path: (DateOnly * Event option * Config.Config * Analysis.ConfigResult) list) =
    let sb = StringBuilder()
    let line (s: string) = sb.AppendLine s |> ignore
    line $"# 史実の順路（開始 {date start}）"
    line ""
    line "出来事を史実の日付の順に1つずつ済ませていった各形の、平衡での値段と儲かる旅です。"
    line "平衡の値段は「その形のまま十分時間が経てば落ち着く値段」で、計算で出しています（シミュレーションではありません）。"
    line ""
    // 鉄道
    line "## 鉄道の開通の見込み"
    line ""
    for ch in w.Chains do
        match Railroad.estimate w path ch with
        | Some est ->
            line $"### {ch.Name}"
            line ""
            line $"- 着工：{date est.Start}"
            line $"- **保証された完成の幅：{date est.Earliest} 〜 {date est.Latest}**（どんな経済でもこの間に完成する）"
            line ""
            line "| 区間 | 史実 | 見込み | 野営地の充足率 | 速さ（マイル/日） |"
            line "|---|---|---|---|---|"
            for s in est.Stages do
                line $"| {s.Event.Name} | {date s.Historical} | {date s.Expected} | {f2 s.Satisfaction} | {f2 s.MilesPerDay} |"
            line ""
        | None -> ()
    // 各形
    for d, ev, c, r in path do
        let title = match ev with Some e -> $"{date d}：{e.Name}" | None -> $"{date d}：開始"
        line $"## {title}"
        line ""
        line $"世界の形：{Config.describe w c}"
        line ""
        let towns = w.Towns |> List.filter (fun t -> r.State.Towns.Contains t.Id)
        line ("| 町 | " + (w.Goods |> List.map _.Name |> String.concat " | ") + " |")
        line ("|---|" + (w.Goods |> List.map (fun _ -> "---") |> String.concat "|") + "|")
        for t in towns do
            let cells =
                w.Goods |> List.map (fun g -> Analysis.price r g.Id t.Id |> Option.map money |> Option.defaultValue "—")
            line ($"| {t.Name} | " + String.concat " | " cells + " |")
        line ""
        for b in w.Buffalo do
            line $"- バッファロー（{b.Name}）：平衡の割合 {f2 (Buffalo.equilibriumShare w r.State b)}・時定数 {f0 (Buffalo.timeConstantDays w r.State b)} 日"
        for ch, town, _ in r.State.Camps do
            line $"- {ch.Name}の工事の野営地：{townName w town}（充足率 {f2 (Railroad.satisfaction w r ch)}）"
        line ""
        line "**儲かる旅（1日あたりの利益の上位、荷馬車の段ごと）**"
        line ""
        line "| 荷馬車 | 出発 → 到着 | 財 | 量 | 仕入れ平均 | 売値平均 | 日数 | 水の重さ | 利益 | 1日あたり |"
        line "|---|---|---|---|---|---|---|---|---|---|"
        for wagon in w.Player.Wagons do
            let plans =
                Trip.allPlans w r wagon
                |> List.filter (fun p -> p.Profit > 0.0)
                |> List.sortByDescending (fun p -> p.PerDay, p.Origin, p.Dest, p.Good)
                |> List.truncate 3
            if plans.IsEmpty then line $"| {wagon.Name} | （利益の出る旅なし） | | | | | | | | |"
            for p in plans do
                line
                    $"| {wagon.Name} | {townName w p.Origin} → {townName w p.Dest} | {goodName w p.Good} | {f1 p.Quantity} | {money p.BuyAvg} | {money p.SellAvg} | {f1 p.Days} | {f0 p.WaterLb} | {money p.Profit} | {money p.PerDay} |"
        line ""
        let contracts =
            w.Player.Wagons
            |> List.collect (fun wagon -> Trip.contractPlans w r wagon |> List.map (fun cp -> wagon, cp))
            |> List.filter (fun (_, cp) -> cp.Feasible)
            |> List.groupBy (fun (_, cp) -> cp.Contract.Id)
        if not contracts.IsEmpty then
            line "**納品契約（期限に間に合う中で最良の仕入れ先と荷馬車）**"
            line ""
            line "| 契約 | 荷馬車 | 仕入れ先 | 往復 | 日数 | 利益 |"
            line "|---|---|---|---|---|---|"
            for _, xs in contracts do
                let wagon, cp = xs |> List.maxBy (fun (_, cp) -> cp.Profit)
                line $"| {cp.Contract.Name} | {wagon.Name} | {townName w cp.Source} | {cp.Trips} | {f0 cp.Days} | {money cp.Profit} |"
            line ""
    sb.ToString()

[<EntryPoint>]
let main argv =
    let dataDir = if argv.Length > 0 then argv[0] else "data"
    let outDir = if argv.Length > 1 then argv[1] else "reports"
    let start = if argv.Length > 2 then DateOnly.ParseExact(argv[2], "yyyy-MM-dd") else DateOnly(1865, 7, 1)
    let w = Data.load dataDir
    let sw = Diagnostics.Stopwatch.StartNew()
    let all = Config.enumerate w |> List.map (fun c -> c, Analysis.run w c)
    let path = Config.historicalPath w start |> List.map (fun (d, ev, c) -> d, ev, c, Analysis.run w c)
    Directory.CreateDirectory outDir |> ignore
    File.WriteAllText(Path.Combine(outDir, "checks.md"), checksReport w all)
    File.WriteAllText(Path.Combine(outDir, "history.md"), historyReport w start path)
    let bad = all |> List.sumBy (fun (_, r) -> (r.Goods |> Seq.sumBy (fun (KeyValue(_, g)) -> g.Check.Violations.Length)) + r.BuffaloViolations.Length)
    eprintfn "世界の形 %d 通り・違反 %d 件・%d ms" all.Length bad sw.ElapsedMilliseconds
    if bad = 0 then 0 else 1
