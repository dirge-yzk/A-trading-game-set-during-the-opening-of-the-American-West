/// 設計表の出力。仕様（data/）を変えたら、これを回して reports/ の差分を見る。
///
///   dotnet run --project src/Frontier.Report -- [データのフォルダ] [出力のフォルダ] [開始日 yyyy-MM-dd]
///
/// 出力：
///   reports/checks.md  … 起こりうる全ての世界の形についての静的な検査（単調性・縮小率・バッファロー）
///   reports/history.md … 史実の順路の各形の平衡の価格、鉄道の開通の見込み、儲かる旅、納品契約
///   reports/towns.md   … 町の特色（名物・高い物・物価の水準・似すぎた町の組）
///   play：reports/playthrough*.md・fog.md・features.md … 1日1ターンで回した記録と、仕組みの入り切りの比べ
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
    line "- 行商人の方針（欲張り）：知っている値段で、近い町を最大3か所まで順に寄る道筋を比べ、1日あたりの見込み利益が一番大きい物を選ぶ。道筋ごとに、何種類の財をどこで買ってどこで売るかを割り当てる（積み合わせ）。選んだ道筋は終わりまで予定どおりに進み、終わりの町で選び直す。霧のときは、値段を知らない町を基準価格だと見込む。神の目線のときは、行き先の値段を「その日の値段」と「平衡の値段」の安い方で見積もる"
    line "- 編成の買い替え：次の編成との差（荷馬車と家畜）をその町の市場で売り買いする。正味の代金の2倍の所持金があり、次の編成で組める一番良い道筋の1日あたりの見込みが今より大きいときだけ替える"
    line "- 運送契約：今いる町の依頼（その日の陸路の流れから出る）を、道筋の空いた積荷に載せて運ぶ。報酬は固定（前金は引き受けたとき、残りは届けたとき）。荷は荷主の物で、町の市場には出ない"
    line "- 情報（霧のとき）：新聞のある町では新聞を買う（全ての町の値段が道のりの分だけ古く入る・鉄道の工事の報つき）。電信局のある町では、所持金が $150 以上なら、近い電信局の町のうち値段が 10 日より古い所を 2 か所まで問い合わせる（前日の値段）"
    line "- 預ける：道筋の終わりで「編成で行く」と「編成を預けて人と積荷だけ鉄道で行く」を比べて良い方。預けた編成はその町でしか受け取れない"
    line "- 引退：待つ日が 60 日続いたら引退する（積荷を売り、資産で結末が決まる）"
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
    line ("| 日付 | " + String.concat " | " head + " | バッファロー | 所持金 | 資産 |")
    line ("|---|" + String.concat "|" (head |> List.map (fun _ -> "---")) + "|---|---|---|")
    for r in rows do
        if r.Date.Day = 1 then
            let cellsP = towns |> List.collect (fun t -> shown |> List.map (fun g -> Map.tryFind (t, g) r.Prices |> Option.map money |> Option.defaultValue "—"))
            let buf = r.Buffalo |> Seq.map (fun (KeyValue(_, v)) -> f2 v) |> String.concat " "
            line ($"| {date r.Date} | " + String.concat " | " cellsP + $" | {buf} | {money r.Money} | {money r.NetWorth} |")
    line ""
    line "## 結末"
    line ""
    let last = List.last rows
    let st = last.Stats
    match last.Retired with
    | Some(e, v) ->
        let d = rows |> List.find (fun r -> r.Retired.IsSome)
        line $"- {date d.Date} に引退：資産 {money v}　「{e.Name}」{e.Text}"
    | None ->
        let e = Sim.endingOf w last.NetWorth
        line $"- 最後の日まで行商を続けた：資産 {money last.NetWorth}　ここで引退すれば「{e.Name}」{e.Text}"
    line $"- 走った距離 {f0 st.Miles} マイル・運んだ重さ {f0 (st.HauledLb / 2000.0)} トン・寄った町 {st.Visited.Count}"
    line $"- 運送：届けた {st.ConsignDone} 件・遅れた {st.ConsignLate} 件・報酬 {money st.ConsignFees}　情報の代金 {money st.InfoSpent}　鉄道だけで動いた日 {st.RailOnlyDays}"
    sb.ToString()

