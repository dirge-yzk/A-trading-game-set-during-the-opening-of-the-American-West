/// 行商人を手で（人や AI が）動かす。1回の呼び出しで1つの操作をする。
///
///   ./play.sh <セーブ> new [種] [所持金]   新しいゲーム
///   ./play.sh <セーブ> <操作…>             操作する（help で一覧）
///
/// セーブは「種と所持金」と「状態を変えた操作の列」だけを持つテキスト（これが正本）。乱数は種で決まるので、再生すれば同じ状態に戻る。
/// 速くするため、横に途中の状態（<セーブ>.snap、gzip の JSON）を置き、次の呼び出しではそこから続きだけを再生する。
/// .snap は記録・データ・プログラムのどれかが変わると使われず（初めから再生して作り直す）、消しても困らない。
open System
open System.IO
open Frontier.Core

let intro (money: float) =
    $"""■ 西部の行商人（1865〜1871 年、ユニオン・パシフィック鉄道の沿線）

あなたは 1865 年 7 月 1 日、オマハにいる行商人。所持金 ${money:F0} と、ラバ2頭の軽い荷馬車を持っている。
町で安く買い、高く売れる町へ運んで、資産を増やす。1871 年 12 月 31 日でゲームは終わる（retire でいつでも引退できる）。
終わったときの資産（所持金＋積荷と編成をその町で売った額）で、行商をやめた後の暮らしが決まる：
  $1,000 未満：東部へ帰る / $1,000〜：農場を開く / $5,000〜：雑貨店を開く / $10,000〜：牧場を買う /
  $30,000〜：運送会社を興す / $75,000〜：悠々自適

知っておくこと：
- 値段は町の在庫で決まる。たくさん買えば値が上がり、たくさん売れば値が下がる。町の在庫は日がたつと少しずつ戻る。
- 分かるのは、今いる町の値段と、隣の町の噂（「〜が高い／安い」だけ）。新聞と電信で他の町の値段（少し古い）を買える。
- 人の食料と家畜の飼料も積荷。旅の間は積荷から毎日食べる。町に泊まる日は、宿代・食事・家畜の餌がかかる。
- 季節：冬は家畜の歩みが遅く、草が無いので飼料が余分に要る。牛は冬に山の道を越えられない。
- 鉄道がオマハから西へ延びていく。通った区間は汽車で速く行ける（編成ごと乗る運賃がかかる）。新しい町もできる。
- 史実の出来事（襲撃・雪・バッタなど）が値段や道に効く。いつ・どれだけかはゲームごとに違う。
- 運送の依頼を引き受けたり、編成を預けて人と積荷だけ汽車で動いたりもできる。
- お金の使い道：鉄道の町の土地（区画）を買って値上がりを待つ（終点が来ると上がり、去ると下がる）。
  軍の砦へ物を納める契約を、保証金を預けて請け負う（期限に遅れると保証金を失う）。土地と保証金も資産に数える。
"""

let snapPath (savePath: string) = savePath + ".snap"

/// 途中の状態の鍵：記録の行数と、「プログラム・データ・記録の初めの n 行」のハッシュ
let snapKey (dataDir: string) (lines: string list) =
    let code = typeof<Game.Session>.Assembly.ManifestModule.ModuleVersionId.ToString()
    let data =
        Directory.GetFiles(dataDir, "*.json") |> Array.sort |> Array.map (fun f -> Path.GetFileName f + "\n" + File.ReadAllText f) |> String.concat "\n"
    let text = code + "\n" + data + "\n" + String.concat "\n" lines
    let h = Security.Cryptography.SHA256.HashData(Text.Encoding.UTF8.GetBytes text)
    $"{lines.Length}:{Convert.ToHexString h}"

