module day01_part01

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

let parseContent (lines: string array) =
    lines |> Array.map int

let execute() =
    //let path = "day01/test_input_01.txt"
    let path = "day01/day01_input.txt"
    let ids = parseContent (LocalHelper.GetLinesFromFile path)
    ids
    |> Array.countBy id
    |> Array.sortByDescending (fun (n, times) -> times)
    |> Array.take 3
    |> Array.fold(fun product (value, _) -> product * value) 1
    