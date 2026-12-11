/// 1日を1ターンとして世界を回す（見るための道具。保証には使わない）。
///
/// 1ターンの順番：
///   1. 史実の日付の出来事（鉄道以外の鎖）を済ませる
///   2. 行商人：旅の途中なら1日進んで食料を食べる。寄る所に着けば予定どおり売り買いして次へ。道筋の終わりなら、編成の買い替えを考え、新しい道筋を選ぶ
///   3. 町の在庫を1日進める（見えない商人の流れ・在庫の回復・工事の野営地の消費）
///   4. 鉄道の工事を進める（速さは野営地の充足率で決まる）。区間ができたら次の形へ
///   5. バッファローを1日進める
/// 乱数は使わない。何度回しても同じ結果になる。
///
/// 行商人の方針（欲張り）：近い町を最大3か所まで順に寄る道筋を全て比べ、1日あたりの見込み利益が一番大きい物を選ぶ。
/// 道筋ごとに、何種類の財をどこで買ってどこで売るかを一山ずつ割り当てる（Route.plan）。
/// 食料と飼料も積荷として市場で買い、旅の1日ごとに食べる（Route.plan が一番安い寄る所で買う予定を立てる）。
/// 選んだ道筋は終わりまで予定どおりに売り買いする（着くたびに選び直すと、売るのを先へ延ばし続けるため）。
/// 神の目線のときは、行き先の値段を「その日の値段」と「平衡の値段」の安い方で見積もる。
/// 知っていること（Knowledge）：
///   Omniscient … 神の目線。全ての町のその日の在庫と平衡を知っている（比べるための物）
///   Fog        … 戦場の霧。今いる町のその日の値段と、隣の町（道1本でつながる町）の噂だけが入る。
///                噂は「距離 / 噂の速さ」日前の値段（乱数は使わない＝古いことが霧）。一度知った値段は覚えているが古くなる。
///                計画は知っている値段で立てる。知らない町の値段は、その財の普通の値段（基準価格）と見込む
/// 旅の見込み（1日あたり）が「町で待つ1日の費用（宿・食事・餌）」より悪ければ、食料の30日分を残して積荷を売り、待つ。少し損をする旅でも、待つより損が小さければ出る。次の編成との差額の2倍の所持金があれば、その町の市場で荷馬車と家畜を売り買いして替える。
///
/// 行商人だけの仕組み（Features で入り切りする。世界の状態は読むだけ。data/services.json）：
///   運送契約 … 今いる町の依頼（その日の陸路の流れから出る）を、道筋の空いた積荷に載せて運ぶ。前金は引き受けたとき、残りは届けたとき
///   情報     … 霧のとき、新聞のある町では新聞を買う（全ての町の値段が道のりの分だけ古く入る）。電信局のある町では、
///              所持金が $150 以上なら、近い電信局の町のうち値段が 10 日より古い所を 2 か所まで問い合わせる（前日の値段）
///   預ける   … 道筋の終わりで「編成で行く」と「編成を預けて鉄道だけで行く（貨車1両まで積める）」を比べて良い方。預けた編成はその町でしか受け取れない
///   引退     … 待つ日が 60 日続いたら引退する（積荷を売り、資産で結末が決まる）
module Frontier.Core.Sim

open System
open Frontier.Core.Model
open Frontier.Core.Config

/// 積んでいる財（量と、仕入れた代金）
type Cargo = { Qty: float; Cost: float }

type Knowledge =
    | Omniscient
    | Fog

/// 行商人だけの仕組みの入り切り（比べるため）
type Features =
    { Freight: bool
      Info: bool
      Storage: bool
      Retire: bool }

let allFeatures = { Freight = true; Info = true; Storage = true; Retire = true }
let noFeatures = { Freight = false; Info = false; Storage = false; Retire = false }

/// 引き受けた運送の荷
type Consignment =
    { Id: string
      Good: string
      To: string
      Qty: float
      Lb: float
      /// 届けたときに受け取る残りの報酬
      FeeLeft: float
      /// 受け取った前金（遅れたら返す）
      Advance: float
      /// この日（ターンの番号）までに届ける
      DueDay: int }

/// 預けた編成
type Stored =
    { Town: string
      /// 1日の預け賃（餌と飼料と世話賃。預けた日のその町の値段で決める）
      CostPerDay: float
      /// 草が無い日に足される預け賃（干し草の分。草の無さ 0〜1 を掛ける。預けた日のその町の値段で決める）
      WinterExtraPerDay: float }

/// 持っている町の土地（区画の数と、買った代金の合計）
type LotHolding = { Count: int; Cost: float }

/// 結んだ軍の納入契約
type ArmyContract =
    { Id: string
      /// 納める町（駐屯地の近くの町）
      Town: string
      Good: string
      Qty: float
      Delivered: float
      /// 1単位の値段
      Price: float
      /// 預けた保証金（全て納めたら返る。期限に遅れたら没収）
      Bond: float
      DueDay: int }

/// 結末の記録のための数え上げ
type Stats =
    { /// 運んだ重さ（仕入れた物と運送の荷。食料は除く）
      HauledLb: float
      ConsignDone: int
      ConsignLate: int
      /// 受け取った運送の報酬（前金を含む・遅れの弁償を引く）
      ConsignFees: float
      InfoSpent: float
      Miles: float
      Visited: Set<string>
      /// 編成を預けて鉄道だけで動いた日
      RailOnlyDays: int
      /// 続けて待った日
      IdleDays: int }

let emptyStats = { HauledLb = 0.0; ConsignDone = 0; ConsignLate = 0; ConsignFees = 0.0; InfoSpent = 0.0; Miles = 0.0; Visited = Set.empty; RailOnlyDays = 0; IdleDays = 0 }

/// 旅の途中の区間（次に寄る所まで）
type Leg = { From: string; To: string; Days: float }

/// 知っている在庫（＝値段）と、それがいつの物か（ターンの番号）
/// 知っている在庫。Exact が false なら噂（「高い／安い」から見込んだ在庫）
type Known = { Stock: float; AsOf: int; Exact: bool }

type Player =
    { Money: float
      Town: string
      /// 今の編成（荷馬車と家畜）
      Outfit: Outfit
      /// 財 → 積んでいる量と仕入れの代金（何種類でも積める）
      Cargo: Map<string, Cargo>
      /// 旅の途中なら（次に寄る所までの区間, 残りの日数）
      Trip: (Leg * int) option
      /// 選んだ道筋と、次に着く（または今いる）寄る所の番号。道筋の終わりまで予定どおりに売り買いする
      Route: (Route.RoutePlan * int) option
      /// 知っている値段（町, 財）→ 在庫と日付（戦場の霧のとき）
      Known: Map<string * string, Known>
      /// 引き受けて運んでいる荷
      Consign: Consignment list
      /// （町, 行き先, 財）→ この日まで同じ依頼は出ない
      Taken: Map<string * string * string, int>
      /// 預けた編成（None なら連れている）
      Stored: Stored option
      Stats: Stats
      /// 引退したなら（結末, 資産）
      Retired: (Ending * float) option
      /// 町 → 持っている区画
      Lots: Map<string, LotHolding>
      /// 結んでいる軍の納入契約
      Army: ArmyContract list
      /// 結んだことのある入札（同じ入札は1度だけ）
      ArmySigned: Set<string> }

type FlowLog = { From: string; To: string; Good: string; Quantity: float }

type Row =
    { Day: int
      Date: DateOnly
      /// 行商人のいる所（旅の途中なら「A → B（残り n 日）」）
      Where: string
      /// 行商人と町のやり取り
      Actions: string list
      /// 世界の出来事
      Events: string list
      Money: float
      Cargo: string
      /// 鉄道の工事（鎖ごと）
      Rail: string list
      /// その日の見えない商人の流れ（金額の大きい順）
      Flows: FlowLog list
      /// 全ての町・財の値段（町, 財）→ 値段
      Prices: Map<string * string, float>
      /// バッファローの割合（地域ごと）
      Buffalo: Map<string, float>
      /// 行商人の知っている値段の様子（戦場の霧のとき。例：「9 町・平均 14 日前」）
      Info: string
      /// 資産（所持金＋積荷をここで売った額＋編成を預け先か今の町で売った額）
      NetWorth: float
      /// その日の運送の報酬・情報の代金
      ConsignFee: float
      InfoSpent: float
      /// 編成を預けているか
      RigStored: bool
      Stats: Stats
      Retired: (Ending * float) option }

type State =
    { Date: DateOnly
      Day: int
      Config: Config
      Result: Analysis.ConfigResult
      /// 財 → 町 → 在庫
      Stocks: Map<string, Map<string, float>>
      Buffalo: Map<string, float>
      /// 鉄道の鎖ごとの、今の区間でできた長さ
      Built: Map<string, float>
      Player: Player
      Knowledge: Knowledge
      /// 過去の在庫（新しい順・噂の元）
      History: Map<string, Map<string, float>> list
      /// 過去の世界の形と鉄道の工事の進み（新しい順・新聞の鉄道の報の元）
      RailHistory: (Config * Map<string, float>) list
      Features: Features
      /// このゲームの出来事（始まる日・終わる日・強さは乱数で決めた物）
      Shocks: ShockRun list
      /// このゲームの種（軍の入札の中身を決める）
      Seed: int
      /// 町の土地の1区画の値段（町ができてから）
      LotValue: Map<string, float>
      /// 町の終点の景気の強さ（種で決めた倍率）
      LotBoom: Map<string, float> }

/// 1つのゲームで起きる出来事：史実の出来事に、始まり・長さ・強さの乱数を当てた物。
and ShockRun =
    { Shock: Shock
      Start: DateOnly
      End: DateOnly
      /// 目標在庫の倍率・陸路と鉄道の流れの倍率（その出来事に無い効きは 1）
      Target: float
      Trail: float
      Rail: float }

/// 出来事の始まり・長さ・強さを、種から決める（同じ種なら同じゲームになる）。
let drawShocks (w: World) (seed: int) : ShockRun list =
    let rng = Random(seed)
    let pick (r: Range option) = match r with Some r -> r.Min + (r.Max - r.Min) * rng.NextDouble() | None -> 1.0
    [ for sh in w.Variation.Shocks do
          let start = DateOnly.ParseExact(sh.Date, "yyyy-MM-dd").AddDays(rng.Next(-sh.DateJitterDays, sh.DateJitterDays + 1))
          let days = sh.DurationDays + rng.Next(-sh.DurationJitterDays, sh.DurationJitterDays + 1)
          let target = pick sh.TargetFactor
          let trail = pick sh.TrailFactor
          let rail = pick sh.RailFactor
          yield { Shock = sh; Start = start; End = start.AddDays days; Target = target; Trail = trail; Rail = rail } ]

/// その日に効いている出来事
let activeShocks (s: State) = s.Shocks |> List.filter (fun r -> r.Start <= s.Date && s.Date < r.End)

