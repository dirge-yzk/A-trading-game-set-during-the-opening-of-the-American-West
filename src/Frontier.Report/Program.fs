/// 設計表の出力。仕様（data/）を変えたら、これを回して reports/ の差分を見る。
///
///   dotnet run --project src/Frontier.Report -- [データのフォルダ] [出力のフォルダ] [開始日 yyyy-MM-dd]
///
/// 出力：
///   reports/checks.md  … 起こりうる全ての世界の形についての静的な検査（単調性・縮小率・バッファロー）
///   reports/history.md … 史実の順路の各形の平衡の価格、鉄道の開通の見込み、儲かる旅、納品契約
///   reports/towns.md   … 町の特色（名物・高い物・物価の水準・似すぎた町の組）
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
        line "**儲かる旅（1日あたりの利益の上位、編成ごと）**"
        line ""
        line "| 編成 | 出発 → 到着 | 財 | 量 | 仕入れ平均 | 売値平均 | 日数 | 水の重さ | 利益 | 1日あたり |"
        line "|---|---|---|---|---|---|---|---|---|---|"
        for wagon in w.Player.Outfits |> List.map (Rig.ofOutfit w) do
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
            w.Player.Outfits
            |> List.map (Rig.ofOutfit w)
            |> List.collect (fun wagon -> Trip.contractPlans w r wagon |> List.map (fun cp -> wagon, cp))
            |> List.filter (fun (_, cp) -> cp.Feasible)
            |> List.groupBy (fun (_, cp) -> cp.Contract.Id)
        if not contracts.IsEmpty then
            line "**納品契約（期限に間に合う中で最良の仕入れ先と編成）**"
            line ""
            line "| 契約 | 編成 | 仕入れ先 | 往復 | 日数 | 利益 |"
            line "|---|---|---|---|---|---|"
            for _, xs in contracts do
                let wagon, cp = xs |> List.maxBy (fun (_, cp) -> cp.Profit)
                line $"| {cp.Contract.Name} | {wagon.Name} | {townName w cp.Source} | {cp.Trips} | {f0 cp.Days} | {money cp.Profit} |"
            line ""
    sb.ToString()

/// 町の特色（平衡の値段から。開始の形・大陸横断鉄道がつながった形・最後の形）。
let townsReport (w: World) (path: (DateOnly * Event option * Config.Config * Analysis.ConfigResult) list) =
    let sb = StringBuilder()
    let line (s: string) = sb.AppendLine s |> ignore
    let pct (x: float) = (if x >= 0.0 then "+" else "−") + f0 (abs (exp x - 1.0) * 100.0) + "%"
    line "# 町の特色"
    line ""
    line "平衡の値段から出した、町ごとの名物と高い物です（シミュレーションは使っていません）。"
    line ""
    line "- 相対価格：その財を扱う町の中央値と比べた値段"
    line "- 名物：中央値より 15% 以上安い物、その町で作っている物（自給の度合い > 1）、扱う町が 3 つ以下で中央値以下の物"
    line "- 物価の水準：積荷の財の相対価格の平均"
    line $"- 町の距離：両方で扱う財は相対価格の差、片方だけが扱う財は 1 として平均。{Character.similarThreshold} 未満は「似すぎ」"
    line ""
    let picks =
        [ yield "開始の形", List.head path
          match path |> List.tryFind (fun (_, ev, _, _) -> ev |> Option.exists (fun e -> e.Id = "up_promontory")) with
          | Some x -> yield "大陸横断鉄道がつながった形", x
          | None -> ()
          yield "最後の形", List.last path ]
    for title, (d, _, c, r) in picks do
        let ps = Character.profiles w r
        line $"## {title}（{date d}）"
        line ""
        line $"世界の形：{Config.describe w c}"
        line ""
        line "| 町 | 物価の水準 | 扱う財の数 | 名物 | 高い物 |"
        line "|---|---|---|---|---|"
        for p in ps do
            let show xs = xs |> List.map (fun (g, x) -> $"{goodName w g} {pct x}") |> String.concat "、"
            line $"| {townName w p.Town} | {pct p.Level} | {p.Rel.Count} | {show p.Specialties} | {show p.Dear} |"
        line ""
        line "**近い町の組（上位 6）**"
        line ""
        line "| 町 | 町 | 距離 |"
        line "|---|---|---|"
        for p in Character.pairs ps |> List.truncate 6 do
            line $"| {townName w p.A} | {townName w p.B} | {f3 p.Distance} |"
        line ""
        match Character.warnings w ps with
        | [] -> line "- 設計の警告：なし"
        | ws ->
            for x in ws do
                line $"- 設計の警告：{x}"
        line ""
    sb.ToString()