/// 神の目線と戦場の霧の比べ（年ごと）。
let compareReport (w: World) (runs: (string * Sim.Row list) list) =
    let sb = StringBuilder()
    let line (s: string) = sb.AppendLine s |> ignore
    let sale = Text.RegularExpressions.Regex(@"（平均 \$[0-9.]+・仕入れとの差 \$(-?[0-9.]+)[^）]*）")
    line "# 神の目線と戦場の霧"
    line ""
    line "同じ世界・同じ行商人の方針で、知っていることだけを変えて回した結果です（神の目線と戦場の霧は、行商人だけの仕組みが全てあり。比べに、仕組みなしの霧も並べる）。"
    line ""
    line ("| 年 | " + (runs |> List.map (fun (n, _) -> $"{n}：売った回数 | {n}：利益 | {n}：損をした回数 | {n}：道筋 | {n}：1回の売りの財の数（平均） | {n}：区間の種類 | {n}：一番多い区間の割合 | {n}：待った日") |> String.concat " | ") + " |")
    line ("|---|" + (runs |> List.collect (fun _ -> [ "---"; "---"; "---"; "---"; "---"; "---"; "---"; "---" ]) |> String.concat "|") + "|")
    let years = runs |> List.collect (fun (_, rows) -> rows |> List.map (fun r -> r.Date.Year)) |> List.distinct |> List.sort
    for y in years do
        let cols =
            runs
            |> List.collect (fun (_, rows) ->
                let rs = rows |> List.filter (fun r -> r.Date.Year = y)
                let diffs = rs |> List.collect (fun r -> r.Actions |> List.collect (fun a -> [ for m in sale.Matches a -> float m.Groups[1].Value ]))
                let count (k: string) = rs |> List.sumBy (fun r -> r.Actions |> List.filter (fun a -> a.Contains k) |> List.length)
                let sells = rs |> List.collect (fun r -> r.Actions |> List.filter (fun a -> a.StartsWith "売る："))
                let perSell = if sells.IsEmpty then 0.0 else sells |> List.averageBy (fun a -> float (sale.Matches a).Count)
                [ string diffs.Length; money (List.sum diffs); string (diffs |> List.filter (fun d -> d < 0.0) |> List.length)
                  string (count "道筋を決める")
                  perSell.ToString("0.0", Globalization.CultureInfo.InvariantCulture)
                  // 区間（出発した町 → 次の町）の種類と、一番多い区間が全ての出発に占める割合
                  let legs =
                      rs |> List.collect (fun r ->
                          r.Actions |> List.choose (fun a ->
                              let m = Text.RegularExpressions.Regex.Match(a, "^→ (.+?)へ出発")
                              if m.Success then Some(r.Where.Split(" → ")[0], m.Groups[1].Value) else None))
                  string (legs |> List.distinct |> List.length)
                  (if legs.IsEmpty then "—" else
                       let top = legs |> List.countBy id |> List.maxBy snd |> snd
                       (100.0 * float top / float legs.Length).ToString("0", Globalization.CultureInfo.InvariantCulture) + "%")
                  string (count "で待つ") ])
        line ($"| {y} | " + String.concat " | " cols + " |")
    line ""
    line ("| 終わりの所持金 | " + (runs |> List.map (fun (n, rows) -> $"{n}：{money (List.last rows).Money}") |> String.concat " | ") + " |")
    line ("|---|" + (runs |> List.map (fun _ -> "---") |> String.concat "|") + "|")
    sb.ToString()

/// 比べる回し方：全部あり・全部なし・1つずつ足した物（霧）と、神の目線（全部あり）
let featureConfigs =
    let all, none = Sim.allFeatures, Sim.noFeatures
    [ "霧・全部あり", Sim.Fog, all
      "霧・全部なし", Sim.Fog, none
      "霧・運送だけ", Sim.Fog, { none with Freight = true }
      "霧・情報だけ", Sim.Fog, { none with Info = true }
      "霧・預けるだけ", Sim.Fog, { none with Storage = true }
      "霧・引退だけ", Sim.Fog, { none with Retire = true }
      "神の目線・全部あり", Sim.Omniscient, all ]

