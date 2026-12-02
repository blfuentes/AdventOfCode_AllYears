module day02_part01

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

let execute() =
    //let path = "day02/test_input_02.txt"
    let path = "day02/day02_input.txt"
    let pattern = "roygbv"
    let instructions = LocalHelper.GetContentFromFile path

    Seq.fold(fun (traveling, index) (i:char) ->
        let cIdx = pattern.IndexOf(i)
        let t = traveling + cIdx - index + (if index >= cIdx then pattern.Length else 0)
        (t, cIdx)
    ) (0, 0) instructions
    |> fst