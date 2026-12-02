module day02_part02

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

let execute() =
    //let path = "day02/test_input_02.txt"
    let path = "day02/day02_input.txt"
    let pattern = "roygbv"
    //let instructions = LocalHelper.GetContentFromFile path

    let instructions =
        LocalHelper.GetContentFromFile path
        |> Seq.sortBy (fun c -> "rvbgyo".IndexOf(c))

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

    // This is not so fast as I thought.
    // running through all chars sorted is faster than through the 6 count-groups
    //let count =
    //    instructions
    //    |> Seq.countBy id
    //    |> dict

    //let sorted =
    //    count
    //    |> Seq.sortBy(fun c -> "rvbgyo".IndexOf(c.Key))

    //let mutable traveling = 0
    //let mutable currentIdx = 0

    //for kvp in sorted do
    //    let index = pattern.IndexOf(kvp.Key)
    //    if index > currentIdx then
    //        traveling <- traveling + index - currentIdx
    //    else
    //        traveling <- traveling + pattern.Length - currentIdx + index
    //    currentIdx <- index
    //    traveling <- traveling + 6 * (kvp.Value - 1)
    //traveling      