/// 序盤を越えられるか：始めの所持金を変えて 1867 年の終わりまで回し、資産を並べる。
let earlyReport (w: World) (start: DateOnly) (moneys: float list) (results: (string * (float * float * bool) list) list) =
    let sb = StringBuilder()
    let line (s: string) = sb.AppendLine s |> ignore
    line "# 序盤を越えられるか（始めの所持金を変えた比べ）"
    line ""
    line $"{date start} にオマハから始め、1867-12-31 の資産を並べる。序盤の行商人は所持金が薄く、小さな差で行き先が変わり、その後が大きく分かれる"
    line "（乱数は無いが、行商人の選び方が欲張りなので、始めの差が増幅される）。1回の結果で仕組みの効き目を決めないための表。"
    line ""
    line "- 越えた：資産 $1,000 以上"
    line "- 引：引退した（待つ日が 60 日続いた）"
    line ""
    line ("| 回し方 | 越えた | " + (moneys |> List.map (fun m -> "$" + f0 m) |> String.concat " | ") + " |")
    line ("|---|---|" + (moneys |> List.map (fun _ -> "---") |> String.concat "|") + "|")
    for name, xs in results do
        let ok = xs |> List.filter (fun (_, v, _) -> v >= 1000.0) |> List.length
        let cells = xs |> List.map (fun (_, v, r) -> (if r then "引 " else "") + "$" + f0 v)
        line ($"| {name} | {ok}/{xs.Length} | " + String.concat " | " cells + " |")
    sb.ToString()

/// 行商人だけの仕組み（運送・情報・預ける・引退）を入り切りして比べる。
let featuresReport (w: World) (runs: (string * Sim.Row list) list) =
    let sb = StringBuilder()
    let line (s: string) = sb.AppendLine s |> ignore
    line "# 行商人だけの仕組みの比べ"
    line ""
    line "運送契約（前金つき）・情報を買う（新聞と電信）・編成を預けて鉄道で動く・引退、を入り切りして回した結果です。"
    line "どれも世界の状態を読むだけで、町の在庫には書き戻しません（運送の荷は荷主の物で、市場に出ない）。値は data/services.json（全て仮）。"
    line ""
    line "## 終わり（引退したならその日、しなければ最後の日）"
    line ""
    line "| 回し方 | 資産 | 結末 | 引退した日 | 運送（届けた・遅れた） | 運送の報酬 | 情報の代金 | 鉄道だけで動いた日 | 待った日 | 走った距離 | 運んだ重さ | 寄った町 |"
    line "|---|---|---|---|---|---|---|---|---|---|---|---|"
    for name, rows in runs do
        let last = List.last rows
        let st = last.Stats
        let retiredOn = rows |> List.tryFind (fun r -> r.Retired.IsSome) |> Option.map (fun r -> date r.Date) |> Option.defaultValue "—"
        let ending = match last.Retired with Some(e, _) -> e | None -> Sim.endingOf w last.NetWorth
        let waited = rows |> List.sumBy (fun r -> r.Actions |> List.filter (fun a -> a.Contains "で待つ") |> List.length)
        line $"| {name} | {money last.NetWorth} | {ending.Name} | {retiredOn} | {st.ConsignDone}・{st.ConsignLate} | {money st.ConsignFees} | {money st.InfoSpent} | {st.RailOnlyDays} | {waited} | {f0 st.Miles} mi | {f0 (st.HauledLb / 2000.0)} トン | {st.Visited.Count} |"
    line ""
    line "1回ずつの結果です。序盤は所持金が薄く、小さな差でその後が大きく分かれるので、仕組みの効き目は early.md（始めの所持金を変えた比べ）と合わせて見てください。"
    line ""
    line "## 年末の資産"
    line ""
    line ("| 年 | " + (runs |> List.map fst |> String.concat " | ") + " |")
    line ("|---|" + (runs |> List.map (fun _ -> "---") |> String.concat "|") + "|")
    let years = (snd runs.Head) |> List.map (fun r -> r.Date.Year) |> List.distinct
    for y in years do
        let cols = runs |> List.map (fun (_, rows) -> rows |> List.filter (fun r -> r.Date.Year = y) |> List.last |> fun r -> money r.NetWorth)
        line ($"| {y} | " + String.concat " | " cols + " |")
    line ""
    line "## 年ごとの運送の報酬と情報の代金（霧・全部あり）"
    line ""
    line "| 年 | 運送の報酬 | 引き受けた回数 | 情報の代金 | 鉄道だけで動いた日 |"
    line "|---|---|---|---|---|"
    let main = snd runs.Head
    for y in years do
        let rs = main |> List.filter (fun r -> r.Date.Year = y)
        let taken = rs |> List.sumBy (fun r -> r.Actions |> List.filter (fun a -> a.StartsWith "運送を引き受ける") |> List.length)
        let railDays = rs |> List.filter (fun r -> r.RigStored && r.Where.Contains "→") |> List.length
        line $"| {y} | {money (rs |> List.sumBy _.ConsignFee)} | {taken} | {money (rs |> List.sumBy _.InfoSpent)} | {railDays} |"
    sb.ToString()

