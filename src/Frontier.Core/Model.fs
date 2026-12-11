/// データの型。コードは特定の町を知らない。町・街道・財・出来事は全て data/ の JSON から来る。
module Frontier.Core.Model

[<Measure>] type usd
[<Measure>] type mi
[<Measure>] type day
[<Measure>] type lb
/// 財の数量の単位（財ごとに「袋」「樽」「枚」などが違うので、型の上では1つにまとめる）
[<Measure>] type qty

type GrainNeed =
    { Good: string
      QtyPerDay: float<qty / day> }

type StapleSpec =
    { /// 町が一覧に挙げていないときの自給の度合い
      DefaultSupply: float }

/// 荷馬車を引く家畜としての性質（牛・ラバなど）。家畜は自分で歩くので、積荷の容量は使わない。
type DraftSpec =
    { /// 1頭で引ける総重量（荷馬車の自重 + 積荷）
      PullLb: float<lb>
      /// 疲労を織り込んだ1日の行程（荷を引いているとき）
      MilesPerDay: float<mi / day>
      /// 1日の餌代のうち、町で買わない分（放牧・干し草。草で足りる牛はほぼ 0）
      FeedPerDay: float<usd / day>
      /// 穀物が要る家畜（ラバ）が1日に食べる飼料の財と量。旅の日数分を出発地で買って積む（積荷の容量を使う）
      Grain: GrainNeed option
      /// 草が無い日（冬）に余分に要る飼料（草で生きる牛は干し草の代わりに穀物を積む）。草の具合は季節の表（data/variations.json）
      NoGrass: GrainNeed option
      /// 1日に要る水の重さ（乾いた区間ではこれを積む）
      WaterLbPerDay: float<lb / day> }

/// 荷馬車としての性質。何台でもつなげられる（先頭の荷馬車に後ろの荷馬車をつなぐ、当時のやり方）。
type VehicleSpec =
    { CapacityLb: float<lb>
      /// 自重（家畜が引く重さに入る）
      TareLb: float<lb>
      /// 1マイル・道の悪さ1あたりの摩耗の修理費の期待値（1台あたり）
      WearCostPerMile: float<usd / mi> }

type Good =
    { Id: string
      Name: string
      /// 数量の単位の呼び名（例：「100ポンド袋」）
      Unit: string
      WeightLb: float<lb / qty>
      /// 基準価格（在庫が基準在庫のときの値段。町ごとに上書きできる）
      BasePrice: float<usd / qty>
      /// 1人あたりの基準在庫（町の基準在庫 = 人口 × これ）
      StockPerCapita: float<qty>
      /// 価格の弾力性 ε：価格 = 基準価格 × (基準在庫 / 在庫)^ε
      Elasticity: float
      /// 在庫が目標へ戻る速さ k（1日あたり・0 < k ≤ 1）。目標の近く（± 幅）での速さ
      RecoveryPerDay: float</day>
      /// 回復の幅（目標に対する割合・既定 0.15）。在庫が目標から この幅より外れた分は、戻る速さが「遅い割合」まで落ちる
      /// （町が1日に余分に食べきれる量・作れる量には限りがある）。同じ町に売り続ける・買い続けると、値崩れや品薄が長く残る
      RecoveryBand: float option
      /// 幅の外での回復の速さの割合（0 < これ ≤ 1・既定 0.2）
      RecoverySlowShare: float option
      /// 在庫の床 = 基準在庫 × この割合（床があるので価格の傾きに上限がつく。価格の上限 = 基準価格 × (1/床の割合)^ε）
      FloorShare: float
      /// 日用品なら、全ての町に市場がある（一覧に無い町は既定の自給の度合い＝外から入ってくる程度で、余剰は少ない）。
      /// None の財は、一覧に挙げた町だけが扱う（挙げていない町は売りも買いもしない）
      Staple: StapleSpec option
      /// 家畜なら、その性質（このとき WeightLb は輸送費の換算の重さ＝追って歩かせる費用や家畜車の運賃に使う）
      Draft: DraftSpec option
      /// 荷馬車なら、その性質（このとき WeightLb は鉄道で運ぶときの重さ）
      Vehicle: VehicleSpec option
      Note: string option }
    /// 積荷として運ぶ財か（家畜と荷馬車は、編成の一部として売り買いする）
    member g.IsCargo = g.Draft.IsNone && g.Vehicle.IsNone

type MarketSpec =
    { Good: string
      /// 自給の度合い：目標在庫 = 基準在庫 × これ。1 より大きければ作る町（余る）、小さければ外から要る町
      Supply: float
      /// 基準価格の上書き（無ければ財の基準価格）
      LocalPrice: float<usd / qty> option }

