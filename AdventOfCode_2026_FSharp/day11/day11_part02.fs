module day11_part02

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

let findProducers (expected: int64, instructions: Instruction list) =
    let mergeIntervals intervals =
        intervals
        |> List.sortBy fst
        |> List.fold (fun merged (lo, hi) ->
            match merged with
            | (prevLo, prevHi) :: rest when lo <= prevHi + 1L ->
                (prevLo, max prevHi hi) :: rest
            | _ ->
                (lo, hi) :: merged
        ) []
        |> List.rev

    let clipToCondition condition taken (lo, hi) =
        let clipped =
            match condition with
            | None ->
                if taken then Some (lo, hi) else None
            | Some c ->
                let lower, upper =
                    match c.Comp 0L 1L, taken with
                    | true, true -> lo, min hi (c.CompValue - 1L)
                    | true, false -> max lo c.CompValue, hi
                    | false, true -> max lo (c.CompValue + 1L), hi
                    | false, false -> lo, min hi c.CompValue

                if lower <= upper then Some (lower, upper) else None

        clipped

    let predecessors (ins: Instruction) (lo, hi) =
        let inverted =
            if ins.Op 0L 1L = 1L then
                lo - ins.Value, hi - ins.Value
            elif ins.Main then
                lo + ins.Value, hi + ins.Value
            else
                ins.Value - hi, ins.Value - lo

        [ clipToCondition ins.Condition true inverted
          clipToCondition ins.Condition false (lo, hi) ]
        |> List.choose id

    let results =
        List.foldBack
            (fun ins intervals ->
                intervals
                |> List.collect (predecessors ins)
                |> mergeIntervals)
            instructions
            [expected, expected]

    results |> List.sumBy (fun (lo, hi) -> hi - lo + 1L)
    

let execute() =
    //let path = "day11/test_input_11.txt"
    let path = "day11/day11_input.txt"
    let instructions = parseContent(LocalHelper.GetLinesFromFile path)
    findProducers (2026L, instructions)
