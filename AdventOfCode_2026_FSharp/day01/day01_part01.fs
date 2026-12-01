module day01_part01

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

let parseContent (lines: string array) =
    lines |> Array.map int

let execute() =
    //let path = "day01/test_input_01.txt"
    let path = "day01/day01_input.txt"

    parseContent (LocalHelper.GetLinesFromFile path)
    |> Array.countBy id
    |> Array.sortByDescending snd
    |> Array.take 3
    |> Array.fold(fun product (value, _) -> product * value) 1
    