type Town =
    { Id: string
      Name: string
      /// town / fort / trading_post / mining / rail_town
      Kind: string
      Lat: float
      Lon: float
      /// 人口（基準在庫の元。推定の根拠は Note と docs/data-sources.md）
      Population: float
      Markets: MarketSpec list
      Note: string option }

/// 地図の外の市場。値段は外から与える（シカゴ、カリフォルニアなど）。
type External =
    { Id: string
      Name: string
      Prices: Map<string, float<usd / qty>> }

type Leg =
    { Miles: float<mi>
      /// 水場の無い区間の長さ（地図に水場を表示するので、プレイヤーは事前に分かる）
      DryMiles: float<mi>
      /// 道の悪さ（1 = ふつう）。荷馬車の摩耗に効く
      Roughness: float }

type Route =
    { Id: string
      /// 端点（町または外の市場の Id）
      A: string
      B: string
      Trail: Leg option
      /// 鉄道の区間。出来事 OpenRail で開くまでは使えない
      Rail: Leg option
      Note: string option }

type ModeParams =
    { /// 見えない商人の流れが払う輸送費（重さ1ポンド・1マイルあたり）
      NpcCostPerLbMile: float<usd / (lb * mi)>
      /// 見えない商人の流れの強さ γ（1日あたり）。流量 = γ × 基準在庫 × (価格差 − 輸送費) / 基準価格
      NpcGamma: float</day>
      /// プレイヤーの速さ（陸路は荷馬車の段の速さを使うので None）
      PlayerMilesPerDay: float<mi / day> option
      /// プレイヤーが貨物を預けるときの運賃（鉄道）
      PlayerFreightPerLbMile: float<usd / (lb * mi)> }

type Modes = { Trail: ModeParams; Rail: ModeParams }

type Effect =
    | FoundTown of town: string
    | OpenRail of route: string
    | SetExternalPrice of ext: string * good: string * price: float<usd / qty>
    | ScaleTarget of town: string * good: string * factor: float

type Event =
    { Id: string
      Name: string
      /// 史実の日付（開始年をずらすとき、この日付までの出来事を済ませた形から始める）
      Date: string
      /// 前提になる出来事の Id
      Requires: string list
      Effects: Effect list
      /// 鉄道の鎖の出来事なら、この区間の線路の長さ
      TrackMiles: float<mi>
      /// この区間を工事している間、工事の野営地が置かれる町
      CampTown: string option }

type RailBuild =
    { /// 史実の着工日
      StartDate: string
      MinMilesPerDay: float<mi / day>
      MaxMilesPerDay: float<mi / day>
      /// 野営地が1日に必要とする量
      CampDemand: Map<string, float<qty / day>>
      /// 野営地が自分で持つ蓄えの日数（充足率の傾きの上限 = 1/これ）
      CampBufferDays: float<day> }

/// 一方通行の出来事の鎖。鎖の中は決まった順にしか進まない。
type Chain =
    { Id: string
      Name: string
      Events: Event list
      Rail: RailBuild option }

type BuffaloRegion =
    { Id: string
      Name: string
      /// 毛皮（ローブ）がこの地域の数に応じて出回る町
      Towns: string list
      RobeGood: string
      /// 環境の収容力（頭）
      Capacity: float
      /// 1日あたりの増殖率 r
      GrowthPerDay: float</day>
      /// 1日あたりの狩りの強さ（鉄道が無いとき）
      BaseHuntPerDay: float</day>
      /// 鉄道が地域の全ての町に届き、皮の値段が基準のときに足される狩りの強さ
      RailHuntPerDay: float</day>
      /// 皮の値段を読む外の市場
      HideMarket: string
      BaseHidePrice: float<usd / qty>
      /// 毛皮の目標在庫の下限の割合（0 にすると価格が定義できない）
      MinShare: float }

/// 編成の例（荷馬車と家畜の組）。荷馬車も家畜も財なので、値段はその町の市場で決まる。
type Outfit =
    { Id: string
      Name: string
      /// 財の Id → 台数・頭数
      Parts: Map<string, int> }

/// 編成から出した旅の性質（Rig.stats）。
type Rig =
    { Name: string
      /// 積める重さ = min(荷馬車の容量の和, 家畜の引ける総重量 − 荷馬車の自重の和)
      CapacityLb: float<lb>
      /// 一番遅い家畜の速さ
      MilesPerDay: float<mi / day>
      /// 家畜の餌代の和（町で買わない分）
      UpkeepPerDay: float<usd / day>
      /// 家畜が1日に食べる飼料（財 → 量）
      GrainPerDay: Map<string, float>
      /// 草が無い日に余分に要る飼料（財 → 量）。旅の間も町で待つ間も要る（草が雪の下）
      NoGrassPerDay: Map<string, float>
      /// 草の無さ（0〜1）。季節で変えた編成（Trip.inSeason）で決まる。旅の飼料 = GrainPerDay + これ × NoGrassPerDay
      NoGrassShare: float
      /// 家畜の種類と夏の速さ（季節で速さを変えるため）
      Draft: (string * float) list
      /// 人と家畜の水
      WaterLbPerDay: float<lb / day>
      /// 荷馬車の摩耗の和
      WearCostPerMile: float<usd / mi>
      /// 鉄道に乗せるときの編成の重さ（荷馬車と家畜）
      RailWeightLb: float<lb>
      /// 鉄道に乗るときの人の運賃（編成ごと乗るときは 0：家畜の世話をする人として乗る）
      RailFarePerMile: float<usd / mi> }