/// 種（乱数）ごとの出来事と資産、季節と出来事で値段がどう揺れるか。
let seedsReport (w: World) (seeds: int list) (runs: (int * string * Sim.Row list) list) (flat: Sim.Row list) =
    let sb = StringBuilder()
    let line (s: string) = sb.AppendLine s |> ignore
    line "# 種ごとの違い（季節と史実の出来事）"
    line ""
    line "出来事の始まる日・続く日数・強さは、ゲームごとの種で幅の中から引く（`data/variations.json`）。種を変えて同じ行商人（自動の操作）を回した。"
    line "強さは目標在庫の倍率（1 より小さいと品不足で値が上がる）か、流れの倍率（陸路・鉄道。小さいほど止まる）。生成：`dotnet run --project src/Frontier.Report -c Release -- seeds`"
    line ""
    line "## 出来事の時期と強さ"
    line ""
    line ("| 出来事 | 史実の始まり | " + (seeds |> List.map (fun s -> $"種 {s}") |> String.concat " | ") + " |")
    line ("|---|---|" + (seeds |> List.map (fun _ -> "---|") |> String.concat ""))
    let draws = seeds |> List.map (fun s -> Sim.drawShocks w s)
    for sh in w.Variation.Shocks do
        let cells =
            draws |> List.map (fun d ->
                let r = d |> List.find (fun r -> r.Shock.Id = sh.Id)
                let strength =
                    [ if sh.TargetFactor.IsSome then yield $"目標 ×{f2 r.Target}"
                      if sh.TrailFactor.IsSome then yield $"陸路 ×{f2 r.Trail}"
                      if sh.RailFactor.IsSome then yield $"鉄道 ×{f2 r.Rail}" ]
                $"{date r.Start}〜{date r.End}・" + String.concat "・" strength)
        line ($"| {sh.Name} | {sh.Date} | " + String.concat " | " cells + " |")
    line ""
    line "## 年末の資産"
    line ""
    let names = runs |> List.map (fun (_, n, _) -> n) |> List.distinct
    for n in names do
        line $"### {n}"
        line ""
        let mine = runs |> List.filter (fun (_, m, _) -> m = n)
        let years = mine |> List.collect (fun (_, _, rows) -> rows |> List.map _.Date.Year) |> List.distinct |> List.sort
        line ("| 年 | " + (mine |> List.map (fun (s, _, _) -> $"種 {s}") |> String.concat " | ") + " |")
        line ("|---|" + (mine |> List.map (fun _ -> "---|") |> String.concat ""))
        for y in years do
            let cols = mine |> List.map (fun (_, _, rows) -> rows |> List.filter (fun r -> r.Date.Year = y) |> List.tryLast |> Option.map (fun r -> money r.NetWorth) |> Option.defaultValue "")
            line ($"| {y} | " + String.concat " | " cols + " |")
        line ""
    // 季節と出来事の値段の揺れ：種 1 の霧・全部なしと、季節も出来事も無い世界（同じ操作）の、月の平均の値段
    let pairs = [ "denver", "grain"; "denver", "flour"; "salt_lake", "flour"; "cheyenne", "coal"; "fort_laramie", "robes"; "omaha", "robes" ]
    let (_, _, varied) = runs |> List.find (fun (s, n, _) -> s = List.head seeds && n = "霧・全部なし")
    let monthly (rows: Sim.Row list) (key: string * string) =
        rows
        |> List.choose (fun r -> Map.tryFind key r.Prices |> Option.map (fun p -> (r.Date.Year, r.Date.Month), p))
        |> List.groupBy fst
        |> List.map (fun (k, xs) -> k, List.averageBy snd xs)
        |> Map.ofList
    line $"## 月ごとの値段（種 {List.head seeds}・霧・全部なし。「なし」は季節も出来事も無い世界で同じ操作）"
    line ""
    line "行商人の売り買いでも値段は動くので、差の全てが季節と出来事の効きではない。"
    line ""
    line ("| 月 | " + (pairs |> List.map (fun (t, g) -> $"{townName w t}の{goodName w g} | なし") |> String.concat " | ") + " |")
    line ("|---|" + (pairs |> List.map (fun _ -> "---|---|") |> String.concat ""))
    let mv = pairs |> List.map (monthly varied)
    let mf = pairs |> List.map (monthly flat)
    let months = mv |> List.collect (fun m -> m |> Map.keys |> List.ofSeq) |> List.distinct |> List.sort
    for (y, m) in months do
        let cells =
            List.map2 (fun (a: Map<int * int, float>) (b: Map<int * int, float>) ->
                let v = Map.tryFind (y, m) a |> Option.map f2 |> Option.defaultValue ""
                let u = Map.tryFind (y, m) b |> Option.map f2 |> Option.defaultValue ""
                v + " | " + u) mv mf
        line ($"| {y}-{m:D2} | " + String.concat " | " cells + " |")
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
    if argv.Length > 0 && argv[0] = "early" then
        // dotnet run --project src/Frontier.Report -- early [データ] [出力]
        let dataDir = if argv.Length > 1 then argv[1] else "data"
        let outDir = if argv.Length > 2 then argv[2] else "reports"
        let w = Data.load dataDir
        let start = DateOnly(1865, 7, 1)
        let days = DateOnly(1868, 1, 1).DayNumber - start.DayNumber
        let moneys = [ 200.0 .. 20.0 .. 400.0 ]
        let sw = Diagnostics.Stopwatch.StartNew()
        let results =
            featureConfigs
            |> List.map (fun (n, k, f) ->
                n,
                moneys
                |> List.toArray
                |> Array.Parallel.map (fun m ->
                    let last = List.last (Sim.run w k f 1 start "omaha" m days)
                    m, last.NetWorth, last.Retired.IsSome)
                |> List.ofArray)
        Directory.CreateDirectory outDir |> ignore
        File.WriteAllText(Path.Combine(outDir, "early.md"), earlyReport w start moneys results)
        eprintfn "%d ms" sw.ElapsedMilliseconds
        0
    elif argv.Length > 0 && argv[0] = "seeds" then
        // dotnet run --project src/Frontier.Report -- seeds [種の数] [データ] [出力]
        let n = if argv.Length > 1 then int argv[1] else 5
        let dataDir = if argv.Length > 2 then argv[2] else "data"
        let outDir = if argv.Length > 3 then argv[3] else "reports"
        let w = Data.load dataDir
        let start = DateOnly(1865, 7, 1)
        let days = DateOnly(1872, 1, 1).DayNumber - start.DayNumber
        let seeds = [ 1 .. n ]
        let sw = Diagnostics.Stopwatch.StartNew()
        let jobs = [ for s in seeds do for name, k, f in [ featureConfigs[0]; featureConfigs[1] ] do yield s, name, k, f ]
        let runs = jobs |> List.toArray |> Array.Parallel.map (fun (s, name, k, f) -> s, name, Sim.run w k f s start "omaha" 300.0 days) |> List.ofArray
        // 調べるとき：DUMP_DIR を置くと、種と回し方ごとの1日ごとの記録を seed<種>-<番号>.csv で書き出す
        match Environment.GetEnvironmentVariable "DUMP_DIR" with
        | null | "" -> ()
        | dir -> runs |> List.iteri (fun i (s, _, r) -> File.WriteAllText(Path.Combine(dir, $"seed{s}-{i % 2}.csv"), playCsv w r))
        // 季節も出来事も無い世界（全ての月の倍率 1・出来事なし）
        let flatW =
            { w with
                Variation =
                    { Seasons =
                        { TrailFlow = List.replicate 12 1.0
                          Goods = []
                          Travel = { TrailSpeed = Map.empty; Grazing = List.replicate 12 1.0; DryWater = List.replicate 12 1.0; Closures = [] } }
                      Shocks = [] } }
        let flat = Sim.run flatW Sim.Fog Sim.noFeatures 1 start "omaha" 300.0 days
        Directory.CreateDirectory outDir |> ignore
        File.WriteAllText(Path.Combine(outDir, "seeds.md"), seedsReport w seeds runs flat)
        eprintfn "%d ms" sw.ElapsedMilliseconds
        0
    elif argv.Length > 0 && argv[0] = "play" then
        // dotnet run --project src/Frontier.Report -- play [ターン数] [データ] [出力]
        let days = if argv.Length > 1 then int argv[1] else 2375
        let dataDir = if argv.Length > 2 then argv[2] else "data"
        let outDir = if argv.Length > 3 then argv[3] else "reports"
        let start = DateOnly(1865, 7, 1)
        let w = Data.load dataDir
        let sw = Diagnostics.Stopwatch.StartNew()
        // 調べるとき：START_MONEY で始めの所持金を変える（既定 $300）
        let startMoney = match Environment.GetEnvironmentVariable "START_MONEY" with null | "" -> 300.0 | v -> float v
        let go k f = Sim.run w k f 1 start "omaha" startMoney days
        // 比べる回し方：全部あり・全部なし・1つずつ足した物（霧）と、神の目線（全部あり）
        let configs = featureConfigs
        let runs =
            configs
            |> List.mapi (fun i (n, k, f) ->
                // 調べるとき：ONLY=2 なら3番目の回し方だけ回す（ほかは空）
                match Environment.GetEnvironmentVariable "ONLY" with
                | null | "" -> n, go k f
                | only when only = string i -> n, go k f
                | _ -> n, [])
        // 調べるとき：DUMP_DIR を置くと、全ての回し方の1日ごとの記録を run<番号>.csv で書き出す
        match Environment.GetEnvironmentVariable "DUMP_DIR" with
        | null | "" -> ()
        | dir -> runs |> List.iteri (fun i (_, r) -> if not r.IsEmpty then File.WriteAllText(Path.Combine(dir, $"run{i}.csv"), playCsv w r))
        let rows = snd runs[0]
        let god = snd (List.last runs)
        Directory.CreateDirectory outDir |> ignore
        File.WriteAllText(Path.Combine(outDir, "playthrough.md"), playReport w Sim.Fog start rows 120)
        File.WriteAllText(Path.Combine(outDir, "playthrough.csv"), playCsv w rows)
        File.WriteAllText(Path.Combine(outDir, "playthrough-omniscient.md"), playReport w Sim.Omniscient start god 0)
        File.WriteAllText(Path.Combine(outDir, "fog.md"), compareReport w [ "神の目線", god; "戦場の霧", rows; "霧・仕組みなし", snd runs[1] ])
        File.WriteAllText(Path.Combine(outDir, "features.md"), featuresReport w runs)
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