/// その日の、系の倍率の値（Market.System.Params の並び）。季節 × 効いている出来事。
let paramValues (w: World) (s: State) (good: Good) (sys: Market.System) : float[] =
    let act = activeShocks s
    sys.Params
    |> Array.map (fun p ->
        let v =
            match p.Spec with
            | Market.TargetParam town ->
                let supply =
                    w.Towns |> List.tryFind (fun t -> t.Id = town) |> Option.bind (Market.marketOf good) |> Option.map _.Supply |> Option.defaultValue 1.0
                let season =
                    w.Variation.Seasons.Goods
                    |> List.filter (fun sg -> sg.Good = good.Id && Market.seasonApplies sg.Where supply)
                    |> List.fold (fun a sg -> a * Market.monthly sg.Months s.Date) 1.0
                act |> List.filter (fun r -> Market.shockHits r.Shock good town) |> List.fold (fun a r -> a * r.Target) season
            | Market.FlowParam(mode, routes) ->
                let season = if mode = "rail" then 1.0 else Market.monthly w.Variation.Seasons.TrailFlow s.Date
                act
                |> List.filter (fun r -> (Market.shockFlow r.Shock mode routes).IsSome)
                |> List.fold (fun a r -> a * (if mode = "rail" then r.Rail else r.Trail)) season
        min p.Hi (max p.Lo v))

/// 行商人が旅に使う世界の形：鉄道の倍率がある出来事（雪の封鎖など）の間は、その道の鉄道に乗れない
let travelState (w: World) (s: State) : Config.State =
    let closed = activeShocks s |> List.filter (fun r -> r.Shock.RailFactor.IsSome) |> List.collect (fun r -> r.Shock.Routes) |> Set.ofList
    { s.Result.State with RailOpen = Set.difference s.Result.State.RailOpen closed }

/// 式を読むときの値：在庫と、その日の倍率
let private envOf (w: World) (s: State) (g: string) (sys: Market.System) =
    let pv = paramValues w s (w.Goods |> List.find (fun x -> x.Id = g)) sys
    let pm = Array.zip (sys.Params |> Array.map _.Var) pv |> Map.ofArray
    fun (v: string) -> if v.StartsWith "P:" then pm[v] else s.Stocks[g][v.Substring 2]

let townName (w: World) id = w.Towns |> List.tryFind (fun t -> t.Id = id) |> Option.map _.Name |> Option.defaultValue id
let goodOf (w: World) id = w.Goods |> List.find (fun g -> g.Id = id)

let cellOf (s: State) : Trip.CellLookup =
    fun good town ->
        match Map.tryFind good s.Result.Goods with
        | Some gr ->
            gr.System.Cells
            |> List.tryFind (fun c -> c.Town = town)
            |> Option.map (fun c -> c, s.Stocks[good][town])
        | None -> None

/// 旅の計画で使う見積もり：出発地はその日の在庫。行き先は「その日の在庫」と「平衡の在庫」の多い方
/// （＝安い方の値段）で見積もる。縮小の保証で値段は平衡へ寄っていくので、着くまでに崩れる分を見込む。
let planLookup (s: State) (origin: string) : Trip.CellLookup =
    fun good town ->
        match cellOf s good town with
        | Some(c, st) when town <> origin ->
            let eq =
                match Map.tryFind good s.Result.Goods with
                | Some { Steady = Some r } -> r.Stocks[c.Var]
                | _ -> st
            Some(c, max st eq)
        | x -> x

/// 戦場の霧の見積もり：今いる町だけその日の在庫、ほかの町は知っている在庫。
/// 値段を知らない町は「その財の普通の値段（基準価格）」で売り買いできると見込む（行ってみないと分からない＝新規開拓の期待値）。
let fogLookup (s: State) (here: string) : Trip.CellLookup =
    fun good town ->
        match cellOf s good town with
        | Some(c, st) when town = here -> Some(c, st)
        | Some(c, _) ->
            match Map.tryFind (town, good) s.Player.Known with
            | Some k -> Some(c, k.Stock)
            | None -> Some(c, c.Ref)
        | None -> None

/// 今いる町の値段を見て、隣の町の噂を聞く。
/// 噂は「道のり / 噂の速さ」日前の物で、断片的：基準の値段から大きくずれた財の上位いくつかが「高い／安い」で届くだけ（data/player.json の注）。
/// 新しい知らせが古い知らせを置き換える（同じ日なら、正確な値段が噂に勝つ）。
let observe (w: World) (s: State) (p: Player) : Player * string list =
    let here = p.Town
    let nw = w.Player.News
    let mutable known = p.Known
    let heard = Collections.Generic.List<string>()
    let learn town good stock asOf exact =
        match Map.tryFind (town, good) known with
        | Some k when k.AsOf > asOf || (k.AsOf = asOf && (k.Exact || not exact)) -> ()
        | _ -> known <- Map.add (town, good) { Stock = stock; AsOf = asOf; Exact = exact } known
    for KeyValue(g, towns) in s.Stocks do
        match Map.tryFind here towns with
        | Some st -> learn here g st s.Day true
        | None -> ()
    for r in w.Routes do
        let other = if r.A = here then Some r.B elif r.B = here then Some r.A else None
        match other, Market.activeLeg (travelState w s) r with
        | Some o, Some(mode, leg) when s.Result.State.Towns.Contains o ->
            let speed = if mode = "rail" then nw.RailMilesPerDay else nw.RumorMilesPerDay
            let lag = max 1 (int (ceil (float (leg.Miles / speed))))
            match List.tryItem lag s.History with  // History[0] は今日の朝の在庫
            | Some past ->
                let devs =
                    [ for KeyValue(g, towns) in past do
                          if (goodOf w g).IsCargo then
                              match Map.tryFind o towns, cellOf s g o with
                              | Some st, Some(c, _) ->
                                  // 「普通の値段」はその町の今の普段の値段（普段の在庫での値段）。基準の値段と比べると、
                                  // 全部の町で上がった財（バッファローの毛皮など）がいつも「高い」になり、噂が何も伝えない
                                  let ratio = Market.priceAt c st / Market.priceAt c c.Normal
                                  if abs (ratio - 1.0) >= nw.RumorMinShare then yield g, c, ratio
                              | _ -> () ]
                    |> List.sortByDescending (fun (g, _, ratio) -> abs (log ratio), g)
                    |> List.truncate nw.RumorGoods
                let items =
                    [ for g, c, ratio in devs do
                          let high = ratio > 1.0
                          let guess = if high then 1.0 + nw.RumorGuessShare else 1.0 - nw.RumorGuessShare
                          // 見込みの値段：基準の値段 × guess。ただし前に知っていた値段がもっと噂の向きにずれていれば、そちらを残す
                          // （「高い」と聞いても、前から基準の倍だった物を安いと思い直さない）。ボットの読み方で、ゲームの決まりではない
                          let byRumor = c.Normal * guess ** (-1.0 / c.Eps)
                          let est =
                              match Map.tryFind (o, g) known with
                              | Some k when high -> min k.Stock byRumor
                              | Some k -> max k.Stock byRumor
                              | None -> byRumor
                          learn o g est (s.Day - lag) false
                          let word = if high then "高い" else "安い"
                          yield $"{(goodOf w g).Name}が{word}" ]
                if not items.IsEmpty then heard.Add($"{townName w o}（{lag} 日前）：" + String.concat "・" items)
            | None -> ()
        | _ -> ()
    { p with Known = known }, List.ofSeq heard

/// 形が変わったら系を組み直す。新しくできた町の在庫は、新しい形の平衡から始める
/// （目標在庫から始めると、開いた日だけ値段が飛んで、すぐ崩れる）。
/// その世界の形の解析（cache に覚える）
let resultOf (w: World) (cache: Collections.Generic.Dictionary<Config, Analysis.ConfigResult>) (c: Config) : Analysis.ConfigResult =
    match cache.TryGetValue c with
    | true, r -> r
    | _ ->
        let r = Analysis.run w c
        cache[c] <- r
        r

let private withConfig (w: World) (cache: Collections.Generic.Dictionary<Config, Analysis.ConfigResult>) (c: Config) (s: State) : State =
    let r = resultOf w cache c
    let stocks =
        r.Goods
        |> Map.map (fun g gr ->
            gr.System.Cells
            |> List.map (fun cell ->
                let old = Map.tryFind g s.Stocks |> Option.bind (Map.tryFind cell.Town)
                let eq = gr.Steady |> Option.map (fun st -> st.Stocks[cell.Var]) |> Option.defaultValue cell.Target
                cell.Town, old |> Option.defaultValue eq)
            |> Map.ofList)
    { s with Config = c; Result = r; Stocks = stocks }

let private advance (w: World) (chId: string) (s: State) =
    Map.add chId ((Map.tryFind chId s.Config |> Option.defaultValue 0) + 1) s.Config

/// 量の表示：1未満は小数2桁（食料は1日に 0.01 袋ほど）
let fmt (x: float) = x.ToString((if abs x < 1.0 then "0.00" else "0.0"), Globalization.CultureInfo.InvariantCulture)
let money (x: float) = "$" + x.ToString("0.00", Globalization.CultureInfo.InvariantCulture)

let private cargoText (w: World) (p: Player) =
    if p.Cargo.IsEmpty then "—"
    else p.Cargo |> Map.toList |> List.map (fun (g, c) -> $"{(goodOf w g).Name} {fmt c.Qty}") |> String.concat "・"

let private prices (w: World) (s: State) =
    [ for KeyValue(g, towns) in s.Stocks do
          for KeyValue(t, _) in towns do
              match cellOf s g t with
              | Some(c, st) -> yield (t, g), Market.priceAt c st
              | None -> () ]
    |> Map.ofList

/// その日の見えない商人の流れ（1刻みの流量 × 刻みの数で1日に直した近似）。
let private flowsToday (w: World) (s: State) =
    [ for KeyValue(g, gr) in s.Result.Goods do
          let env = envOf w s g gr.System
          for f in gr.System.Flows do
              let q = Expr.eval env f.Expr * float gr.System.SubSteps
              let name ep = match ep with Market.Inner t -> t | Market.Outer e -> e
              if abs q > 1e-9 then
                  let a, b = if q > 0.0 then name f.A, name f.B else name f.B, name f.A
                  yield { From = a; To = b; Good = g; Quantity = abs q } ]