/// 1日1ターンで回した記録（見るための物。保証には使わない）。
let playReport (w: World) (knowledge: Sim.Knowledge) (start: DateOnly) (rows: Sim.Row list) (dailyDays: int) =
    let sb = StringBuilder()
    let line (s: string) = sb.AppendLine s |> ignore
    let flowText (f: Sim.FlowLog) =
        let name id = w.Towns |> List.tryFind (fun t -> t.Id = id) |> Option.map _.Name |> Option.orElse (w.Externals |> List.tryFind (fun e -> e.Id = id) |> Option.map _.Name) |> Option.defaultValue id
        $"{name f.From}→{name f.To} {goodName w f.Good} {f1 f.Quantity}"
    let cells (xs: string list) = if xs.IsEmpty then "" else String.concat "<br>" xs
    line $"# 1日1ターンの記録（開始 {date start}）"
    line ""
    line "保証のためではなく、1日ずつ何が起きるかを見るための記録です。乱数は使っていないので、何度回しても同じになります。"
    line ""
    match knowledge with
    | Sim.Fog ->
        line "- 行商人の知っていること：**戦場の霧**。今いる町のその日の値段と、隣の町の噂（距離 / 噂の速さ 日前の値段）だけ。知った値段は覚えているが古くなる"
    | Sim.Omniscient ->
        line "- 行商人の知っていること：**神の目線**。全ての町のその日の値段と平衡の値段を知っている"
    line ""
    line $"- 行商人：オマハから、所持金 $300・{w.Player.Outfits.Head.Name}で始める"
    line "- 行商人の方針（欲張り）：知っている値段で、1日あたりの見込み利益が一番大きい旅を選ぶ。空荷で別の町へ移ってから仕入れる旅も比べる。神の目線のときは、行き先の値段を「その日の値段」と「平衡の値段」の安い方で見積もる"
    line "- 編成の買い替え：次の編成との差（荷馬車と家畜）をその町の市場で売り買いする。正味の代金の2倍の所持金があれば替える"
    line "- 見えない商人の流れ：その日の流量（1刻みの流量 × 刻みの数）。金額の大きい順に3本"
    line "- 全ての日の数字は playthrough.csv"
    line ""
    line $"## 最初の {dailyDays} ターン（毎日）"
    line ""
    line "| ターン | 日付 | 行商人のいる所 | 行商人と町のやり取り | 所持金 | 積荷 | 知っている値段 | 世界の出来事 | 鉄道の工事 | 見えない商人の主な流れ |"
    line "|---|---|---|---|---|---|---|---|---|---|"
    for r in rows |> List.truncate dailyDays do
        line $"| {r.Day + 1} | {date r.Date} | {r.Where} | {cells r.Actions} | {money r.Money} | {r.Cargo} | {r.Info} | {cells r.Events} | {cells r.Rail} | {cells (r.Flows |> List.truncate 3 |> List.map flowText)} |"
    line ""
    line "## それ以降（行商人のやり取りか、世界の出来事があったターンだけ）"
    line ""
    line "| ターン | 日付 | 行商人と町のやり取り | 所持金 | 積荷 | 知っている値段 | 世界の出来事 |"
    line "|---|---|---|---|---|---|---|"
    for r in rows |> List.skip (min dailyDays rows.Length) do
        if not r.Actions.IsEmpty || not r.Events.IsEmpty then
            line $"| {r.Day + 1} | {date r.Date} | {cells r.Actions} | {money r.Money} | {r.Cargo} | {r.Info} | {cells r.Events} |"
    line ""
    let shown = [ "flour"; "ox" ] |> List.filter (fun g -> w.Goods |> List.exists (fun x -> x.Id = g))
    line ("## 月初めの値段（" + (shown |> List.map (goodName w) |> String.concat "・") + "）と所持金")
    line ""
    let towns = [ "omaha"; "north_platte"; "cheyenne"; "denver"; "salt_lake" ]
    let head = towns |> List.collect (fun t -> shown |> List.map (fun g -> $"{townName w t} {goodName w g}"))
    line ("| 日付 | " + String.concat " | " head + " | バッファロー | 所持金 |")
    line ("|---|" + String.concat "|" (head |> List.map (fun _ -> "---")) + "|---|---|")
    for r in rows do
        if r.Date.Day = 1 then
            let cellsP = towns |> List.collect (fun t -> shown |> List.map (fun g -> Map.tryFind (t, g) r.Prices |> Option.map money |> Option.defaultValue "—"))
            let buf = r.Buffalo |> Seq.map (fun (KeyValue(_, v)) -> f2 v) |> String.concat " "
            line ($"| {date r.Date} | " + String.concat " | " cellsP + $" | {buf} | {money r.Money} |")
    sb.ToString()

