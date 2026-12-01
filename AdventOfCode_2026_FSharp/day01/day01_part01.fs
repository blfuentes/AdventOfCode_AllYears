module day01_part01

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

let execute() =
    let path = "day01/day01_input.txt"

    LocalHelper.GetLinesFromFile path
    |> Array.countBy id
    |> Array.sortByDescending snd
    |> Array.take 3
    |> Array.fold (fun product (value, _) -> product * int(value)) 1
    