/// 開始の状態：開始日までの出来事を済ませた形の平衡から始める（助走が要らない）。
let start (w: World) (cache: Collections.Generic.Dictionary<Config, Analysis.ConfigResult>) (date: DateOnly) (town: string) (moneyAtStart: float) : State =
    let c = atDate w date
    let empty =
        { Date = date; Day = 0; Config = c; Result = Unchecked.defaultof<_>; Stocks = Map.empty
          Buffalo = w.Buffalo |> List.map (fun b -> b.Id, 0.0) |> Map.ofList
          Built = Map.empty
          Player =
            { Money = moneyAtStart; Town = town; Outfit = w.Player.Outfits.Head; Cargo = Map.empty; Trip = None; Route = None; Known = Map.empty
              Consign = []; Taken = Map.empty; Stored = None; Stats = { emptyStats with Visited = Set.singleton town }; Retired = None
              Lots = Map.empty; Army = []; ArmySigned = Set.empty }
          Knowledge = Omniscient
          History = []
          RailHistory = []
          Features = allFeatures
          Shocks = []
          Seed = 0
          LotValue = Map.empty
          LotBoom = Map.empty }
    let s = withConfig w cache c empty
    let steady =
        s.Result.Goods
        |> Map.map (fun _ gr -> gr.Steady.Value.Stocks |> Seq.map (fun (KeyValue(v, x)) -> v.Substring 2, x) |> Map.ofSeq)
    { s with
        Stocks = steady
        // 開始より前も平衡だったとして、噂の元になる過去の在庫を埋める
        History = List.replicate 90 steady
        RailHistory = List.replicate 90 (c, Map.empty)
        Buffalo = w.Buffalo |> List.map (fun b -> b.Id, Buffalo.equilibriumShare w s.Result.State b * b.Capacity) |> Map.ofList }

/// 町に泊まる1日の費用：食事（旅の食料をその町の値段で × 倍率）＋宿代＋身の回りの費用＋家畜の餌（放牧の分と飼料）。
/// 家畜の飼料は旅と同じ量（季節で変えた編成なら、草の無い分の飼料も入る：町の周りの草も冬は雪の下）。
let townDayCost (w: World) (rig: Rig) (priceHere: string -> float) =
    let ts = w.Player.TownStay
    let board = w.Player.Ration |> Map.toList |> List.sumBy (fun (g, q) -> float q * priceHere g)
    board * ts.BoardMultiplier + float ts.LodgingPerDay + float w.Player.PersonalPerDay + float rig.UpkeepPerDay
    + (Trip.grainPerDay rig |> Map.toList |> List.sumBy (fun (g, q) -> q * priceHere g))

/// 今いる町の運送の依頼：その日の見えない商人の陸路の流れのうち、この町から出る物（data/services.json の注）。
let offersAt (w: World) (s: State) (town: string) : Route.Offer list =
    let f = w.Services.Freight
    let slowest = w.Goods |> List.choose _.Draft |> List.map (fun d -> float d.MilesPerDay) |> List.min
    let routeMiles id =
        w.Routes
        |> List.tryFind (fun r -> r.Id = id)
        |> Option.bind (fun r -> match r.Trail with Some l -> Some(float l.Miles) | None -> r.Rail |> Option.map (fun l -> float l.Miles))
        |> Option.defaultValue 0.0
    [ for KeyValue(g, gr) in s.Result.Goods do
          let good = goodOf w g
          if good.IsCargo then
              let env = envOf w s g gr.System
              for fl in gr.System.Flows do
                  match fl.Mode, fl.A, fl.B with
                  | "trail", Market.Inner a, Market.Inner b ->
                      let q = Expr.eval env fl.Expr * float gr.System.SubSteps
                      let from, dest = if q > 0.0 then a, b else b, a
                      let qty = abs q * float f.OfferWindowDays * f.OfferShare
                      let blocked = match Map.tryFind (town, dest, g) s.Player.Taken with Some d -> d > s.Day | None -> false
                      if from = town && not blocked && qty * float good.WeightLb >= 50.0 then
                          let miles = fl.Route.Split('+') |> Array.sumBy routeMiles
                          yield
                              { Id = $"{town}>{dest}>{g}"; To = dest; Good = g; Qty = qty; LbPerUnit = float good.WeightLb
                                FeePerUnit = fl.Cost * f.FeeShare
                                DeadlineDays = int (ceil (miles / slowest * f.DeadlineSlack)) + f.DeadlineExtraDays
                                Advance = f.AdvanceShare }
                  | _ -> () ]

/// 噂の伝わる日数：今いる町から各町まで、陸路と鉄道の噂の速さで一番早く届く日数（切り上げ・最低 1 日）。

let newsLag (w: World) (st: Config.State) (from: string) : Map<string, int> =
    let speed mode = float (if mode = "rail" then w.Player.News.RailMilesPerDay else w.Player.News.TrailMilesPerDay)
    let edges =
        [ for r in w.Routes do
              if st.Towns.Contains r.A && st.Towns.Contains r.B then
                  match Market.activeLeg st r with
                  | Some(mode, leg) ->
                      let t = float leg.Miles / speed mode
                      yield r.A, (r.B, t)
                      yield r.B, (r.A, t)
                  | None -> () ]
        |> List.groupBy fst
        |> List.map (fun (a, xs) -> a, List.map snd xs)
        |> Map.ofList
    let rec go (frontier: Set<float * string>) (best: Map<string, float>) =
        if frontier.IsEmpty then best
        else
            let (d, t) as top = frontier.MinimumElement
            let frontier = frontier.Remove top
            if d > best[t] then go frontier best
            else
                let frontier, best =
                    Map.tryFind t edges |> Option.defaultValue []
                    |> List.fold (fun (f: Set<float * string>, b: Map<string, float>) (nb, dt) ->
                        let nd = d + dt
                        match Map.tryFind nb b with
                        | Some od when od <= nd -> f, b
                        | _ -> f.Add(nd, nb), b.Add(nb, nd)) (frontier, best)
                go frontier best
    go (Set.singleton (0.0, from)) (Map.ofList [ from, 0.0 ])
    |> Map.map (fun _ d -> max 1 (int (ceil (d - 1e-9))))

/// 電信局のある町：太平洋電信などの局（data）と、鉄道が通った町。
let telegraphOffices (w: World) (st: Config.State) : Set<string> =
    let listed = w.Services.News.TelegraphTowns |> List.filter st.Towns.Contains
    let rail =
        if w.Services.News.RailTownsHaveTelegraph then
            [ for r in w.Routes do
                  match Market.activeLeg st r with
                  | Some("rail", _) -> yield! [ r.A; r.B ] |> List.filter st.Towns.Contains
                  | _ -> () ]
        else []
    Set.ofList (listed @ rail)

/// 編成を預けたときの1日の預け賃：放牧の餌＋飼料（その町の値段）＋1頭・1台あたりの世話賃。
/// 草の無い日には、草の無さ × liveryWinterExtra が足される（storedCostOn）。
let liveryCost (w: World) (date: DateOnly) (o: Outfit) (priceHere: string -> float) =
    let rig = Trip.inSeason w date (Rig.ofOutfit w o)
    float rig.UpkeepPerDay
    + (rig.GrainPerDay |> Map.toList |> List.sumBy (fun (g, q) -> q * priceHere g))
    + float (o.Parts |> Map.toList |> List.sumBy snd) * float w.Services.RailTravel.LiveryPerHeadPerDay

/// 預けた編成の、草が全く無い日に足される飼料の代金
let liveryWinterExtra (w: World) (o: Outfit) (priceHere: string -> float) =
    (Rig.ofOutfit w o).NoGrassPerDay |> Map.toList |> List.sumBy (fun (g, q) -> q * priceHere g)

/// 預けるときの記録（その町の値段で預け賃を決める）
let storeAt (w: World) (date: DateOnly) (town: string) (o: Outfit) (priceHere: string -> float) : Stored =
    { Town = town; CostPerDay = liveryCost w date o priceHere; WinterExtraPerDay = liveryWinterExtra w o priceHere }

/// 編成を預けて人と積荷だけ鉄道で動くときの「編成」：貨車1両まで積め、人の運賃を払い、預け賃が毎日かかる。
let railRig (w: World) (costPerDay: float) : Rig =
    let rt = w.Services.RailTravel
    { Name = "鉄道（編成は預けた）"; CapacityLb = rt.CarloadLb; MilesPerDay = 1.0<mi/day>
      UpkeepPerDay = costPerDay * 1.0<usd/day>; GrainPerDay = Map.empty; NoGrassPerDay = Map.empty; NoGrassShare = 0.0; Draft = []
      WaterLbPerDay = w.Player.WaterLbPerDay; WearCostPerMile = 0.0<usd/mi>; RailWeightLb = 0.0<lb>
      RailFarePerMile = rt.PassengerFarePerMile }

/// 草の具合（0〜1、暦で決まる）と、草が戻る（0.5 以上）までの日数
let grazingOf (w: World) (d: DateOnly) = Market.monthly w.Variation.Seasons.Travel.Grazing d
let daysUntilGrassOf (w: World) (d: DateOnly) =
    Seq.initInfinite id |> Seq.take 200 |> Seq.tryFind (fun k -> grazingOf w (d.AddDays k) >= 0.5) |> Option.defaultValue 200

/// 預けた編成のその日の預け賃
let storedCostOn (w: World) (date: DateOnly) (st: Stored) =
    st.CostPerDay + (1.0 - grazingOf w date) * st.WinterExtraPerDay

/// 今の編成（その日の季節で変えた物）
let currentRig (w: World) (date: DateOnly) (p: Player) =
    match p.Stored with
    | Some st -> railRig w (storedCostOn w date st)
    | None -> Trip.inSeason w date (Rig.ofOutfit w p.Outfit)

// ───────── お金の使い道：町の土地と軍の納入契約（data/investments.json） ─────────

/// 種と番号から決まる 0〜1 の数（乱数の代わり。同じ種なら同じ数）
let unitHash (seed: int) (a: int) (b: int) (c: int) =
    let mutable x = uint64 (uint32 seed) * 0x9E3779B97F4A7C15UL ^^^ uint64 (uint32 a) * 0xBF58476D1CE4E5B9UL
    x <- x ^^^ uint64 (uint32 b) * 0x94D049BB133111EBUL ^^^ uint64 (uint32 c) * 0xD6E8FEB86659FD93UL
    x <- (x ^^^ (x >>> 30)) * 0xBF58476D1CE4E5B9UL
    x <- (x ^^^ (x >>> 27)) * 0x94D049BB133111EBUL
    x <- x ^^^ (x >>> 31)
    float (x >>> 11) / float (1UL <<< 53)

/// 町ごとの終点の景気の強さ（種で決める）
let drawLotBoom (w: World) (seed: int) : Map<string, float> =
    let r = w.Investments.Lots.BoomRange
    w.Investments.Lots.Towns
    |> List.mapi (fun i lt -> lt.Town, r.Min + (r.Max - r.Min) * unitHash seed 101 i 0)
    |> Map.ofList

/// 鉄道の工事の野営地（線路の終点）になっている町（ahead = 0）と、次に終点になる町（ahead = 1：今の区間の先の町）
let campTowns (w: World) (c: Config) (ahead: int) : Set<string> =
    w.Chains
    |> List.choose (fun ch ->
        match ch.Rail with
        | Some _ ->
            let n = (Map.tryFind ch.Id c |> Option.defaultValue 0) + ahead
            if n < ch.Events.Length then ch.Events[n].CampTown else None
        | None -> None)
    |> Set.ofList