/// 神の目線と戦場の霧の比べ（年ごと）。
let compareReport (w: World) (runs: (string * Sim.Row list) list) =
    let sb = StringBuilder()
    let line (s: string) = sb.AppendLine s |> ignore
    let sale = Text.RegularExpressions.Regex(@"を売る（平均 \$[0-9.]+・売上 \$[0-9.]+・仕入れとの差 \$(-?[0-9.]+)）")
    line "# 神の目線と戦場の霧"
    line ""
    line "同じ世界・同じ行商人の方針で、知っていることだけを変えて回した結果です。"
    line ""
    line ("| 年 | " + (runs |> List.map (fun (n, _) -> $"{n}：売った回数 | {n}：利益 | {n}：損をした回数 | {n}：空荷の移動 | {n}：待った日") |> String.concat " | ") + " |")
    line ("|---|" + (runs |> List.collect (fun _ -> [ "---"; "---"; "---"; "---"; "---" ]) |> String.concat "|") + "|")
    let years = runs |> List.collect (fun (_, rows) -> rows |> List.map (fun r -> r.Date.Year)) |> List.distinct |> List.sort
    for y in years do
        let cols =
            runs
            |> List.collect (fun (_, rows) ->
                let rs = rows |> List.filter (fun r -> r.Date.Year = y)
                let diffs = rs |> List.collect (fun r -> r.Actions |> List.collect (fun a -> [ for m in sale.Matches a -> float m.Groups[1].Value ]))
                let count (k: string) = rs |> List.sumBy (fun r -> r.Actions |> List.filter (fun a -> a.Contains k) |> List.length)
                [ string diffs.Length; money (List.sum diffs); string (diffs |> List.filter (fun d -> d < 0.0) |> List.length); string (count "空荷で"); string (count "で待つ") ])
        line ($"| {y} | " + String.concat " | " cols + " |")
    line ""
    line ("| 終わりの所持金 | " + (runs |> List.map (fun (n, rows) -> $"{n}：{money (List.last rows).Money}") |> String.concat " | ") + " |")
    line "|---|---|"
    sb.ToString()

