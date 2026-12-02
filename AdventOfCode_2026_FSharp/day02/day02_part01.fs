module day02_part01

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

let execute() =
    //let path = "day02/test_input_02.txt"
    let path = "day02/day02_input.txt"
    let pattern = "roygbv"
    let instructions = LocalHelper.GetContentFromFile path

    let mutable traveling = 0
    let mutable currentIdx = 0
    for i in instructions do
        let index = pattern.IndexOf(i)
        if index > currentIdx then
            traveling <- traveling + index - currentIdx
        else
            traveling <- traveling + pattern.Length - currentIdx + index
        currentIdx <- index
    traveling