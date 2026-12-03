/// 平衡（定常状態）を出す。更新が縮小写像なので平衡はただ1つ。
///
/// 求め方：ニュートン法で F(S) = S を解き、うまくいかなければ反復 S ← F(S) に切り替える（反復は必ず収束する）。
/// 不感帯（輸送費）の角があるので、ニュートン法の1歩は残差 ‖F(S) − S‖ が減るまで半分にする（直線探索）。
/// それでも角で止まったら、少し反復して角から離れてから、もう一度ニュートン法をかける。
/// どちらで求めても、最後に Banach の評価で誤差の上限を出す：
///   ‖S − S*‖ ≤ ‖F(S) − S‖ / (1 − ρ)
/// これは「シミュレーションで確かめる」のではなく、不動点の計算と、その誤差の証明である。
module Frontier.Core.Solve

open Frontier.Core.Market

type Result =
    { Stocks: Map<string, float>
      Iterations: int
      /// 平衡までの誤差の上限（1-ノルム）
      ErrorBound: float
      /// 平衡で床に張り付いている町（設計の警告）
      FloorBound: string list }

let private norm1 (a: float[]) (b: float[]) =
    let mutable s = 0.0
    for i in 0 .. a.Length - 1 do
        s <- s + abs (a[i] - b[i])
    s

/// 連立一次方程式 A x = b（部分ピボット付きのガウスの消去法）。解けなければ None。
let private solveLinear (a: float[,]) (b: float[]) : float[] option =
    let n = b.Length
    let a = Array2D.copy a
    let b = Array.copy b
    let mutable ok = true
    for col in 0 .. n - 1 do
        if ok then
            let piv = seq { col .. n - 1 } |> Seq.maxBy (fun r -> abs a[r, col])
            if abs a[piv, col] < 1e-14 then ok <- false
            else
                if piv <> col then
                    for j in 0 .. n - 1 do
                        let t = a[col, j]
                        a[col, j] <- a[piv, j]
                        a[piv, j] <- t
                    let t = b[col]
                    b[col] <- b[piv]
                    b[piv] <- t
                for r in col + 1 .. n - 1 do
                    let f = a[r, col] / a[col, col]
                    if f <> 0.0 then
                        for j in col .. n - 1 do
                            a[r, j] <- a[r, j] - f * a[col, j]
                        b[r] <- b[r] - f * b[col]
    if not ok then None
    else
        let x = Array.zeroCreate n
        for i in n - 1 .. -1 .. 0 do
            let mutable s = b[i]
            for j in i + 1 .. n - 1 do
                s <- s - a[i, j] * x[j]
            x[i] <- s / a[i, i]
        Some x

/// rho は Check.check が出した縮小率。tol は基準在庫の和に対する相対誤差。
let steady (sys: System) (rho: float) (tol: float) : Result =
    if rho >= 1.0 then failwithf "財 %s は縮小写像でない（ρ=%g）ので平衡を保証できない" sys.Good.Id rho
    let n = sys.Vars.Length
    let cells = sys.Cells |> Array.ofList
    let lo = cells |> Array.map _.Floor
    let hi = cells |> Array.map _.Ceil
    let clampBox (s: float[]) = Array.init n (fun i -> min hi[i] (max lo[i] s[i]))
    let F = stepArray sys
    let scale = cells |> Array.sumBy _.Ref |> max 1.0
    let goal = tol * scale
    let bound (s: float[]) = norm1 (F s) s / (1.0 - rho)
    // ニュートン法
    let newton (s0: float[]) =
        let mutable s = s0
        let mutable iters = 0
        let mutable stop = false
        while not stop && iters < 100 do
            iters <- iters + 1
            let fs = F s
            let r0 = norm1 fs s
            if r0 / (1.0 - rho) <= goal then stop <- true
            else
                // (I − J_F) Δ = F(S) − S
                let m = Array2D.zeroCreate n n
                for j in 0 .. n - 1 do
                    let h = 1e-7 * max 1.0 (abs s[j])
                    let sp = Array.copy s
                    sp[j] <- sp[j] + h
                    let fp = F sp
                    for i in 0 .. n - 1 do
                        m[i, j] <- (if i = j then 1.0 else 0.0) - (fp[i] - fs[i]) / h
                match solveLinear m (Array.init n (fun i -> fs[i] - s[i])) with
                | Some d ->
                    let rec search t k =
                        if k = 30 then None
                        else
                            let s' = clampBox (Array.init n (fun i -> s[i] + t * d[i]))
                            if norm1 (F s') s' < (1.0 - 1e-4 * t) * r0 then Some s' else search (t / 2.0) (k + 1)
                    match search 1.0 0 with
                    | Some s' -> s <- s'
                    | None -> stop <- true
                | None -> stop <- true
        s, iters
    // 反復（縮小写像なので必ず収束する）
    let rec iterate (s: float[]) k =
        let s' = F s
        if norm1 s' s * rho / (1.0 - rho) <= goal || k >= 1_000_000 then s', k
        else iterate s' (k + 1)
    let start = cells |> Array.map _.Target |> clampBox
    let s, iters =
        if n = 0 then start, 0
        else
            // ニュートン法が角で止まったら、少し反復して角から離れ、もう一度ニュートン法をかける（最大 20 回）
            let rec rounds (s: float[]) k r =
                let s1, k1 = newton s
                if bound s1 <= goal then s1, k + k1
                elif r >= 20 then
                    let s2, k2 = iterate s1 1
                    s2, k + k1 + k2
                else
                    let mutable x = s1
                    for _ in 1 .. 200 do
                        x <- F x
                    rounds x (k + k1 + 200) (r + 1)
            rounds start 0 0
    { Stocks = Array.zip sys.Vars s |> Map.ofArray
      Iterations = iters
      ErrorBound = (if n = 0 then 0.0 else bound s)
      FloorBound =
        cells
        |> Array.mapi (fun i c -> if s[i] <= c.Floor * (1.0 + 1e-6) then Some c.Town else None)
        |> Array.choose id
        |> List.ofArray }

let price (sys: System) (r: Result) (town: string) =
    sys.Cells |> List.tryFind (fun c -> c.Town = town) |> Option.map (fun c -> priceAt c r.Stocks[c.Var])