/// 見えない商人を「流れ」から「エージェント（行商人と同じ欲張りの判断）」に替えた実験の比べ。
let agentsReport (w: World) (runs: (string * string * Sim.Row list) list) =
    let sb = StringBuilder()
    let line (s: string) = sb.AppendLine s |> ignore
    let staples = w.Goods |> List.filter (fun g -> g.Staple.IsSome) |> List.map _.Id |> Set.ofList
    let series (rows: Sim.Row list) =
        rows.Head.Prices |> Map.keys |> Seq.filter (fun (_, g) -> staples.Contains g)
        |> Seq.map (fun k -> k, rows |> List.choose (fun r -> Map.tryFind k r.Prices) |> Array.ofList)
        |> Seq.filter (fun (_, xs) -> xs.Length = rows.Length) |> List.ofSeq
    // 日ごとの値段の動き：|Δ ln p| の平均
    let vol (rows: Sim.Row list) =
        series rows |> List.averageBy (fun (_, xs) -> Array.pairwise xs |> Array.averageBy (fun (a, b) -> abs (log b - log a)))
    // 揺れ：ln p と、その前後 30 日の平均との差の大きさ（ゆっくりした動きを除いた、行ったり来たりの大きさ）
    let wobble (rows: Sim.Row list) =
        series rows
        |> List.averageBy (fun (_, xs) ->
            let l = xs |> Array.map log
            [| for i in 15 .. l.Length - 16 -> abs (l[i] - Array.average l[i - 15 .. i + 15]) |] |> Array.average)
    // 町どうしの値段のばらつき：財ごとの ln p の町の間の標準偏差（全ての日の平均）
    let spread (rows: Sim.Row list) =
        rows
        |> List.averageBy (fun r ->
            r.Prices |> Map.toList |> List.filter (fun ((_, g), _) -> staples.Contains g) |> List.groupBy (fun ((_, g), _) -> g)
            |> List.averageBy (fun (_, xs) ->
                let l = xs |> List.map (snd >> log)
                let m = List.average l
                sqrt (l |> List.averageBy (fun x -> (x - m) ** 2.0))))
    line "# 見えない商人をエージェントにしたら"
    line ""
    line "見えない商人を、今の「流れ」（値段の差に比例して物が動く式）から、行商人と同じ欲張りの判断で動く商人の群れに替えて回した実験です。"
    line "乱数は使っていません。"
    line ""
    line "- 値段の日ごとの動き：日用品の全ての町の |Δ ln 値段| の平均（%）"
    line "- 揺れ：値段と前後 30 日の平均との差（%）。ゆっくりした動きを除いた、行ったり来たりの大きさ"
    line "- 町の間のばらつき：財ごとの町の間の値段の差（ln の標準偏差、%）。小さいほど、物が町の間をよく動いている"
    line ""
    line "| 設定 | 説明 | 値段の日ごとの動き | 揺れ | 町の間のばらつき | 行商人の終わりの所持金 | 商人の終わりの所持金の合計 | 所持金が尽きた商人 |"
    line "|---|---|---|---|---|---|---|---|"
    for name, desc, rows in runs do
        let last = List.last rows
        line $"| {name} | {desc} | {f2 (vol rows * 100.0)}%% | {f2 (wobble rows * 100.0)}%% | {f1 (spread rows * 100.0)}%% | {money last.Money} | {money last.MerchantMoney} | {last.MerchantsBroke} |"
    line ""
    let keys = [ "denver", "flour"; "central_city", "flour"; "salt_lake", "flour"; "ogden", "groceries"; "omaha", "bacon"; "cheyenne", "lumber" ]
    for (t, g) in keys do
        line $"**{townName w t}の{goodName w g}（月初めの値段）**"
        line ""
        line ("| 日付 | " + (runs |> List.map (fun (n, _, _) -> n) |> String.concat " | ") + " |")
        line ("|---|" + (runs |> List.map (fun _ -> "---") |> String.concat "|") + "|")
        let (_, _, first) = runs.Head
        for i, r in List.indexed first do
            if r.Date.Day = 1 && (r.Date.Month - 1) % 3 = 0 then
                let cells =
                    runs |> List.map (fun (_, _, rows) -> Map.tryFind (t, g) (List.item i rows).Prices |> Option.map money |> Option.defaultValue "—")
                line ($"| {date r.Date} | " + String.concat " | " cells + " |")
        line ""
    sb.ToString()

