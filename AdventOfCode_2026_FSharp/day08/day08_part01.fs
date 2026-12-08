module day08_part01

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

let parseContent (lines: string array) =
    let seed = lines[0].Split(": ")[1]
    let start = int(lines[1].Split(": ")[1])
    let length = int(lines[2].Split(": ")[1])
    (seed, start, length)

let generatePassword (seed:string, start, length) =
    let generatedSoFar = ResizeArray<char>()
    seed.ToCharArray() |> Seq.iter generatedSoFar.Add
    let mutable n = 1
    while generatedSoFar.Count < start + length do
        let start = n - 1
        let last = n - 2 + n
        for i = last downto start do
            generatedSoFar.Add(generatedSoFar[i])
        n <- n + 1
    let selected = generatedSoFar |> Seq.skip(start-1) |> Seq.take(length) |> Array.ofSeq
    System.String selected
    

        

let execute() =
    //let path = "day08/test_input_08.txt"
    let path = "day08/day08_input.txt"
    let (seed, start, length) = parseContent(LocalHelper.GetLinesFromFile path)
    generatePassword(seed, start, length)