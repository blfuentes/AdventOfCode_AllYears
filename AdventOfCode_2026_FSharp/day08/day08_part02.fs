module day08_part02

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

let parseContent (lines: string array) =
    let seed = lines[0].Split(": ")[1]
    let start = int64(lines[1].Split(": ")[1])
    let length = int(lines[2].Split(": ")[1])
    (seed, start, length)

let passwordAt (seed: string, start: int64, length: int) =
    // the string grows by the triangular numbers every step
    let triangular n =
        if n % 2L = 0L then uint64 (n / 2L) * uint64 (n + 1L)
        else uint64 n * uint64 ((n + 1L) / 2L)

    let characterAt index =
        let mutable position = index
        while position >= int64 seed.Length do
            let distance = uint64 (position - int64 seed.Length)
            
            let mutable completed = int64 ((sqrt (1.0 + 8.0 * float distance) - 1.0) / 2.0)
            while triangular completed > distance do
                completed <- completed - 1L
            while triangular (completed + 1L) <= distance do
                completed <- completed + 1L

            let step = completed + 1L
            let offset = int64 (distance - triangular completed)
            position <- 2L * step - 2L - offset
        seed[int position]

    Array.init length (fun i -> characterAt (start - 1L + int64 i))
    |> System.String

let generatePassword (seed: string, start: int64, length: int) =
    passwordAt (seed, Checked.(+) start 100_000_000_000_000L, length)

let execute() =
    //let path = "day08/test_input_08.txt"
    let path = "day08/day08_input.txt"
    let (seed, start, length) = parseContent(LocalHelper.GetLinesFromFile path)
    generatePassword(seed, start, length)