let playCsv (w: World) (rows: Sim.Row list) =
    let sb = StringBuilder()
    let q (s: string) = "\"" + s.Replace("\"", "\"\"") + "\""
    let keys = rows |> List.collect (fun r -> r.Prices |> Map.toList |> List.map fst) |> List.distinct |> List.sort
    sb.AppendLine("turn,date,where,actions,events,money,cargo,rail," + (keys |> List.map (fun (t, g) -> $"price:{t}:{g}") |> String.concat ",")) |> ignore
    for r in rows do
        let prices = keys |> List.map (fun k -> Map.tryFind k r.Prices |> Option.map f3 |> Option.defaultValue "")
        sb.AppendLine(
            String.concat "," ([ string (r.Day + 1); date r.Date; q r.Where; q (String.concat " / " r.Actions); q (String.concat " / " r.Events); f2 r.Money; q r.Cargo; q (String.concat " / " r.Rail) ] @ prices)) |> ignore
    sb.ToString()

[<EntryPoint>]
let main argv =
    if argv.Length > 0 && argv[0] = "agents" then
        // dotnet run --project src/Frontier.Report -- agents [商人の数] [ターン数]
        let n = if argv.Length > 1 then int argv[1] else 30
        let days = if argv.Length > 2 then int argv[2] else 2375
        let w = Data.load "data"
        let start = DateOnly(1865, 7, 1)
        let setup k keep : Sim.AgentSetup option = Some { Count = n; Knowledge = k; Outfit = "ox12"; Money = 1000.0; KeepInnerFlows = keep }
        let sw = Diagnostics.Stopwatch.StartNew()
        let runs =
            [ "A：流れ", "今の形（値段の差に比例する流れ）", Sim.runWith w Sim.Fog None start "omaha" 300.0 days
              "B：商人・全部を知る", $"町どうしの流れの代わりに {n} 人の商人。全ての町のその日の値段を知る", Sim.runWith w Sim.Fog (setup Sim.Current false) start "omaha" 300.0 days
              "C：商人・霧", $"町どうしの流れの代わりに {n} 人の商人。戦場の霧（今いる町と隣の噂）", Sim.runWith w Sim.Fog (setup Sim.Fog false) start "omaha" 300.0 days
              "D：流れ＋商人", $"流れはそのままで、{n} 人の商人（全部を知る）を足す", Sim.runWith w Sim.Fog (setup Sim.Current true) start "omaha" 300.0 days ]
        File.WriteAllText(Path.Combine("reports", "agents.md"), agentsReport w runs)
        eprintfn "%d 通り・%d ms" runs.Length sw.ElapsedMilliseconds
        0
    elif argv.Length > 0 && argv[0] = "play" then
        // dotnet run --project src/Frontier.Report -- play [ターン数] [データ] [出力]
        let days = if argv.Length > 1 then int argv[1] else 2375
        let dataDir = if argv.Length > 2 then argv[2] else "data"
        let outDir = if argv.Length > 3 then argv[3] else "reports"
        let start = DateOnly(1865, 7, 1)
        let w = Data.load dataDir
        let sw = Diagnostics.Stopwatch.StartNew()
        let rows = Sim.run w Sim.Fog start "omaha" 300.0 days
        let god = Sim.run w Sim.Omniscient start "omaha" 300.0 days
        Directory.CreateDirectory outDir |> ignore
        File.WriteAllText(Path.Combine(outDir, "playthrough.md"), playReport w Sim.Fog start rows 120)
        File.WriteAllText(Path.Combine(outDir, "playthrough.csv"), playCsv w rows)
        File.WriteAllText(Path.Combine(outDir, "playthrough-omniscient.md"), playReport w Sim.Omniscient start god 0)
        File.WriteAllText(Path.Combine(outDir, "fog.md"), compareReport w [ "神の目線", god; "戦場の霧", rows ])
        eprintfn "%d ターン・%d ms" rows.Length sw.ElapsedMilliseconds
        0
    else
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
        File.WriteAllText(Path.Combine(outDir, "towns.md"), townsReport w path)
        let bad = all |> List.sumBy (fun (_, r) -> (r.Goods |> Seq.sumBy (fun (KeyValue(_, g)) -> g.Check.Violations.Length)) + r.BuffaloViolations.Length)
        eprintfn "世界の形 %d 通り・違反 %d 件・%d ms" all.Length bad sw.ElapsedMilliseconds
        if bad = 0 then 0 else 1
