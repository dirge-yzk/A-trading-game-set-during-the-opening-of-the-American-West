/// 部品キットの解析が正しいこと（区間が真の値と傾きを必ず含むこと）を、乱数の式と乱数の点で確かめる。
module Frontier.Tests.KitTests

open System
open Xunit
open Frontier.Core.Interval
open Frontier.Core.Expr

let private vars = [| "x"; "y"; "z" |]
let private dom = Map.ofList [ "x", make 0.5 3.0; "y", make 1.0 2.0; "z", make 0.2 5.0 ]

/// 定義域の上で必ず定義できる（べき乗の底が正の）乱数の式。
let rec private genPositive (rnd: Random) depth : Expr =
    // 正の値をとる式
    match if depth = 0 then 0 else rnd.Next 4 with
    | 0 -> Var vars[rnd.Next vars.Length]
    | 1 -> Add(genPositive rnd (depth - 1), Const(rnd.NextDouble() + 0.1))
    | 2 -> Mul(genPositive rnd (depth - 1), genPositive rnd (depth - 1))
    | _ -> Pow(genPositive rnd (depth - 1), rnd.NextDouble() * 4.0 - 2.0)

let rec private gen (rnd: Random) depth : Expr =
    match if depth = 0 then rnd.Next 2 else rnd.Next 9 with
    | 0 -> Var vars[rnd.Next vars.Length]
    | 1 -> Const(rnd.NextDouble() * 4.0 - 2.0)
    | 2 -> Add(gen rnd (depth - 1), gen rnd (depth - 1))
    | 3 -> Mul(gen rnd (depth - 1), gen rnd (depth - 1))
    | 4 -> Neg(gen rnd (depth - 1))
    | 5 -> Pow(genPositive rnd (depth - 1), rnd.NextDouble() * 4.0 - 2.0)
    | 6 -> Max0(gen rnd (depth - 1))
    | 7 -> (if rnd.Next 2 = 0 then Min(gen rnd (depth - 1), gen rnd (depth - 1)) else Max(gen rnd (depth - 1), gen rnd (depth - 1)))
    | _ -> DeadZone(gen rnd (depth - 1), rnd.NextDouble())

let private randomPoint (rnd: Random) =
    vars |> Array.map (fun v -> let i = dom[v] in v, i.Lo + rnd.NextDouble() * (i.Hi - i.Lo)) |> Map.ofArray

[<Fact>]
let ``区間は点の値を必ず含む`` () =
    let rnd = Random 1
    for _ in 1 .. 500 do
        let e = gen rnd 4
        let d = analyze (fun v -> dom[v]) e
        for _ in 1 .. 20 do
            let p = randomPoint rnd
            let v = eval (fun x -> p[x]) e
            Assert.True(contains d.V v, $"式 {e} の値 {v} が区間 {d.V} の外")

[<Fact>]
let ``傾きの区間は差分の傾きを必ず含む`` () =
    // 折れ目をまたぐ差分は両側の傾きの平均になり、区間（両側の傾きを含む）に入る
    let rnd = Random 2
    for _ in 1 .. 500 do
        let e = gen rnd 3
        let d = analyze (fun v -> dom[v]) e
        for _ in 1 .. 10 do
            let p = randomPoint rnd
            for v in vars do
                let i = dom[v]
                let h = 1e-6
                if p[v] - h > i.Lo && p[v] + h < i.Hi then
                    let f (x: float) = eval (fun y -> if y = v then x else p[y]) e
                    let slope = (f (p[v] + h) - f (p[v] - h)) / (2.0 * h)
                    let di = deriv d v
                    let tol = 1e-4 * (1.0 + abs slope)
                    Assert.True(slope >= di.Lo - tol && slope <= di.Hi + tol, $"式 {e} の {v} による傾き {slope} が区間 {di} の外")

[<Fact>]
let ``関数に変換した式は木を読むのと同じ値を返す`` () =
    let rnd = Random 3
    let index v = Array.IndexOf(vars, v)
    for _ in 1 .. 2000 do
        let e = gen rnd 4
        let f = compile index e
        let p = randomPoint rnd
        let a = eval (fun x -> p[x]) e
        let b = f (vars |> Array.map (fun v -> p[v]))
        Assert.Equal(a, b)

[<Fact>]
let ``不感帯の傾きは 0 か 1 で、二重に数えない`` () =
    let e = DeadZone(Var "x" -. Var "y", 0.3)
    let d = analyze (fun v -> dom[v]) e
    Assert.Equal(make 0.0 1.0, deriv d "x")
    Assert.Equal(make -1.0 0.0, deriv d "y")