/// その町の区画の値段が寄っていく先（町が無ければ None）
let lotTarget (w: World) (s: State) (lt: LotTown) : float option =
    if not (s.Result.State.Towns.Contains lt.Town) then None
    else
        let boom = Map.tryFind lt.Town s.LotBoom |> Option.defaultValue 1.0
        let done' = applied w s.Config |> List.map _.Id |> Set.ofList
        let spec = w.Investments.Lots
        // 今の段階の値段。まだ起きていない段階は、史実の日付が近づくほど先回りして寄っていく（区画の値段は噂と期待で先に動いた）
        let phase =
            let reached = lt.Phases |> List.filter (fun ph -> ph.After = "" || done'.Contains ph.After)
            match List.tryLast reached with
            | None -> None
            | Some cur ->
                let eventDate id =
                    w.Chains |> List.tryPick (fun ch -> ch.Events |> List.tryFind (fun e -> e.Id = id)) |> Option.map (fun e -> DateOnly.Parse e.Date)
                let ahead = lt.Phases |> List.filter (fun ph -> ph.After <> "" && not (done'.Contains ph.After))
                let _, v =
                    ahead
                    |> List.fold (fun (prev, acc) ph ->
                        let share =
                            match eventDate ph.After with
                            | Some d ->
                                let left = float (d.DayNumber - s.Date.DayNumber)
                                spec.PhaseAnticipation * (max 0.0 (min 1.0 (1.0 - left / spec.PhaseLeadDays)))
                            | None -> 0.0
                        ph.Value, acc + (ph.Value - prev) * share) (cur.Value, cur.Value)
                Some v
        match lt.Camp, phase with
        | Some v, _ when (campTowns w s.Config 0).Contains lt.Town -> Some(v * boom)
        // 線路が近づいている町は、終点の景気を当て込んで先に上がる（当て込みは強さの倍率を知らないので 1 倍で見る）
        | Some v, Some ph ->
            let share =
                w.Investments.Lots.Anticipation
                |> List.indexed
                |> List.tryFind (fun (i, _) -> (campTowns w s.Config (i + 1)).Contains lt.Town)
                |> Option.map snd
                |> Option.defaultValue 0.0
            Some(ph + (max ph v - ph) * share)
        | _, ph -> ph

/// 区画の値段を1日進める（町ができた日は、その時の値段から始める）
let stepLots (w: World) (s: State) : Map<string, float> =
    let k = 1.0 / w.Investments.Lots.AdjustDays
    w.Investments.Lots.Towns
    |> List.choose (fun lt ->
        lotTarget w s lt
        |> Option.map (fun target ->
            match Map.tryFind lt.Town s.LotValue with
            | Some v -> lt.Town, v + (target - v) * k
            | None -> lt.Town, target))
    |> Map.ofList

/// 種を決める：出来事の時期と強さ・終点の景気・軍の入札
let withSeed (w: World) (seed: int) (s: State) : State =
    let s = { s with Shocks = drawShocks w seed; Seed = seed; LotBoom = drawLotBoom w seed; LotValue = Map.empty }
    { s with LotValue = stepLots w s }

/// 区画を売ったときの1区画の手取り
let lotSalePrice (w: World) (s: State) (town: string) =
    Map.tryFind town s.LotValue |> Option.map (fun v -> v * (1.0 - w.Investments.Lots.SellDiscount))

/// 陸路の道のり（マイル）：origin から各町まで（町ができる前の道も含む。地理の距離）
let trailMilesFrom (w: World) (origin: string) : Map<string, float> =
    let edges =
        [ for r in w.Routes do
              match r.Trail with
              | Some l ->
                  yield r.A, (r.B, float l.Miles)
                  yield r.B, (r.A, float l.Miles)
              | None -> () ]
        |> List.groupBy fst |> List.map (fun (a, xs) -> a, List.map snd xs) |> Map.ofList
    let rec go (frontier: Set<float * string>) (best: Map<string, float>) =
        if frontier.IsEmpty then best
        else
            let (d, t) as top = frontier.MinimumElement
            let frontier = frontier.Remove top
            if d > best[t] then go frontier best
            else
                let frontier, best =
                    Map.tryFind t edges |> Option.defaultValue []
                    |> List.fold (fun (f: Set<float * string>, b: Map<string, float>) (nb, dt) ->
                        let nd = d + dt
                        match Map.tryFind nb b with
                        | Some od when od <= nd -> f, b
                        | _ -> f.Add(nd, nb), b.Add(nb, nd)) (frontier, best)
                go frontier best
    go (Set.singleton (0.0, origin)) (Map.ofList [ origin, 0.0 ])

/// 軍の入札（今、結べる物）
type Letting =
    { Id: string
      Post: ArmyPost
      Good: string
      Qty: float
      Price: float
      Bond: float
      /// 入札の出た日・結べる最後の日・納める期限（ターンの番号）
      LetDay: int
      OpenUntil: int
      DueDay: int }

/// その日に結べる軍の入札。値段は入札の日の、駐屯地の町の値段（市場が無ければ本部の町の値段＋本部からの陸路の運び賃）× 倍率。
let armyLettings (w: World) (s: State) : Letting list =
    let a = w.Investments.Army
    let done' = applied w s.Config |> List.map _.Id |> Set.ofList
    let miles = trailMilesFrom w a.HqTown
    [ for i, post in List.indexed a.Posts do
          if s.Result.State.Towns.Contains post.Town && post.Requires |> List.forall done'.Contains && not post.Goods.IsEmpty then
              let offset = int (unitHash s.Seed 201 i 0 * float a.LetEveryDays)
              let k = (s.Day - offset) / a.LetEveryDays
              let letDay = k * a.LetEveryDays + offset
              let lag = s.Day - letDay
              if s.Day >= offset && lag < a.OpenDays then
                  let h j = unitHash s.Seed (300 + i) k j
                  let ag = post.Goods[min (post.Goods.Length - 1) (int (h 0 * float post.Goods.Length))]
                  let good = goodOf w ag.Good
                  // 入札の日のその町の値段（過去の在庫から）
                  let pastPrice town =
                      match cellOf s ag.Good town, List.tryItem lag s.History with
                      | Some(c, _), Some past -> Map.tryFind ag.Good past |> Option.bind (Map.tryFind town) |> Option.map (Market.priceAt c)
                      | _ -> None
                  // 駐屯地の町に市場があればその値段、無ければ本部の値段＋本部からの陸路の運び賃
                  let reference =
                      match pastPrice post.Town with
                      | Some v -> Some v
                      | None ->
                          pastPrice a.HqTown
                          |> Option.map (fun hq -> hq + float good.WeightLb / 100.0 * (Map.tryFind post.Town miles |> Option.defaultValue 0.0) / 100.0 * a.HaulPer100LbPer100Mi)
                  match reference with
                  | Some ref ->
                          let factor = a.PriceFactor.Min + (a.PriceFactor.Max - a.PriceFactor.Min) * h 1
                          let price = ref * factor
                          let qty = Math.Round(ag.Qty.Min + (ag.Qty.Max - ag.Qty.Min) * h 2)
                          let due = letDay + int (a.DeadlineDays.Min + (a.DeadlineDays.Max - a.DeadlineDays.Min) * h 3)
                          yield
                              { Id = $"{post.Town}-{k}"; Post = post; Good = ag.Good; Qty = qty; Price = price
                                Bond = qty * price * a.BondShare; LetDay = letDay; OpenUntil = letDay + a.OpenDays - 1; DueDay = due }
                  | None -> () ]

/// 期限を過ぎた軍の契約：保証金を没収する（納めた分の代金はもう受け取っている）
let expireArmy (w: World) (day: int) (p: Player) : Player * string list =
    let late, rest = p.Army |> List.partition (fun c -> day > c.DueDay)
    if late.IsEmpty then p, []
    else
        { p with Army = rest },
        [ for c in late -> $"軍の契約の期限が過ぎた：{townName w c.Town}への{(goodOf w c.Good).Name}（{fmt c.Delivered}/{fmt c.Qty} 納めた）・保証金 {money c.Bond} は没収" ]

/// 資産：所持金＋積荷を今の町で売った額（市場が無ければ基準価格）＋編成を預け先か今の町で売った額
/// ＋町の土地を売った手取り＋軍の契約の保証金（納め終えれば返る）。
let netWorth (w: World) (s: State) (p: Player) =
    let sellAt town g q =
        match cellOf s g town with
        | Some(c, st) -> Trip.sellRevenue c st q
        | None -> q * float (goodOf w g).BasePrice
    let cargo = p.Cargo |> Map.toList |> List.sumBy (fun (g, c) -> sellAt p.Town g c.Qty)
    let rigTown = match p.Stored with Some st -> st.Town | None -> p.Town
    let rig = p.Outfit.Parts |> Map.toList |> List.sumBy (fun (g, n) -> sellAt rigTown g (float n))
    let lots = p.Lots |> Map.toList |> List.sumBy (fun (t, h) -> float h.Count * (lotSalePrice w s t |> Option.defaultValue 0.0))
    let bonds = p.Army |> List.sumBy _.Bond
    p.Money + cargo + rig + lots + bonds

/// 資産で決まる引退の結末。
let endingOf (w: World) (worth: float) =
    match w.Services.Endings |> List.filter (fun e -> float e.MinWorth <= worth) with
    | [] -> w.Services.Endings.Head // 借金で終わっても一番下の結末
    | xs -> List.last xs

/// 積荷から q を降ろす（q は積んでいる量まで）。戻り値：新しい行商人、降ろした量、その分の仕入れの代金
let takeCargo (p: Player) (g: string) (q: float) : Player * float * float =
    match Map.tryFind g p.Cargo with
    | Some cg ->
        let q = min q cg.Qty
        let basis = if cg.Qty > 0.0 then cg.Cost * q / cg.Qty else 0.0
        { p with Cargo = if cg.Qty - q < 1e-9 then p.Cargo.Remove g else p.Cargo.Add(g, { Qty = cg.Qty - q; Cost = cg.Cost - basis }) }, q, basis
    | None -> p, 0.0, 0.0

/// 積荷に q（代金 v）を積む
let putCargo (p: Player) (g: string) (q: float) (v: float) : Player =
    let old = Map.tryFind g p.Cargo |> Option.defaultValue { Qty = 0.0; Cost = 0.0 }
    { p with Cargo = p.Cargo.Add(g, { Qty = old.Qty + q; Cost = old.Cost + v }) }

/// 旅の1日：積んでいる食料と飼料を食べる。足りなければ道中で買う（基準の値段 × 道中の割増し：data/player.json の roadsideMarkup）
let eatDay (w: World) (date: DateOnly) (p: Player) : Player * string list =
    let rig = currentRig w date p
    let mutable p = p
    let msgs = Collections.Generic.List<string>()
    for g, perDay in Trip.provisionsPerDay w rig do
        let p2, got, _ = takeCargo p g perDay
        p <- p2
        if perDay - got > 1e-9 then
            let v = (perDay - got) * float (goodOf w g).BasePrice * w.Player.RoadsideMarkup
            p <- { p with Money = p.Money - v }
            msgs.Add($"{(goodOf w g).Name}が足りず、道中で {fmt (perDay - got)} を買う {money v}")
    p, List.ofSeq msgs

/// 今いる町が行き先の運送の荷を届ける（期限に遅れたら、残りの報酬は出ず、前金を返し、弁償する）
let deliverHere (w: World) (day: int) (p: Player) : Player * string list =
    let here = p.Town
    let mutable p = p
    let msgs = Collections.Generic.List<string>()
    let due, rest = p.Consign |> List.partition (fun c -> c.To = here)
    for c in due do
        let name = (goodOf w c.Good).Name
        if day <= c.DueDay then
            p <- { p with Money = p.Money + c.FeeLeft; Stats = { p.Stats with ConsignDone = p.Stats.ConsignDone + 1; ConsignFees = p.Stats.ConsignFees + c.FeeLeft } }
            msgs.Add($"運送の荷を届ける：{name} {fmt c.Qty}・残りの報酬 {money c.FeeLeft}")
        else
            let penalty = c.Advance + c.Qty * float (goodOf w c.Good).BasePrice * w.Services.Freight.LatePenaltyShare
            p <- { p with Money = p.Money - penalty; Stats = { p.Stats with ConsignLate = p.Stats.ConsignLate + 1; ConsignFees = p.Stats.ConsignFees - penalty } }
            msgs.Add($"運送の荷が期限に遅れた：{name} {fmt c.Qty}・前金を返して弁償 {money penalty}")
    { p with Consign = rest }, List.ofSeq msgs

/// 期限を過ぎた運送の荷：期限の次の日に、荷主の代理人が荷を引き取る（残りの報酬は出ず、前金を返し、弁償する。荷は積荷から消える）
let expireConsign (w: World) (day: int) (p: Player) : Player * string list =
    let late, rest = p.Consign |> List.partition (fun c -> day > c.DueDay)
    if late.IsEmpty then p, []
    else
        let mutable p = { p with Consign = rest }
        let msgs =
            [ for c in late do
                  let penalty = c.Advance + c.Qty * float (goodOf w c.Good).BasePrice * w.Services.Freight.LatePenaltyShare
                  p <- { p with Money = p.Money - penalty; Stats = { p.Stats with ConsignLate = p.Stats.ConsignLate + 1; ConsignFees = p.Stats.ConsignFees - penalty } }
                  yield $"運送の期限が過ぎた：{(goodOf w c.Good).Name} {fmt c.Qty}（{townName w c.To}行き）は荷主が引き取った・前金を返して弁償 {money penalty}" ]
        p, msgs

/// lag 日前のその町の値段を、正確な値段として覚える（新聞と電信）
let learnPast (s: State) (p: Player) (town: string) (lag: int) : Player =
    match List.tryItem lag s.History with
    | Some past ->
        let mutable known = p.Known
        for KeyValue(g, towns) in past do
            match Map.tryFind town towns with
            | Some stock ->
                match Map.tryFind (town, g) known with
                | Some kk when kk.AsOf > s.Day - lag || (kk.AsOf = s.Day - lag && kk.Exact) -> ()
                | _ -> known <- Map.add (town, g) { Stock = stock; AsOf = s.Day - lag; Exact = true } known
            | None -> ()
        { p with Known = known }
    | None -> p

let private payInfo (p: Player) (v: float) =
    { p with Money = p.Money - v; Stats = { p.Stats with InfoSpent = p.Stats.InfoSpent + v } }

/// 新聞を買う（新聞のある町で）：全ての町の値段が「道のり / 報の速さ」日前の物として入る。鉄道の工事と出来事の報も載る
let buyNewspaper (w: World) (s: State) (p: Player) : Player * string =
    let news = w.Services.News
    let here = p.Town
    let mutable p = payInfo p (float news.NewspaperPrice)
    let lags = newsLag w s.Result.State here
    for KeyValue(town, lag) in lags do
        if town <> here then p <- learnPast s p town lag
    // 鉄道の工事の報：野営地の町から届くまでの日数だけ古い
    let railNews =
        [ for ch in w.Chains do
              match ch.Rail with
              | Some _ ->
                  let n = Map.tryFind ch.Id s.Config |> Option.defaultValue 0
                  if n < ch.Events.Length then
                      let lag = ch.Events[n].CampTown |> Option.bind (fun t -> Map.tryFind t lags) |> Option.defaultValue 1
                      match List.tryItem lag s.RailHistory with
                      | Some(c, built) ->
                          let m = Map.tryFind ch.Id c |> Option.defaultValue 0
                          if m < ch.Events.Length then
                              let ev = ch.Events[m]
                              let b = Map.tryFind ch.Id built |> Option.defaultValue 0.0
                              if b > 0.0 then yield $"鉄道の工事「{ev.Name}」あと {fmt (float ev.TrackMiles - b)} マイル（{lag} 日前の報）"
                      | None -> ()
              | None -> () ]
    // 出来事の報：出来事の場所（町か、道の両端）から届くまでの日数だけ遅れて載り、終わってからも同じだけ載り続ける
    let shockNews =
        [ for r in s.Shocks do
              let places =
                  if not r.Shock.Towns.IsEmpty then r.Shock.Towns
                  else w.Routes |> List.filter (fun x -> List.contains x.Id r.Shock.Routes) |> List.collect (fun x -> [ x.A; x.B ])
              let lag = places |> List.choose (fun t -> Map.tryFind t lags) |> function [] -> 7 | xs -> List.min xs
              if r.Start.AddDays lag <= s.Date && s.Date < r.End.AddDays lag then
                  yield $"「{r.Shock.Text}」（{r.Start.Year} 年 {r.Start.Month} 月から続いている）" ]
    // 済んだ出来事の報（鉄道の開通・町ができた・鉱山など）：出来事の場所から届くまでの日数だけ遅れて載り、30 日の間載る
    let doneNews =
        let placesOf (e: Event) =
            e.Effects
            |> List.collect (function
                | FoundTown t -> [ t ]
                | ScaleTarget(t, _, _) -> [ t ]
                | OpenRail r -> w.Routes |> List.filter (fun x -> x.Id = r) |> List.collect (fun x -> [ x.A; x.B ])
                | SetExternalPrice _ -> [])
            |> List.append (Option.toList e.CampTown)
        let hist = s.RailHistory
        [ for ch in w.Chains do
              for i, e in List.indexed ch.Events do
                  let lag = placesOf e |> List.choose (fun t -> Map.tryFind t lags) |> function [] -> 7 | xs -> List.min xs
                  let countAt k = hist |> List.tryItem (min k (hist.Length - 1)) |> Option.map (fun (c, _) -> Map.tryFind ch.Id c |> Option.defaultValue 0)
                  match countAt lag, countAt (lag + 30) with
                  | Some now, Some before when now > i && before <= i ->
                      let isRail = e.Effects |> List.exists (function OpenRail _ -> true | _ -> false)
                      yield $"「{ch.Name}：{e.Name}」" + (if isRail then "が開通" else "") + $"（{lag} 日前の報）"
                  | _ -> () ]
    let extra = railNews @ doneNews @ shockNews
    p, $"新聞を買う {money (float news.NewspaperPrice)}：{lags.Count - 1} 町の値段" + (if extra.IsEmpty then "" else "・" + String.concat "・" extra)

/// 電信で値段を問い合わせる（電信局のある町どうし）：相手の町の前日の値段が入る。1通ずつ代金
let askTelegraph (w: World) (s: State) (p: Player) (towns: string list) : Player * string =
    let fee = float w.Services.News.TelegraphPerTown
    let mutable p = p
    for t in towns do
        p <- payInfo p fee
        p <- learnPast s p t 1
    p, $"電信で値段を問い合わせる：" + (towns |> List.map (townName w) |> String.concat "・") + $" {money (fee * float towns.Length)}"

/// 行商人の1日。
///   旅の途中：1日進み、積んでいる食料と飼料を1日分食べる。
///   寄る所に着いた（道筋の途中）：予定どおりにこの町で売り買いして、次に寄る所へ出る。
///   道筋の終わり（または始め）：予定の売りを済ませ、編成を考え、新しい道筋を選んで、この町での売り買いをして出る。
///     道筋の見込み（1日あたり）が町で待つ1日の費用より悪ければ待つ（食料の分を残して積荷を売る）。
/// 町の在庫への売り買いは、返す在庫に書き込む。
let private actLive (w: World) (s: State) (p0: Player) : Player * Map<string, Map<string, float>> * string list =
    let actions = Collections.Generic.List<string>()
    let mutable p = p0
    let mutable stocks = s.Stocks
    let feat = s.Features
    let sCur () = { s with Stocks = stocks }
    let setStock g town v = stocks <- stocks |> Map.add g (stocks[g] |> Map.add town v)
    let weightOf g = float (goodOf w g).WeightLb
    let stats f = p <- { p with Stats = f p.Stats }
    let removeCargo g q =
        let p2, q, basis = takeCargo p g q
        p <- p2
        q, basis
    let addCargo g q v = p <- putCargo p g q v
    let eat () =
        let p2, msgs = eatDay w s.Date p
        p <- p2
        actions.AddRange msgs
    match p.Trip with
    | Some(leg, left) when left > 1 ->
        eat ()
        if p.Stored.IsSome then stats (fun st -> { st with RailOnlyDays = st.RailOnlyDays + 1 })
        p <- { p with Trip = Some(leg, left - 1) }
    | Some(leg, _) ->
        eat ()
        if p.Stored.IsSome then stats (fun st -> { st with RailOnlyDays = st.RailOnlyDays + 1 })
        p <- { p with Town = leg.To; Trip = None }
        stats (fun st -> { st with Visited = st.Visited.Add leg.To })
        actions.Add($"{townName w p.Town}に着く")
    | None -> ()
    let here = p.Town
    let rig () = currentRig w s.Date p
    let priceHere g =
        match cellOf (sCur ()) g here with
        | Some(c, st) -> Market.priceAt c st
        | None -> float (goodOf w g).BasePrice
    // 運送の荷を届ける（期限に遅れたら、残りの報酬は出ず、前金を返し、弁償する）
    if p.Trip.IsNone then
        let p2, msgs = deliverHere w s.Day p
        p <- p2
        actions.AddRange msgs
    // 寄る所 k での予定の売り
    let sellAt (pl: Route.RoutePlan) k =
        let sold = Collections.Generic.List<string>()
        let mutable revenue = 0.0
        for KeyValue((g, kk), q) in pl.Sells do
            if kk = k then
                match cellOf (sCur ()) g here with
                | Some(c, st) ->
                    let q, basis = removeCargo g q
                    if q > 1e-9 then
                        let r = Trip.sellRevenue c st q
                        setStock g here (st + q)
                        revenue <- revenue + r
                        p <- { p with Money = p.Money + r }
                        sold.Add($"{(goodOf w g).Name} {fmt q}（平均 {money (r / q)}・仕入れとの差 {money (r - basis)}）")
                | None -> ()
        if sold.Count > 0 then actions.Add("売る：" + String.concat "・" sold + $"　売上 {money revenue}")
    // 寄る所 k での予定の買い（食料を含む）と出発。k = 0 なら運送の荷も引き受ける
    let buyAndGo (pl: Route.RoutePlan) k (offers: Route.Offer list) =
        let bought = Collections.Generic.List<string>()
        let mutable spent = 0.0
        let food = Trip.provisionsPerDay w (rig ()) |> List.map fst |> Set.ofList
        for KeyValue((g, kk), q) in pl.Buys do
            if kk = k then
                let costOf q = match cellOf (sCur ()) g here with Some(c, st) -> Trip.buyCost c st q | None -> q * float (goodOf w g).BasePrice
                // 着いてみて見積もりより高ければ、見積もりの代金に収まる分だけ買う（所持金も超えない）。
                // 食料は旅に要るので、所持金の範囲で予定どおり買う
                let isFood = food.Contains g
                let est = Map.tryFind (g, k) pl.BuyEst |> Option.defaultValue infinity
                let limit = if isFood then max 0.0 p.Money else min (max 0.0 p.Money) (est * 1.05)
                let q =
                    if costOf q <= limit then q
                    else
                        let rec bisect lo hi n = if n = 0 then lo else (let m = (lo + hi) / 2.0 in if costOf m <= limit then bisect m hi (n - 1) else bisect lo m (n - 1))
                        bisect 0.0 q 40
                if q > 1e-9 then
                    let v = costOf q
                    match cellOf (sCur ()) g here with
                    | Some(_, st) -> setStock g here (st - q)
                    | None -> ()
                    spent <- spent + v
                    p <- { p with Money = p.Money - v }
                    addCargo g q v
                    if not isFood then stats (fun st -> { st with HauledLb = st.HauledLb + q * weightOf g })
                    bought.Add($"{(goodOf w g).Name} {fmt q}（平均 {money (v / q)}）")
        if bought.Count > 0 then actions.Add("買う：" + String.concat "・" bought + $"　代金 {money spent}")
        if k = 0 && not pl.Consigns.IsEmpty then
            let taken = Collections.Generic.List<string>()
            let mutable adv = 0.0
            for KeyValue(id, q) in pl.Consigns do
                match offers |> List.tryFind (fun o -> o.Id = id) with
                | Some o ->
                    let fee = q * o.FeePerUnit
                    let a = fee * o.Advance
                    adv <- adv + a
                    p <- { p with
                             Money = p.Money + a
                             Consign = p.Consign @ [ { Id = id; Good = o.Good; To = o.To; Qty = q; Lb = q * o.LbPerUnit; FeeLeft = fee - a; Advance = a; DueDay = s.Day + o.DeadlineDays } ]
                             Taken = p.Taken.Add((here, o.To, o.Good), s.Day + w.Services.Freight.OfferWindowDays) }
                    stats (fun st -> { st with HauledLb = st.HauledLb + q * o.LbPerUnit; ConsignFees = st.ConsignFees + a })
                    taken.Add($"{(goodOf w o.Good).Name} {fmt q} を{townName w o.To}へ（{o.DeadlineDays} 日以内・報酬 {money fee}）")
                | None -> ()
            if taken.Count > 0 then actions.Add("運送を引き受ける：" + String.concat "・" taken + $"　前金 {money adv}")
        let path = pl.Paths[k]
        let days = pl.LegDays[k]
        let c = Trip.costs w (rig ()) priceHere { path with Days = float days }
        let cargoLb =
            (p.Cargo |> Map.toList |> List.sumBy (fun (g, cg) -> cg.Qty * weightOf g)) + (p.Consign |> List.sumBy _.Lb)
        let freight = c.RailMiles * float w.Modes.Rail.PlayerFreightPerLbMile * cargoLb
        let next = pl.Stops[k + 1]
        let via = path.Legs |> List.map (fun l -> if l.Mode = "rail" then "鉄道" else "陸路") |> List.distinct |> String.concat "・"
        stats (fun st -> { st with Miles = st.Miles + (path.Legs |> List.sumBy _.Miles); IdleDays = 0 })
        p <- { p with Money = p.Money - (c.Fixed - c.FoodCost) - freight; Trip = Some({ From = here; To = next; Days = path.Days }, days); Route = Some(pl, k + 1) }
        actions.Add($"→ {townName w next}へ出発（{via}・{days} 日・旅費 {money (c.Fixed - c.FoodCost + freight)}）")
    // 着いてみて、予定の買いが見積もりより 1 割以上高ければ（噂が外れていたなど）、残りの道筋を捨てて選び直す
    let staleAt (pl: Route.RoutePlan) k =
        let food = Trip.provisionsPerDay w (rig ()) |> List.map fst |> Set.ofList
        pl.Buys |> Map.exists (fun (g, kk) q ->
            kk = k && not (food.Contains g)
            && (match cellOf (sCur ()) g here, Map.tryFind (g, k) pl.BuyEst with
                | Some(c, st), Some est -> Trip.buyCost c st q > est * 1.1
                | _ -> false))
    match p.Trip, p.Route with
    | Some _, _ -> ()
    | None, Some(pl, k) when k < pl.Paths.Length && not (staleAt pl k) ->
        // 道筋の途中の寄る所：予定どおり（値段は見て、知っている値段を新しくする）
        if s.Knowledge = Fog then
            let p2, heard = observe w (sCur ()) p
            p <- p2
            if not heard.IsEmpty then actions.Add("噂を聞く：" + String.concat "／" heard)
        sellAt pl k
        buyAndGo pl k []
    | None, route ->
        // 道筋の終わり：予定の売りを済ませる
        match route with
        | Some(pl, k) -> sellAt pl k
        | None -> ()
        p <- { p with Route = None }
        if s.Knowledge = Fog then
            let p2, heard = observe w (sCur ()) p
            p <- p2
            if not heard.IsEmpty then actions.Add("噂を聞く：" + String.concat "／" heard)
        // 情報を買う（霧のとき）：新聞と電信
        if s.Knowledge = Fog && feat.Info then
            let st = s.Result.State
            let news = w.Services.News
            if List.contains here news.NewspaperTowns && p.Money >= float news.NewspaperPrice then
                let p2, msg = buyNewspaper w s p
                p <- p2
                actions.Add msg
            let offices = telegraphOffices w st
            // 電信は1通 $2。所持金が薄いうちは問い合わせない（序盤の仕入れの元手を削るため）
            if offices.Contains here && p.Money >= 150.0 then
                let near = Trip.shortestPaths w st (rig ()) here
                let asked =
                    offices
                    |> Set.toList
                    |> List.filter (fun t -> t <> here && near.ContainsKey t)
                    |> List.sortBy (fun t -> near[t].Days, t)
                    |> List.truncate 6
                    |> List.filter (fun t ->
                        let ages = p.Known |> Map.toList |> List.filter (fun ((tt, _), kk) -> tt = t && kk.Exact) |> List.map (fun (_, kk) -> s.Day - kk.AsOf)
                        ages.IsEmpty || List.min ages > 10)
                    |> List.truncate 2
                if not asked.IsEmpty then
                    let p2, msg = askTelegraph w s p asked
                    p <- p2
                    actions.Add msg
        let cur = { sCur () with Player = p }
        let lookup =
            match s.Knowledge with
            | Fog -> fogLookup cur here
            | Omniscient -> planLookup cur here
        // 扱う財が1つも無い町には寄らない（通り過ぎるのはよい）
        let usable t = w.Goods |> List.exists (fun g -> g.IsCargo && (lookup g.Id t).IsSome)
        // 次に寄る町の見込み：その町で売れば一番さやの大きい財の、値段の比の伸び（1日あたり）
        let score a t (path: Trip.Path) =
            let best =
                w.Goods
                |> List.filter _.IsCargo
                |> List.choose (fun g ->
                    match lookup g.Id a, lookup g.Id t with
                    | Some(ca, sa), Some(ct, st) -> Some(Market.priceAt ct st / Market.priceAt ca sa - 1.0)
                    | _ -> None)
                |> List.fold max 0.0
            best / max 1.0 path.Days
        let aboard = p.Cargo |> Map.map (fun _ c -> c.Qty)
        let offers = if feat.Freight then offersAt w cur here else []
        // 比べる元：積んでいる物を全部ここで売った売上。道筋の得は、これより良くなる分で測る
        let baseline =
            aboard |> Map.toList |> List.sumBy (fun (g, q) -> match cellOf cur g here with Some(c, st) -> Trip.sellRevenue c st q | None -> 0.0)
        // 待つ日にも宿・食事・餌の代金がかかるので、旅はそれより損が小さければ出る価値がある
        let waitCostOf rig = townDayCost w rig priceHere
        let grazing = grazingOf w
        let daysUntilGrass = daysUntilGrassOf w
        // 冬の宿営地（ボットの操作）：草の無い時期に着く道筋は、今の所持金で冬を越す費用（草が戻るまでの待つ費用）が足りるか、
        // 着いた町で家畜を売れる（冬を越す費用に充てられる）ときだけ選ぶ（見込みの利益は噂で外れるので数えない）
        // 待つ費用は着く町の値段（知っている値段）で見る：宿と食事は町で倍ほど違う（オマハ 約 $2/日、砦や山の町 $4/日）
        let winterOk (rig: Rig) (money: float) (pl: Route.RoutePlan) =
            let arrive = s.Date.AddDays(int (ceil pl.Days))
            if grazing arrive >= 0.5 then true
            else
                let dest = List.last pl.Stops
                let priceThere g = match lookup g dest with Some(c, st) -> Market.priceAt c st | None -> float (goodOf w g).BasePrice
                money >= float (daysUntilGrass arrive) * townDayCost w (Trip.inSeason w arrive rig) priceThere
                // 編成を預けて鉄道で行くとき（家畜を連れていない）は売れる物が無いので、費用が足りるときだけ
                || (not rig.Draft.IsEmpty && rig.Draft |> List.forall (fun (id, _) -> (cellOf cur id dest).IsSome))
        // その編成と所持金での一番良い道筋と、その1日あたりの見込み。railOnly なら鉄道だけで行く（編成を預けたとき）
        let bestPlan (rig: Rig) (railOnly: bool) (money: float) =
            let waitCost = waitCostOf rig
            let memo = Collections.Generic.Dictionary<Trip.PathMode * string, Map<string, Trip.Path>>()
            let get pm t =
                match memo.TryGetValue((pm, t)) with
                | true, x -> x
                | _ ->
                    let x = Trip.shortestPathsBy pm w { travelState w cur with TrailClosed = Trip.closedOn w cur.Date rig } rig t
                    memo[(pm, t)] <- x
                    x
            // 町どうしの道は、鉄道を使う道と陸路だけの道のうち「旅費 ＋ 日数 × 待つ1日の費用」の小さい方
            // （鉄道は編成ごと貨車に載せるので、大きな編成ほど運賃が高い）
            let legValue (path: Trip.Path) =
                let c = Trip.costs w rig priceHere path
                c.Fixed - c.FoodCost + path.Days * waitCost
            let shortest t =
                if railOnly then get Trip.RailOnly t
                else
                    let a = get Trip.AnyMode t
                    let b = get Trip.TrailOnly t
                    a |> Map.map (fun dest pa ->
                        match Map.tryFind dest b with
                        | Some pb when legValue pb < legValue pa -> pb
                        | _ -> pa)
            let plans =
                if Rig.isUsable rig then
                    Route.routesBy shortest usable score here 3 2 2
                    |> List.map (fun (stops, paths) -> Route.plan w lookup money rig aboard offers stops paths)
                    |> List.filter (fun pl -> pl.Feasible && pl.Days > 0.0 && winterOk rig money pl)
                else []
            plans
            |> List.map (fun pl -> pl, (pl.Profit - baseline) / pl.Days)
            |> List.sortByDescending (fun (pl, v) -> v, pl.Stops)
            |> List.tryHead
        // 編成で行く（連れているか、ここに預けてあるとき）
        let rigHere = match p.Stored with None -> true | Some st -> st.Town = here
        let ownRig = Trip.inSeason w s.Date (Rig.ofOutfit w p.Outfit)
        let current = if rigHere then bestPlan ownRig false p.Money else None
        // 編成の買い替え：どの編成にも替えられる（小さくするのも）。今の編成との差（足りない荷馬車と家畜を買い、余る物を売る）を
        // この町の市場で清算する。替えた後の一番良い道筋の1日あたりの見込みが一番高い編成を選ぶ。
        // ただし売り買いの損（買う値と売る値の差で目減りする分）を 30 日で取り返せるときだけ替える（行き来しないため）。
        let paybackDays = 30.0
        let partsValue (parts: Map<string, int>) =
            parts |> Map.toList |> List.sumBy (fun (id, n) ->
                match cellOf (sCur ()) id here with
                | Some(c, st) -> Trip.sellRevenue c st (float n)
                | None -> 0.0)
        let dealsFor (next: Outfit) =
            let ids = Set.union (p.Outfit.Parts |> Map.keys |> Set.ofSeq) (next.Parts |> Map.keys |> Set.ofSeq)
            let deals =
                [ for id in ids do
                      let n0 = Map.tryFind id p.Outfit.Parts |> Option.defaultValue 0
                      let n1 = Map.tryFind id next.Parts |> Option.defaultValue 0
                      if n1 <> n0 then
                          let q = float (n1 - n0)
                          match cellOf (sCur ()) id here with
                          | Some(c, st) when q < 0.0 -> yield Some(id, q, -(Trip.sellRevenue c st -q), st)
                          | Some(c, st) when st - q >= c.Floor -> yield Some(id, q, Trip.buyCost c st q, st)
                          | _ -> yield None ]
            if deals |> List.forall Option.isSome then Some(deals |> List.choose id) else None
        let upgraded =
            if not rigHere then false
            else
                let vc = match current with Some(_, v) -> v | None -> 0.0
                let valueNow = partsValue p.Outfit.Parts
                let candidates =
                    [ for next in w.Player.Outfits do
                          if next.Id <> p.Outfit.Id then
                              match dealsFor next with
                              | Some deals ->
                                  let net = deals |> List.sumBy (fun (_, _, v, _) -> v)
                                  if p.Money - net >= 0.0 then
                                      // 目減り：払った正味の代金のうち、替えた後の編成の売り値に残らない分
                                      let loss = max 0.0 (net - (partsValue next.Parts - valueNow))
                                      match bestPlan (Trip.inSeason w s.Date (Rig.ofOutfit w next)) false (p.Money - net) with
                                      | Some(_, vn) when vn > vc && (vn - vc) * paybackDays > loss -> yield next, deals, net, vn
                                      | _ -> ()
                              | None -> () ]
                match candidates |> List.sortByDescending (fun (_, _, _, vn) -> vn) |> List.tryHead with
                | Some(next, deals, net, _) ->
                    for id, q, _, st in deals do
                        setStock id here (st - q)
                    let detail =
                        deals
                        |> List.map (fun (id, q, v, _) ->
                            let g = goodOf w id
                            if q > 0.0 then $"{g.Name} {int q} を買う {money v}" else $"{g.Name} {int -q} を売る {money -v}")
                        |> String.concat "・"
                    p <- { p with Money = p.Money - net; Outfit = next }
                    actions.Add($"{next.Name}に替える（{detail}・正味 {money net}）")
                    true
                | None -> false
        let withRig = if upgraded then bestPlan (Trip.inSeason w s.Date (Rig.ofOutfit w p.Outfit)) false p.Money else current
        // 編成を預けて鉄道だけで行く：預け賃は今預けている物か、ここで預けるときの値段
        let storeRec = match p.Stored with Some st -> st | None -> storeAt w s.Date here p.Outfit priceHere
        let storeCost = storedCostOn w s.Date storeRec
        let byRail = if feat.Storage then bestPlan (railRig w storeCost) true p.Money else None
        let useRail =
            match withRig, byRail with
            | Some(_, a), Some(_, b) -> b > a
            | None, Some _ -> true
            | _ -> false
        // 選んだ方に合わせて、預ける・受け取る
        if useRail && p.Stored.IsNone then
            p <- { p with Stored = Some storeRec }
            actions.Add($"{p.Outfit.Name}を{townName w here}に預ける（1日 {money storeCost}）")
        elif not useRail && rigHere && p.Stored.IsSome then
            p <- { p with Stored = None }
            actions.Add($"{p.Outfit.Name}を受け取る")
        let chosen = if useRail then byRail else withRig
        let rig = rig ()
        let waitCost = waitCostOf rig
        match chosen with
        | Some(pl, perDay) when perDay > -waitCost ->
            let ahead =
                [ for k in 1 .. pl.Paths.Length do
                      let part (m: Map<string * int, float>) verb =
                          m |> Map.toList |> List.filter (fun ((_, kk), _) -> kk = k)
                          |> List.map (fun ((g, _), q) -> $"{(goodOf w g).Name} {fmt q}")
                          |> function [] -> [] | xs -> [ String.concat "・" xs + " を" + verb ]
                      let what = part pl.Sells "売る" @ part pl.Buys "買う"
                      yield townName w pl.Stops[k] + (if what.IsEmpty then "" else "で" + String.concat "、" what) ]
                |> String.concat " → "
            let fee = if pl.ConsignFee > 0.0 then $"・運送の報酬 {money pl.ConsignFee}" else ""
            actions.Add($"道筋を決める：{ahead}（{fmt pl.Days} 日・見込みの利益 {money (pl.Profit - baseline)}{fee}・1日あたり {money perDay}）")
            sellAt pl 0
            buyAndGo pl 0 offers
        | _ ->
            // 編成を別の町に預けたまま、ここで得な旅が無ければ、鉄道で編成を取りに戻る（待ち続けない）
            let fetch =
                match p.Stored with
                | Some st when st.Town <> here ->
                    Trip.shortestPathsBy Trip.RailOnly w (travelState w cur) rig here
                    |> Map.tryFind st.Town
                    |> Option.map (fun path -> Route.plan w lookup p.Money rig aboard [] [ here; st.Town ] [ path ])
                    |> Option.filter (fun pl -> pl.Feasible)
                | _ -> None
            match fetch with
            | Some pl ->
                actions.Add($"{townName w pl.Stops[1]}に預けた{p.Outfit.Name}を取りに戻る")
                buyAndGo pl 0 []
            | None ->
                    // 待つ：食料と飼料の 30 日分を残して、積荷をここで売る
                    let keep = Trip.provisionsPerDay w rig |> List.map (fun (g, d) -> g, 30.0 * d) |> Map.ofList
                    let sellAll (keep: Map<string, float>) =
                        let sells =
                            [ for KeyValue(g, cg) in p.Cargo do
                                  let q = cg.Qty - (Map.tryFind g keep |> Option.defaultValue 0.0)
                                  if q > 1e-6 && (cellOf (sCur ()) g here).IsSome then yield (g, 0), q ]
                            |> Map.ofList
                        if not sells.IsEmpty then
                            sellAt { Stops = [ here ]; Paths = []; LegDays = []; Buys = Map.empty; Sells = sells; BuyEst = Map.empty; Days = 0.0; Fixed = 0.0
                                     Freight = 0.0; Revenue = 0.0; Cost = 0.0; Consigns = Map.empty; ConsignFee = 0.0; Profit = 0.0; Feasible = true } 0
                    sellAll keep
                    // 冬の備え（ボットの操作）：所持金が待つ費用の 14 日分を切ったら、家畜から順に編成を1つずつ売って充てる
                    // （前もって冬の全部の分を売ると、春に動けなくなる）。春に得な旅が見えれば、いつもの買い替えで買い直す
                    let needDays = float (max 30 (daysUntilGrass s.Date))
                    let bufferDays = 14.0
                    // まず、動ける一番安い編成に替えて差額を手にする（全部売ると春に買い直せず動けなくなる）
                    if p.Stored.IsNone && p.Money < bufferDays * waitCostOf (currentRig w s.Date p) then
                        let smaller =
                            [ for next in w.Player.Outfits do
                                  if next.Id <> p.Outfit.Id && Rig.isUsable (Rig.ofOutfit w next) then
                                      match dealsFor next with
                                      | Some deals ->
                                          let net = deals |> List.sumBy (fun (_, _, v, _) -> v)
                                          if net < 0.0 then yield next, deals, net
                                      | None -> () ]
                            |> List.sortBy (fun (_, _, net) -> net)
                            |> List.tryHead
                        match smaller with
                        | Some(next, deals, net) ->
                            for id, q, _, st in deals do
                                setStock id here (st - q)
                            let detail =
                                deals
                                |> List.map (fun (id, q, v, _) ->
                                    let g = goodOf w id
                                    if q > 0.0 then $"{g.Name} {int q} を買う {money v}" else $"{g.Name} {int -q} を売る {money -v}")
                                |> String.concat "・"
                            p <- { p with Money = p.Money - net; Outfit = next }
                            actions.Add($"待つ費用が足りないので、{next.Name}に替えて差額を手にする（{detail}・正味 {money net}）")
                        | None -> ()
                    if p.Stored.IsNone then
                        let order =
                            p.Outfit.Parts |> Map.toList
                            |> List.sortBy (fun (id, _) -> if (goodOf w id).Draft.IsSome then 0 else 1)
                        let sold = Collections.Generic.List<string>()
                        for id, _ in order do
                            let mutable go = true
                            while go do
                                let n = Map.tryFind id p.Outfit.Parts |> Option.defaultValue 0
                                let rigNow = Trip.inSeason w s.Date (Rig.ofOutfit w p.Outfit)
                                if n = 0 || p.Money >= bufferDays * townDayCost w rigNow priceHere then go <- false
                                else
                                    match cellOf (sCur ()) id here with
                                    | Some(c, st) ->
                                        let v = Trip.sellRevenue c st 1.0
                                        setStock id here (st + 1.0)
                                        let parts = if n = 1 then p.Outfit.Parts.Remove id else p.Outfit.Parts.Add(id, n - 1)
                                        let name = if p.Outfit.Id.EndsWith "-part" then p.Outfit.Name else p.Outfit.Name + "（一部を売った）"
                                        p <- { p with Money = p.Money + v; Outfit = { Id = (if p.Outfit.Id.EndsWith "-part" then p.Outfit.Id else p.Outfit.Id + "-part"); Name = name; Parts = parts } }
                                        sold.Add($"{(goodOf w id).Name} 1 を {money v}")
                                    | None -> go <- false
                        if sold.Count > 0 then
                            actions.Add($"待つ費用が足りないので編成を売る：" + String.concat "・" sold)
                    // それでも足りず、ここで家畜を売れなければ、家畜を売れる一番近い町へ移る（所持金が尽きて動けなくなるのを防ぐ）
                    let rigW = currentRig w s.Date p
                    let sellableAt t = rigW.Draft |> List.forall (fun (id, _) -> (cellOf (sCur ()) id t).IsSome)
                    let relocate =
                        if p.Stored.IsNone && not (sellableAt here) && p.Money < needDays * waitCostOf rigW then
                            Trip.shortestPathsBy Trip.AnyMode w { travelState w cur with TrailClosed = Trip.closedOn w cur.Date rigW } rigW here
                            |> Map.toList
                            |> List.filter (fun (t, _) -> t <> here && sellableAt t)
                            |> List.sortBy (fun (_, path) -> path.Days)
                            |> List.tryHead
                            |> Option.map (fun (t, path) -> Route.plan w lookup p.Money rigW aboard [] [ here; t ] [ path ])
                        else None
                    match relocate with
                    | Some pl ->
                        actions.Add($"冬を越す費用が足りないので、家畜を売れる{townName w pl.Stops[1]}へ移る")
                        buyAndGo pl 0 []
                    | None ->
                    // 冬に待つのは当たり前なので、引退の判断（待つ日が続いたら）には数えない
                    if grazing s.Date >= 0.5 then stats (fun st -> { st with IdleDays = st.IdleDays + 1 })
                    let waitCost = waitCostOf (currentRig w s.Date p)
                    if feat.Retire && p.Stats.IdleDays >= 60 && p.Consign.IsEmpty then
                        // 引退：積荷を全て売り、資産で結末が決まる
                        sellAll Map.empty
                        let worth = netWorth w (sCur ()) p
                        let e = endingOf w worth
                        p <- { p with Retired = Some(e, worth) }
                        actions.Add($"引退する：資産 {money worth}　結末「{e.Name}」{e.Text}")
                    else
                        // 待つ日も宿に泊まって食べ、家畜に餌をやる（預けていれば預け賃）
                        p <- { p with Money = p.Money - waitCost }
                        actions.Add($"{townName w here}で待つ（待つより得な旅が無い・宿・食事・餌 {money waitCost}）")
    p, stocks, List.ofSeq actions

/// 引退した行商人は何もしない（費用もかからない）。
let private act (w: World) (s: State) (p0: Player) =
    if p0.Retired.IsSome then p0, s.Stocks, [] else actLive w s p0

/// 行商人の1日の動かし方（ボットか、人やAIの操作）：その日の朝の状態と行商人から、新しい行商人・町の在庫・やり取りの記録を返す
type Actor = World -> State -> Player -> Player * Map<string, Map<string, float>> * string list

/// 1ターン（1日）進める。行商人は actor で動かす。
let stepWith (actor: Actor) (w: World) (cache: Collections.Generic.Dictionary<Config, Analysis.ConfigResult>) (s: State) : State * Row =
    let events = Collections.Generic.List<string>()
    let actions = Collections.Generic.List<string>()
    // 1. 史実の日付の出来事（鉄道以外）
    let mutable s = s
    for ch in w.Chains do
        if ch.Rail.IsNone then
            let mutable go = true
            while go do
                let n = Map.tryFind ch.Id s.Config |> Option.defaultValue 0
                if n < ch.Events.Length then
                    let ev = ch.Events[n]
                    let done' = applied w s.Config |> List.map _.Id |> Set.ofList
                    if parseDate ev.Date <= s.Date && ev.Requires |> List.forall done'.Contains then
                        s <- withConfig w cache (advance w ch.Id s) s
                        events.Add($"{ch.Name}：{ev.Name}")
                    else go <- false
                else go <- false
    // 2. 行商人
    let before = s.Player.Stats
    let p, stocks, acts = actor w s s.Player
    actions.AddRange acts
    // 期限を過ぎた運送の荷は、着くのを待たずにその日のうちに片づける
    let p, expired = if p.Retired.IsSome then p, [] else expireConsign w s.Day p
    actions.AddRange expired
    let p, forfeited = if p.Retired.IsSome then p, [] else expireArmy w s.Day p
    actions.AddRange forfeited
    s <- { s with Player = p; Stocks = stocks }
    // 3. 町の在庫を1日進める（流れの記録は進める前の在庫で取る）
    let flows = flowsToday w s
    let stocks =
        s.Result.Goods
        |> Map.map (fun g gr ->
            let sys = gr.System
            let arr = sys.Vars |> Array.map (fun v -> s.Stocks[g][v.Substring 2])
            let pv = paramValues w s (goodOf w g) sys
            Array.zip (sys.Vars |> Array.map (fun v -> v.Substring 2)) (Market.stepDayWith sys pv arr) |> Map.ofArray)
    s <- { s with Stocks = stocks }
    // 4. 鉄道の工事
    let railLog = Collections.Generic.List<string>()
    for ch in w.Chains do
        match ch.Rail with
        | Some rb when s.Date >= parseDate rb.StartDate ->
            let n = Map.tryFind ch.Id s.Config |> Option.defaultValue 0
            if n < ch.Events.Length then
                let ev = ch.Events[n]
                let sat =
                    match ev.CampTown with
                    | Some town ->
                        let xs =
                            [ for KeyValue(g, _) in rb.CampDemand do
                                  match cellOf s g town with
                                  | Some(c, st) -> yield Market.satisfactionAt c st
                                  | None -> yield 0.0 ]
                        if xs.IsEmpty then 1.0 else List.average xs
                    | None -> 1.0
                let v = float rb.MinMilesPerDay + float (rb.MaxMilesPerDay - rb.MinMilesPerDay) * sat
                let built = (Map.tryFind ch.Id s.Built |> Option.defaultValue 0.0) + v
                if built >= float ev.TrackMiles then
                    s <- withConfig w cache (advance w ch.Id s) { s with Built = Map.add ch.Id 0.0 s.Built }
                    events.Add($"{ch.Name}：{ev.Name}（史実 {ev.Date}）")
                    railLog.Add($"{ch.Name} {ev.Name} 完成")
                else
                    s <- { s with Built = Map.add ch.Id built s.Built }
                    let camp = ev.CampTown |> Option.map (townName w) |> Option.defaultValue "—"
                    let satText = sat.ToString("0.00", Globalization.CultureInfo.InvariantCulture)
                    railLog.Add($"{ch.Name}「{ev.Name}」{fmt built}/{fmt (float ev.TrackMiles)} マイル（{fmt v}/日・野営地 {camp} 充足 {satText}）")
        | _ -> ()
    // 町の土地の値段
    s <- { s with LotValue = stepLots w s }
    // 5. バッファロー
    let buffalo =
        w.Buffalo |> List.map (fun b -> b.Id, Buffalo.step w s.Result.State b s.Buffalo[b.Id]) |> Map.ofList
    s <- { s with Buffalo = buffalo }
    let where =
        match s.Player.Trip with
        | Some(leg, left) -> $"{townName w leg.From} → {townName w leg.To}（残り {left} 日）"
        | None -> townName w s.Player.Town
    let row =
        { Day = s.Day; Date = s.Date; Where = where; Actions = List.ofSeq actions; Events = List.ofSeq events
          Money = s.Player.Money; Cargo = cargoText w s.Player; Rail = List.ofSeq railLog
          Flows = flows |> List.sortByDescending (fun f -> f.Quantity * float (goodOf w f.Good).BasePrice)
          Prices = prices w s
          Buffalo = s.Buffalo |> Map.map (fun _ v -> v)
          Info =
            if s.Knowledge = Fog then
                let towns = s.Player.Known |> Map.toList |> List.groupBy (fun ((t, _), _) -> t)
                let ages = towns |> List.map (fun (_, xs) -> xs |> List.map (fun (_, k) -> s.Day - k.AsOf) |> List.min)
                if ages.IsEmpty then "—" else $"{towns.Length} 町・平均 {List.averageBy float ages:F0} 日前"
            else ""
          NetWorth = (match s.Player.Retired with Some(_, v) -> v | None -> netWorth w s s.Player)
          ConsignFee = s.Player.Stats.ConsignFees - before.ConsignFees
          InfoSpent = s.Player.Stats.InfoSpent - before.InfoSpent
          RigStored = s.Player.Stored.IsSome
          Stats = s.Player.Stats
          Retired = s.Player.Retired }
    { s with
        Date = s.Date.AddDays 1; Day = s.Day + 1
        History = List.truncate 90 (s.Stocks :: s.History)
        RailHistory = List.truncate 90 ((s.Config, s.Built) :: s.RailHistory) }, row

/// 1ターン（1日）進める（ボットの行商人）。
let step w cache s = stepWith act w cache s

/// seed：出来事の乱数の種（同じ種なら同じゲーム）
let run (w: World) (knowledge: Knowledge) (features: Features) (seed: int) (date: DateOnly) (town: string) (moneyAtStart: float) (days: int) : Row list =
    let cache = Collections.Generic.Dictionary<Config, Analysis.ConfigResult>(HashIdentity.Structural)
    let s0 = withSeed w seed { start w cache date town moneyAtStart with Knowledge = knowledge; Features = features }
    (s0, [ 1..days ])
    ||> List.mapFold (fun s _ -> let s', row = step w cache s in row, s')
    |> fst