[<EntryPoint>]
let main argv =
    Console.OutputEncoding <- Text.Encoding.UTF8
    if argv.Length < 2 then
        eprintfn "使い方：play.sh <セーブ> new [種] [所持金]  /  play.sh <セーブ> <操作…>（help で一覧）"
        2
    else
        let savePath = argv[0]
        let dataDir = match Environment.GetEnvironmentVariable "FRONTIER_DATA" with null | "" -> "data" | d -> d
        let w = Data.load dataDir
        let inv = Globalization.CultureInfo.InvariantCulture
        let num (s: string) = Double.TryParse(s, Globalization.NumberStyles.Float, inv)
        let run (g: Game.Session) (words: string list) : Game.Outcome =
            let fail m = { Game.Text = "できない：" + m; Game.Changed = false }
            match words with
            | [ "status" ] | [ "look" ] -> Game.status g
            | [ "known" ] | [ "prices" ] -> Game.known g
            | [ "routes" ] -> Game.routes g "any"
            | [ "routes"; m ] -> Game.routes g m
            | [ "quote"; good; q ] ->
                match num q with
                | true, q -> Game.quote g good q
                | _ -> fail "量は数で"
            | [ "buy"; good; q ] ->
                match num q with
                | true, q -> Game.buy g good q
                | _ -> fail "量は数で"
            | [ "sell"; good ] | [ "sell"; good; "all" ] -> Game.sell g good None
            | [ "sell"; good; q ] ->
                match num q with
                | true, q -> Game.sell g good (Some q)
                | _ -> fail "量は数で"
            | [ "go"; town ] -> Game.go g town "any"
            | [ "go"; town; m ] when m = "any" || m = "trail" || m = "rail" -> Game.go g town m
            | [ "wait"; d ] ->
                match Int32.TryParse d with
                | true, d -> Game.wait g d
                | _ -> fail "日数は整数で"
            | [ "newspaper" ] -> Game.newspaper g
            | "telegraph" :: towns -> Game.telegraph g towns
            | [ "offers" ] -> Game.offers g
            | [ "accept"; key ] -> Game.accept g key None
            | [ "accept"; key; q ] ->
                match num q with
                | true, q -> Game.accept g key (Some q)
                | _ -> fail "量は数で"
            | [ "outfits" ] -> Game.outfits g
            | [ "outfit"; id ] -> Game.changeOutfit g id
            | [ "store" ] -> Game.store g
            | [ "retrieve" ] -> Game.retrieve g
            | [ "lots" ] -> Game.lots g
            | [ "buylot" ] -> Game.buyLot g 1
            | [ "buylot"; n ] ->
                match Int32.TryParse n with
                | true, n -> Game.buyLot g n
                | _ -> fail "数は整数で"
            | [ "selllot" ] -> Game.sellLot g None
            | [ "selllot"; n ] ->
                match Int32.TryParse n with
                | true, n -> Game.sellLot g (Some n)
                | _ -> fail "数は整数で"
            | [ "army" ] -> Game.army g
            | [ "sign"; id ] -> Game.sign g id
            | [ "supply"; id ] -> Game.supply g id None
            | [ "supply"; id; q ] ->
                match num q with
                | true, q -> Game.supply g id (Some q)
                | _ -> fail "量は数で"
            | [ "retire" ] -> Game.retire g
            | [ "help" ] -> { Game.Text = Game.help (); Game.Changed = false }
            | _ -> fail ("分からない操作：" + String.concat " " words + "（help で一覧）")
        match List.ofArray argv[1..] with
        | "new" :: rest ->
            let seed = match rest with s :: _ -> int s | [] -> 1
            let money = match rest with _ :: m :: _ -> float m | _ -> 300.0
            let g, heard = Game.newGame w seed money
            let header = $"{seed} {money.ToString(inv)}"
            File.WriteAllLines(savePath, [ header ])
            Game.writeSnapshot (snapPath savePath) (snapKey dataDir [ header ]) g
            printfn "%s" (intro money)
            if not heard.IsEmpty then printfn "噂を聞く：%s" (String.concat "／" heard)
            printfn "%s" (Game.status g).Text
            printfn "%s" (Game.help ())
            0
        | words ->
            if not (File.Exists savePath) then
                eprintfn "セーブ %s が無い（new で始める）" savePath
                2
            else
                let lines = File.ReadAllLines savePath |> List.ofArray
                let header = (List.head lines).Split ' '
                // 途中の状態（<セーブ>.snap）が、記録の初めの n 行と、同じデータとプログラムで作った物なら、そこから続きだけを再生する
                let g, start =
                    match Game.tryReadSnapshot (snapPath savePath) w with
                    | Some(key, g) ->
                        match key.Split ':' with
                        | [| n; _ |] when (match Int32.TryParse n with | true, n -> n >= 1 && n <= lines.Length && key = snapKey dataDir (List.truncate n lines) | _ -> false) ->
                            g, int n
                        | _ -> fst (Game.newGame w (int header[0]) (Double.Parse(header[1], inv))), 1
                    | None -> fst (Game.newGame w (int header[0]) (Double.Parse(header[1], inv))), 1
                for l in List.skip start lines do
                    if l.Trim() <> "" then run g (l.Split(' ', StringSplitOptions.RemoveEmptyEntries) |> List.ofArray) |> ignore
                let o = run g words
                printfn "%s" o.Text
                let lines = if o.Changed then lines @ [ String.concat " " words ] else lines
                if o.Changed then File.AppendAllLines(savePath, [ String.concat " " words ])
                if o.Changed || start < lines.Length then Game.writeSnapshot (snapPath savePath) (snapKey dataDir lines) g
                if Game.isOver g then printfn "（ゲームは終わった）"
                0
