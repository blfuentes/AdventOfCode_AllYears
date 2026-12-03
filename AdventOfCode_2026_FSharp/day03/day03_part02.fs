module day03_part02

open AdventOfCode_2026_FSharp.Modules
open System.Collections.Generic

let parseContent (lines: string array) =
    let trees = HashSet<struct (int * int)>()
    for row in 0..lines.Length-1 do
        for col in 0..lines[row].Length-1 do
            if lines[row][col] = '#' then
                trees.Add(struct (row, col)) |> ignore
    trees

let countTreeSquares (trees: HashSet<struct (int * int)>) =
    let points = trees |> Seq.sort |> Seq.toArray

    seq {
        for i in 0..points.Length-1 do
            let struct (row, col) = points[i]
            for j in i+1..points.Length-1 do
                let struct (nextRow, nextCol) = points[j]
                let dr = nextRow - row
                let dc = nextCol - col
                if dc > 0
                   && trees.Contains(struct (row + dc, col - dr))
                   && trees.Contains(struct (nextRow + dc, nextCol - dr)) then
                    yield ()
    }
    |> Seq.length

let execute() =
    //let path = "day03/test_input_03.txt"
    let path = "day03/day03_input.txt"
    LocalHelper.GetLinesFromFile path |> parseContent |> countTreeSquares
