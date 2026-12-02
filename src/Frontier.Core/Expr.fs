/// 部品キット。世界の更新式はここの部品だけで組む。
///
/// 同じ式の木を2通りに読む：
///   - eval     : 点の値を出す（ゲームの実行に使う）
///   - analyze  : 定義域（変数ごとの区間）の上で「値の区間」と「各変数による偏微分の区間」を出す
/// 実行する式と解析する式が同じ物なので、「解析した物と動く物が違う」事故が起きない。
module Frontier.Core.Expr

open Frontier.Core.Interval

type Expr =
    | Const of float
    | Var of string
    | Add of Expr * Expr
    | Mul of Expr * Expr
    | Neg of Expr
    /// 正の底の実数乗（底が正でない定義域では解析が止まる）
    | Pow of Expr * float
    /// max(0, x)：輸送費を超えた価格差にだけ反応する、などの「柔らかい閾値」
    | Max0 of Expr
    | Min of Expr * Expr
    | Max of Expr * Expr
    /// 不感帯：|x| ≤ c なら 0、x > c なら x − c、x < −c なら x + c（c ≥ 0）。
    /// 「輸送費を超えた価格差の分だけ、差の向きに流れる」。向きの違う2本の max0 を足すと
    /// 解析が傾きを二重に数えるので、1つの部品にしてある。
    | DeadZone of Expr * float

// ── 組み立ての補助（演算子） ─────────────────────────────────────────────
let (+.) a b = Add(a, b)
let (-.) a b = Add(a, Neg b)
let ( *. ) a b = Mul(a, b)
let k (c: float) = Const c
let clamp lo hi x = Min(Max(x, k lo), k hi)

// ── 点の値 ──────────────────────────────────────────────────────────────
let rec eval (env: string -> float) (e: Expr) : float =
    match e with
    | Const c -> c
    | Var v -> env v
    | Add(a, b) -> eval env a + eval env b
    | Mul(a, b) -> eval env a * eval env b
    | Neg a -> -(eval env a)
    | Pow(a, p) ->
        let x = eval env a
        if x <= 0.0 then failwithf "べき乗の底が正でない（%g）" x
        x ** p
    | Max0 a -> max 0.0 (eval env a)
    | Min(a, b) -> min (eval env a) (eval env b)
    | Max(a, b) -> max (eval env a) (eval env b)
    | DeadZone(a, c) ->
        let x = eval env a
        if x > c then x - c elif x < -c then x + c else 0.0

let rec vars (e: Expr) : Set<string> =
    match e with
    | Const _ -> Set.empty
    | Var v -> Set.singleton v
    | Add(a, b) | Mul(a, b) | Min(a, b) | Max(a, b) -> Set.union (vars a) (vars b)
    | Neg a | Pow(a, _) | Max0 a | DeadZone(a, _) -> vars a

// ── 区間の自動微分 ──────────────────────────────────────────────────────
/// 値の区間と、変数ごとの偏微分の区間（載っていない変数の偏微分は 0）。
/// 微分できない点（max の折れ目）では一般化微分（両側の傾きを含む区間）を返す。
type Dual = { V: I; D: Map<string, I> }

let private dget (m: Map<string, I>) v = Map.tryFind v m |> Option.defaultValue zero

let private dmap f (m: Map<string, I>) = m |> Map.map (fun _ d -> f d)

let private dmerge f (a: Map<string, I>) (b: Map<string, I>) =
    let keys = Set.union (a |> Map.keys |> Set.ofSeq) (b |> Map.keys |> Set.ofSeq)
    keys |> Seq.map (fun v -> v, f (dget a v) (dget b v)) |> Map.ofSeq

let rec analyze (dom: string -> I) (e: Expr) : Dual =
    match e with
    | Const c -> { V = point c; D = Map.empty }
    | Var v -> { V = dom v; D = Map.ofList [ v, one ] }
    | Add(a, b) ->
        let x = analyze dom a
        let y = analyze dom b
        { V = add x.V y.V; D = dmerge add x.D y.D }
    | Neg a ->
        let x = analyze dom a
        { V = neg x.V; D = dmap neg x.D }
    | Mul(a, b) ->
        let x = analyze dom a
        let y = analyze dom b
        { V = mul x.V y.V
          D = dmerge (fun dx dy -> add (mul dx y.V) (mul x.V dy)) x.D y.D }
    | Pow(a, p) ->
        let x = analyze dom a
        let coef = scale p (powPos x.V (p - 1.0))
        { V = powPos x.V p; D = dmap (mul coef) x.D }
    | Max0 a ->
        let x = analyze dom a
        if x.V.Lo >= 0.0 then x
        elif x.V.Hi <= 0.0 then { V = zero; D = Map.empty }
        else { V = make 0.0 x.V.Hi; D = dmap (hull zero) x.D }
    | Min(a, b) ->
        let x = analyze dom a
        let y = analyze dom b
        if x.V.Hi <= y.V.Lo then x
        elif y.V.Hi <= x.V.Lo then y
        else { V = make (min x.V.Lo y.V.Lo) (min x.V.Hi y.V.Hi); D = dmerge hull x.D y.D }
    | Max(a, b) ->
        let x = analyze dom a
        let y = analyze dom b
        if x.V.Lo >= y.V.Hi then x
        elif y.V.Lo >= x.V.Hi then y
        else { V = make (max x.V.Lo y.V.Lo) (max x.V.Hi y.V.Hi); D = dmerge hull x.D y.D }
    | DeadZone(a, c) ->
        if c < 0.0 then invalidArg "c" "不感帯の幅は 0 以上"
        let x = analyze dom a
        let f v = if v > c then v - c elif v < -c then v + c else 0.0
        let v = make (f x.V.Lo) (f x.V.Hi) // f は単調増加
        if x.V.Lo > c || x.V.Hi < -c then { V = v; D = x.D } // 傾き 1 の側だけ
        elif x.V.Lo >= -c && x.V.Hi <= c then { V = zero; D = Map.empty } // 帯の中だけ
        else { V = v; D = dmap (hull zero) x.D } // 帯の端をまたぐ：傾きは 0 か 1

let deriv (d: Dual) v = dget d.D v

// ── 速い評価（平衡の計算用） ────────────────────────────────────────────
/// 式の木を一度だけ関数に変換する。変数は配列の添字で読む。eval と同じ値を返す（試験で確かめる）。
let compile (index: string -> int) (e: Expr) : float[] -> float =
    let rec go e : float[] -> float =
        match e with
        | Const c -> fun _ -> c
        | Var v ->
            let i = index v
            fun x -> x[i]
        | Add(a, b) ->
            let fa, fb = go a, go b
            fun x -> fa x + fb x
        | Mul(Const c, b) ->
            let fb = go b
            fun x -> c * fb x
        | Mul(a, b) ->
            let fa, fb = go a, go b
            fun x -> fa x * fb x
        | Neg a ->
            let fa = go a
            fun x -> -(fa x)
        | Pow(a, p) ->
            let fa = go a
            fun x ->
                let v = fa x
                if v <= 0.0 then failwithf "べき乗の底が正でない（%g）" v
                v ** p
        | Max0 a ->
            let fa = go a
            fun x -> max 0.0 (fa x)
        | Min(a, b) ->
            let fa, fb = go a, go b
            fun x -> min (fa x) (fb x)
        | Max(a, b) ->
            let fa, fb = go a, go b
            fun x -> max (fa x) (fb x)
        | DeadZone(a, c) ->
            let fa = go a
            fun x ->
                let v = fa x
                if v > c then v - c elif v < -c then v + c else 0.0
    go e
