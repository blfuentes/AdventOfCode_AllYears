module day02_part02

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

let execute() =
    //let path = "day02/test_input_02.txt"
    let path = "day02/day02_input.txt"
    let pattern = "roygbv"
    let instructions = LocalHelper.GetContentFromFile path

    let count =
        instructions
        |> Seq.countBy id
        |> dict

    let startChar =
        count
        |> Seq.minBy(fun c -> pattern.IndexOf(c.Key))

    let rest =
        count
        |> Seq.except([startChar])
        |> Seq.sortByDescending(fun c -> pattern.IndexOf(c.Key))

    let restStr =
        rest
        |> Seq.map(fun c ->
            String.replicate (c.Value) (string(c.Key))
        )
        |> String.concat ""

    let bestOne =
        String.replicate startChar.Value (string(startChar.Key)) + restStr

    //printfn "Best one %s" bestOne
    let mutable traveling = 0
    let mutable currentIdx = 0
    for i in bestOne do
        let index = pattern.IndexOf(i)
        if index > currentIdx then
            traveling <- traveling + index - currentIdx
        else
            traveling <- traveling + pattern.Length - currentIdx + index
        currentIdx <- index
    traveling
