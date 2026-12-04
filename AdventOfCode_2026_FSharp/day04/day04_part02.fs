module day04_part02

open AdventOfCode_2026_FSharp.Modules

let minRequired (pattern: string) =
    let canRepeatWith instructionCount =
        let instructions = Array.create instructionCount None

        pattern
        |> Seq.mapi (fun index color -> index % instructionCount, color)
        |> Seq.forall (fun (instructionIndex, color) ->
            if color = '?' then
                true
            else
                match instructions[instructionIndex] with
                | None ->
                    instructions[instructionIndex] <- Some color
                    true
                | Some knownColor -> knownColor = color)

    [ 1 .. pattern.Length ]
    |> List.find canRepeatWith


let execute() =
    //let path = "day04/test_input_04.txt"
    let path = "day04/day04_input.txt"
    minRequired (String.concat "" (LocalHelper.GetLinesFromFile path))