type Contract =
    { Id: string
      Name: string
      /// 依頼元の町
      Town: string
      Good: string
      Quantity: float<qty>
      PricePerUnit: float<usd / qty>
      DeadlineDays: float<day>
      /// 依頼が出る条件（出来事の Id。空なら最初から）
      Requires: string list }

/// 噂（ほかの町の値段）が伝わる速さ。隣の町の値段が「距離 / 速さ」日前のものとして届く。
type NewsSpec =
    { TrailMilesPerDay: float<mi / day>
      RailMilesPerDay: float<mi / day>
      /// 隣の町の噂が陸路を伝わる速さ（data/player.json の注）
      RumorMilesPerDay: float<mi / day>
      /// 噂に乗る財の数・乗るずれの下限・行商人の見込みのずれ
      RumorGoods: int
      RumorMinShare: float
      RumorGuessShare: float }

/// 町に泊まる日の費用：食事 = 旅の食料をその町の値段で買った額 × 倍率（下宿や食堂の手間賃）、それに宿代。
type TownStay =
    { BoardMultiplier: float
      LodgingPerDay: float<usd / day> }

type Player =
    { /// 旅の食料（財 → 1日の量）。旅の日数分を出発地の値段で買って積む
      Ration: Map<string, float<qty / day>>
      /// 町に泊まる日の費用
      TownStay: TownStay
      /// 毎日かかる身の回りの費用（服と靴の傷みなど。旅の日も町の日も）
      PersonalPerDay: float<usd / day>
      /// 人が1日に飲む水
      WaterLbPerDay: float<lb / day>
      /// 旅の途中で食料や飼料が尽きたとき、道中（駅や牧場）で買う値段の、基準の値段に対する倍率
      RoadsideMarkup: float
      /// 編成の例（小さい順。行商人の買い替えの候補）
      Outfits: Outfit list
      News: NewsSpec }

/// 運送契約（荷主から預かった荷を運ぶ。荷は町の市場に出ない）。data/services.json の注を参照。
type FreightSpec =
    { FeeShare: float
      OfferShare: float
      OfferWindowDays: int
      AdvanceShare: float
      DeadlineSlack: float
      DeadlineExtraDays: int
      LatePenaltyShare: float }

/// 買える情報：新聞（全ての町の値段を道のりの分だけ古く）と電信（電信局どうしで前日の値段）。
type NewsServices =
    { NewspaperPrice: float<usd>
      NewspaperTowns: string list
      TelegraphPerTown: float<usd>
      TelegraphTowns: string list
      RailTownsHaveTelegraph: bool }

/// 荷馬車を預けて、人と積荷だけ鉄道で動く。
type RailTravel =
    { PassengerFarePerMile: float<usd / mi>
      CarloadLb: float<lb>
      LiveryPerHeadPerDay: float<usd / day> }

type Ending =
    { MinWorth: float<usd>
      Name: string
      Text: string }

type Services =
    { Freight: FreightSpec
      News: NewsServices
      RailTravel: RailTravel
      /// 資産の少ない順
      Endings: Ending list }

/// 値の幅（乱数で引く値や、季節で動く値の下限と上限）
type Range = { Min: float; Max: float }

/// 季節ごとの財の需要・供給：目標在庫の倍率を月ごとに（1月〜12月、各月の15日の値。間は線形に補う）。
/// 倍率が 1 より小さい月は、在庫が減る＝需要が増える（燃料の冬など）。大きい月は出回る（収穫など）。
type SeasonalGood =
    { Good: string
      /// all：全ての町／producers：作る町（自給の度合い > 1）／consumers：外から要る町（自給の度合い ≤ 1）
      Where: string
      Months: float list
      Note: string option }

/// 冬に閉じる陸路（峠など）。その月は、Draft の家畜を連れた編成は通れない（空なら全ての編成）
type Closure =
    { Routes: string list
      Months: int list
      Draft: string list
      Note: string option }

