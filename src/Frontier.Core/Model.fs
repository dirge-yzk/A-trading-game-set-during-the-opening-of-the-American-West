/// データの型。コードは特定の町を知らない。町・街道・財・出来事は全て data/ の JSON から来る。
module Frontier.Core.Model

[<Measure>] type usd
[<Measure>] type mi
[<Measure>] type day
[<Measure>] type lb
/// 財の数量の単位（財ごとに「袋」「樽」「枚」などが違うので、型の上では1つにまとめる）
[<Measure>] type qty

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
      /// 在庫が目標へ戻る速さ k（1日あたり・0 < k ≤ 1）
      RecoveryPerDay: float</day>
      /// 在庫の床 = 基準在庫 × この割合（床があるので価格の傾きに上限がつく。価格の上限 = 基準価格 × (1/床の割合)^ε）
      FloorShare: float
      Note: string option }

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

type WagonTier =
    { Id: string
      Name: string
      CapacityLb: float<lb>
      /// 疲労を織り込んだ1日の行程
      MilesPerDay: float<mi / day>
      /// 家畜の餌などの1日の費用
      UpkeepPerDay: float<usd / day>
      /// 乾いた区間で家畜と人が1日に必要とする水の重さ
      WaterLbPerDay: float<lb / day>
      /// 1マイル・道の悪さ1あたりの摩耗の修理費の期待値
      WearCostPerMile: float<usd / mi>
      Price: float<usd> }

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

type Player =
    { /// 人が食べる財とその量
      FoodGood: string
      FoodPerDay: float<qty / day>
      Wagons: WagonTier list }

type World =
    { Goods: Good list
      Towns: Town list
      Externals: External list
      Routes: Route list
      Modes: Modes
      Chains: Chain list
      Buffalo: BuffaloRegion list
      Player: Player
      Contracts: Contract list }
