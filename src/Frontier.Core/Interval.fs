/// 区間演算。部品キットの解析（符号と感度の上限）の土台。
/// 規律：どの演算も「真の値の集合を必ず含む区間」を返す（過大評価はよいが、取りこぼしは許さない）。
module Frontier.Core.Interval

[<Struct>]
type I =
    { Lo: float
      Hi: float }
    override x.ToString() = sprintf "[%g, %g]" x.Lo x.Hi

let point v = { Lo = v; Hi = v }
let make lo hi =
    if lo > hi then invalidArg "lo" (sprintf "区間の下端 %g が上端 %g を超えている" lo hi)
    { Lo = lo; Hi = hi }
let zero = point 0.0
let one = point 1.0

let add (a: I) (b: I) = { Lo = a.Lo + b.Lo; Hi = a.Hi + b.Hi }
let neg (a: I) = { Lo = -a.Hi; Hi = -a.Lo }
let sub a b = add a (neg b)

let mul (a: I) (b: I) =
    let ps = [| a.Lo * b.Lo; a.Lo * b.Hi; a.Hi * b.Lo; a.Hi * b.Hi |]
    { Lo = Array.min ps; Hi = Array.max ps }

let scale (c: float) (a: I) = mul (point c) a

/// 2つの区間を両方含む最小の区間。
let hull (a: I) (b: I) = { Lo = min a.Lo b.Lo; Hi = max a.Hi b.Hi }

/// 正の区間の実数乗。底が正であることを要求する（部品キットは負の底を作らない）。
let powPos (a: I) (e: float) =
    if a.Lo <= 0.0 then
        invalidArg "a" (sprintf "べき乗の底は正でなければならない（区間 %O）" a)
    let x = a.Lo ** e
    let y = a.Hi ** e
    { Lo = min x y; Hi = max x y }

let contains (a: I) (v: float) =
    // 浮動小数の丸めの分だけ緩める
    let tol = 1e-9 * (1.0 + abs v)
    v >= a.Lo - tol && v <= a.Hi + tol

let isNonNeg (a: I) = a.Lo >= 0.0
let isNonPos (a: I) = a.Hi <= 0.0
let absMax (a: I) = max (abs a.Lo) (abs a.Hi)