/// 行商人の旅の季節（暦で決まり、乱数は無い）。月ごとの値（各月 15 日・間は線形）
type TravelSeasons =
    { /// 陸路の速さの倍率（雪・ぬかるみ）。家畜ごと（財の Id → 月ごとの値）。編成の速さは一番遅い家畜
      TrailSpeed: Map<string, float list>
      /// 草の具合（1 = 草で足りる、0 = 草が無く飼料を積む）
      Grazing: float list
      /// 乾いた区間で積む水の倍率（夏に水場が枯れる）
      DryWater: float list
      Closures: Closure list }

type Seasons =
    { /// 見えない商人の陸路の流れの倍率（月ごと。冬は平原の荷馬車が止まる）
      TrailFlow: float list
      Goods: SeasonalGood list
      Travel: TravelSeasons }

/// 史実の値段の揺れ（出来事）。始まる日・続く日数・強さは、ゲームごとに幅の中から乱数で決まる（暗記されないため）。
/// 世界の更新式は強さの幅の全体で静的に検査するので、どの強さを引いても縮小と単調性の保証は残る。
type Shock =
    { Id: string
      Name: string
      /// 史実の始まりの日
      Date: string
      /// 始まりの日のずれの幅（± 日）
      DateJitterDays: int
      DurationDays: int
      DurationJitterDays: int
      /// 目標在庫の倍率がかかる町（空なら全ての町）と財（空なら全ての積荷の財）
      Towns: string list
      Goods: string list
      TargetFactor: Range option
      /// 陸路・鉄道の流れの倍率がかかる道（街道の Id）
      Routes: string list
      TrailFactor: Range option
      /// 鉄道の流れ（見えない商人）の倍率。これがある出来事の間は、その道の鉄道に行商人も乗れない（雪の封鎖など）
      RailFactor: Range option
      /// 新聞に載る文
      Text: string
      Note: string option }

type Variation = { Seasons: Seasons; Shocks: Shock list }

/// 町の土地（区画）の値段の段階：出来事 After が済んだら、値段はこの Value へ寄っていく（After が空なら最初から）。
type LotPhase = { After: string; Value: float }

/// 区画を売り買いできる町。Camp があれば、その町が鉄道の工事の野営地（線路の終点）の間は、値段がそこへ寄る（ゲームごとの倍率を掛ける）。
type LotTown =
    { Town: string
      Phases: LotPhase list
      Camp: float option
      Note: string option }

/// 町の土地（data/investments.json の注）
type LotSpec =
    { /// 1つの町で持てる区画の数
      MaxPerTown: int
      /// 売るときの値引き（周旋屋の手数料と、急いで売る分）
      SellDiscount: float
      /// 値段が目標へ寄る速さ（日。差がこの日数で 1/e ほどに縮む）
      AdjustDays: float
      /// 終点の景気の強さのゲームごとの倍率
      BoomRange: Range
      /// 線路が近づいている町の値段は、今の段階の値段から終点の値段へ先回りする。[次の終点になる町の割合; その次の町の割合; …]
      Anticipation: float list
      /// 町が育つ（または寂れる）出来事も先回りされる：出来事の史実の日付の PhaseLeadDays 日前から、
      /// 次の段階の値段との差の PhaseAnticipation の割合まで、日数に比例して寄っていく
      PhaseLeadDays: float
      PhaseAnticipation: float
      Towns: LotTown list }

type ArmyGood = { Good: string; Qty: Range }

/// 軍の駐屯地（その町の近くの砦）。品目のどれか1つが、入札の回ごとに出る。
type ArmyPost =
    { Town: string
      Name: string
      Goods: ArmyGood list
      /// この出来事が済んでから入札が出る（空なら最初から）
      Requires: string list
      Note: string option }

/// 軍の納入契約（data/investments.json の注）
type ArmySpec =
    { /// 管区の本部（どの駐屯地の契約もここで結べる）
      HqTown: string
      /// 入札の間隔と、結べる日数
      LetEveryDays: int
      OpenDays: int
      /// 入札の日から納める期限までの日数
      DeadlineDays: Range
      /// 値段 = 入札の日のその町の市場の値段 × これ
      PriceFactor: Range
      /// 保証金 = 契約の額 × これ（全て納めたら返る。期限に遅れたら没収）
      BondShare: float
      Posts: ArmyPost list
      /// 本部から駐屯地まで陸路で運ぶ賃（100 ポンドを 100 マイル）
      HaulPer100LbPer100Mi: float }

type Investments = { Lots: LotSpec; Army: ArmySpec }

type World =
    { Goods: Good list
      Towns: Town list
      Externals: External list
      Routes: Route list
      Modes: Modes
      Chains: Chain list
      Buffalo: BuffaloRegion list
      Player: Player
      Contracts: Contract list
      Investments: Investments
      Services: Services
      Variation: Variation }
