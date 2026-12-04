/// 静的な検査：シミュレーションを回さずに、更新式の木だけから性質を出す。
///
/// 定義域 D = Π_i [床_i, 上端_i]（Market.build の補題で不変）の上で、区間の自動微分により
///   (1) 単調性：全ての偏微分 ∂S_i'/∂S_j が 0 以上（自分の在庫に対しても）
///   (2) 縮小：列和 Σ_i ∂S_i'/∂S_j ≤ ρ < 1
/// を確かめる。(1) が成り立てば行列の成分は全て非負なので、列和はそのまま 1-ノルムの作用素ノルムになる。
///
/// 列和の計算：町の間の流れは「片方から引いて片方に足す」同じ式なので、列和では打ち消し合う（保存）。
/// よって 列和_j = ∂局所_j/∂S_j + Σ(外の市場との流れの ∂/∂S_j) で、ここに区間の上端を使う。
/// 床で切る max(床, ·) は単調で、切られた行は 0 になるだけなので、(1)(2) を壊さない。
///
/// 帰結（財ごと、1-ノルム）：
///   ‖F(S) − F(T)‖ ≤ ρ‖S − T‖ … 揺れは毎日 ρ 倍以下に縮む。平衡はただ1つ（Banach）。
///   S ≤ T（成分ごと）なら F(S) ≤ F(T) … カオスも持続する振動も起きない。
module Frontier.Core.Check

open Frontier.Core.Interval
open Frontier.Core.Expr
open Frontier.Core.Market

type Report =
    { Good: string
      /// 縮小率 ρ（1 刻みあたり）
      Rho: float
      /// 1日の刻みの数
      SubSteps: int
      /// 揺れが半分になるまでの日数の上限
      HalfLifeDays: float
      Violations: string list }
    /// 1日あたりの縮小率
    member r.RhoPerDay = r.Rho ** float r.SubSteps

let domain (sys: System) : string -> I =
    let m =
        (sys.Cells |> List.map (fun c -> c.Var, make c.Floor c.Ceil))
        @ (sys.Params |> Array.toList |> List.map (fun p -> p.Var, make p.Lo p.Hi))
        |> Map.ofList
    fun v ->
        match Map.tryFind v m with
        | Some i -> i
        | None -> failwithf "定義域に無い変数 %s" v

let check (sys: System) : Report =
    let dom = domain sys
    let townOf = sys.Cells |> List.map (fun c -> c.Var, c.Town) |> Map.ofList
    let violations =
        [ for c in sys.Cells do
              if c.K <= 0.0 || c.K > 1.0 then yield $"{c.Town}：回復の速さ k={c.K:g} が (0,1] の外"
              let d = analyze dom (rawUpdate sys c)
              // 在庫に対する傾きだけを見る（季節・出来事の倍率は在庫でないので単調性の対象外）
              for KeyValue(v, di) in d.D do
                  if di.Lo < 0.0 && townOf.ContainsKey v then
                      let who = if v = c.Var then "自分の在庫" else $"{townOf[v]} の在庫"
                      yield $"{c.Town}：{who}に対する傾きの下限 {di.Lo:g} < 0（単調性が破れる）" ]
    let colBound (c: Cell) =
        let own = deriv (analyze dom c.Local) c.Var
        let outer =
            sys.Flows
            |> List.sumBy (fun f ->
                match f.A, f.B with
                | Inner a, Outer _ when a = c.Town -> (deriv (analyze dom (Neg f.Expr)) c.Var).Hi
                | Outer _, Inner b when b = c.Town -> (deriv (analyze dom f.Expr) c.Var).Hi
                | _ -> 0.0)
        own.Hi + outer
    let rho = if sys.Cells.IsEmpty then 0.0 else sys.Cells |> List.map colBound |> List.max
    let rhoViolation = if rho >= 1.0 then [ $"縮小率 ρ={rho:g} ≥ 1（揺れが収まる保証が無い）" ] else []
    { Good = sys.Good.Id
      Rho = rho
      SubSteps = sys.SubSteps
      HalfLifeDays = if rho <= 0.0 then 0.0 elif rho >= 1.0 then infinity else log 0.5 / (float sys.SubSteps * log rho)
      Violations = violations @ rhoViolation }

/// 単調性に要る刻みの数：1刻みの自分の在庫に対する傾きの下限が 0 以上になる最小の数。
/// 傾きは「1 − dt × 流出の強さ」の形なので、1日1刻みで測った流出の強さの最大を切り上げればよい。
let requiredSubSteps (sysOneStep: System) : int =
    let dom = domain sysOneStep
    let drain =
        sysOneStep.Cells
        |> List.map (fun c -> 1.0 - (deriv (analyze dom (rawUpdate sysOneStep c)) c.Var).Lo)
        |> List.fold max 0.0
    max 1 (int (ceil (drain / 0.95)))

/// 部品の性質の宣言：価格は在庫に対して単調減少でなければならない。
let priceIsDecreasing (sys: System) : string list =
    let dom = domain sys
    [ for c in sys.Cells do
          let d = deriv (analyze dom c.Price) c.Var
          if d.Hi > 0.0 then yield $"{c.Town}：価格が在庫に対して減少でない" ]
