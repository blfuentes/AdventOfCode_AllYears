module day11_part01

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

type Cond = {
    Comp: int64 -> int64 -> bool
    CompValue : int64
}

type Instruction = {
    Value: int64
    Op: int64 -> int64 -> int64
    Main: bool
    Condition: Cond Option
}

let parseContent (lines: string array) =
    let parseLine (line: string) =
        let parts = line.Split(" ")
        let op = if parts[3] = "+" then (+) else (-)
        let value = if parts[2] = "acc" then int64(parts[4]) else int64(parts[2])
        let Conditional =
            match parts.Length with
                | 9 -> // has condition
                    let cvalue = int64(parts[8])
                    let c = if parts[7] = "<" then (<) else (>)
                    Some { Comp = c; CompValue = cvalue }
                | _ -> None
        
        { Value = value; Op = op; Main = parts[2] = "acc"; Condition = Conditional }

    lines |> Seq.map parseLine |> List.ofSeq

let runProgram(seed: int64, instructions: Instruction list) =
    let mutable acc = seed
    let apply (ins: Instruction) =
        if ins.Main then
            ins.Op acc ins.Value
        else
            ins.Op ins.Value acc

    for ins in instructions do
        match ins.Condition with
        | Some c ->
            if c.Comp acc c.CompValue then
                acc <- apply ins
        | None ->
            acc <- apply ins
    acc

let execute() =
    //let path = "day11/test_input_11.txt"
    let path = "day11/day11_input.txt"
    let instructions = parseContent(LocalHelper.GetLinesFromFile path)
    runProgram (2026L, instructions)