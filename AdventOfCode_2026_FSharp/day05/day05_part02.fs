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

let push (button: Button) (state: char list) =
    match button with
    | A v ->
        if state = ['0'] then
            [v]
        else
            state @ [v]
    | MulA v ->
        let stateValue = int(stringOfChars state)
        (stateValue * (valueOf v)).ToString() |> List.ofSeq
    | DivA v ->
        let stateValue = int(stringOfChars state)
        (stateValue / (valueOf v)).ToString() |> List.ofSeq
    | RAB (v, y) ->
        state |> List.map(fun a -> if a = v then y else a)
    | Oct ->
        let stateValue = int(stringOfChars state)
        (toOctal stateValue) |> List.ofSeq
    | Bksp ->
        match state with
        | [] -> state
        | x when x.Length = 1 -> ['0']
        | x -> x |> List.take(List.length x - 1)

let sumCombinations (buttons: Button seq) =
    let rec pushButtons (pbuttons: Button list) (state: char list) =
        match pbuttons with
        | [] -> state
        | b :: rest ->
            let newState = push b state
            pushButtons rest newState

    let outputs = HashSet<string>()
    let rec buildOutputs (start: Button list list) (current: HashSet<string>) =
        let newStart =
            [for button in buttons do
                if start.IsEmpty then
                    let newComb = [button]
                    let output = stringOfChars(pushButtons newComb ['0'])
                    yield (newComb, output)
                else
                    for buildfrom in start do
                        let newComb = buildfrom @ [button]
                        let output = stringOfChars(pushButtons newComb ['0'])
                        if (output.Length <= 4) then
                            yield (newComb, output)
            ]

        let combsWithNewOutput =
            newStart
            |> List.filter(fun (bl, o) ->
                not (current.Contains o)
            )
        if combsWithNewOutput.IsEmpty then
            current
        else
            let combs = combsWithNewOutput |> List.map fst
            let o' = combsWithNewOutput |> List.map snd
            current.UnionWith(o')
            buildOutputs combs (current)

    let values = buildOutputs [] (HashSet<string>())

    values |> Seq.sumBy int

let execute() =
    //let path = "day05/test_input_05.txt"
    let path = "day05/day05_input.txt"
    let buttons = parseContent (LocalHelper.GetContentFromFile path)
    sumCombinations buttons