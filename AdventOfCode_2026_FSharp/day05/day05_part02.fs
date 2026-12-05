module day05_part02

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp
open System.Text.RegularExpressions

open System.Collections.Generic

type Button =
    | A of v: char
    | MulA of v: char
    | DivA of v: char
    | RAB of x:char * y:char
    | Oct
    | Bksp

let parseContent(input: string) =
    Regex.Matches(input, @"(?<=\[).+?(?=\])")
    |> Seq.map(fun m ->
        match m.Value with
        | v when v.StartsWith('*') ->
            Button.MulA(v[1])
        | v when v.StartsWith('/') ->
            Button.DivA(v[1])
        | v when v.Contains("->") ->
            let parts = v.Split("->")
            Button.RAB(v[0], v[v.Length - 1])
        | "oct" -> Button.Oct
        | "bksp" -> Button.Bksp
        | v -> Button.A(v[0])
        | _ -> failwith "invalid button"
    )

let stringOfChars chars =
    chars |> List.toArray |> System.String

let valueOf c =
    int c - int '0'

let toOctal (n: int) =
    System.Convert.ToString(n, 8)

let maxValue = 9999

let replaceDigit (v: int) (y: int) (n: int) =
    if n = 0 then (if v = 0 then y else 0)
    else
        let rec go n mult acc =
            if n = 0 then acc
            else
                let d = n % 10
                go (n / 10) (mult * 10) (acc + (if d = v then y else d) * mult)
        go n 1 0

let toOctalValue (n: int) =
    let rec go n mult acc =
        if n = 0 then acc else go (n / 8) (mult * 10) (acc + (n % 8) * mult)
    go n 1 0

let push (button: Button) (n: int) =
    match button with
    | A v -> n * 10 + valueOf v
    | MulA v -> n * valueOf v
    | DivA v -> n / valueOf v
    | RAB (v, y) -> replaceDigit (valueOf v) (valueOf y) n
    | Oct -> toOctalValue n
    | Bksp -> n / 10

let sumCombinations (buttons: Button seq) =
    let buttons = Seq.toArray buttons
    let reached = HashSet<int>([0])
    let queue = Queue<int>([0])
    while queue.Count > 0 do
        let n = queue.Dequeue()
        for b in buttons do
            let next = push b n
            if next <= maxValue && reached.Add next then
                queue.Enqueue next
    reached |> Seq.sum

let execute() =
    //let path = "day05/test_input_05.txt"
    let path = "day05/day05_input.txt"
    let buttons = parseContent (LocalHelper.GetContentFromFile path)
    sumCombinations buttons