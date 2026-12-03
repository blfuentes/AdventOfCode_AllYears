module day03_part02

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp
open System.Collections.Generic

let trees = HashSet<(int*int)>()

let mutable (maxRow, maxCol) = (0, 0)

let parseContent (lines: string array) =
    for row in 0..lines.Length-1 do
        for col in 0..lines.Length-1 do
            if lines[row][col] = '#' then
                if row > maxRow then
                    maxRow <- row
                if col > maxCol then
                    maxCol <- col
                trees.Add(row, col) |> ignore

let squareMatches(tree:int*int) (d: int) =
    let (row, col) = tree
    [
        (row, col + d);
        (row + d, col);
        (row + d, col + d)
    ]

let countTreeSquares() =
    let mutable numOfSquares = 0
    for tree in trees do
        let (row, col) = tree
        // perfect square
        for d in 1..(maxRow-row) do
            let toMatch = squareMatches tree d
            if toMatch |> Seq.forall(fun t -> trees.Contains t) then
                numOfSquares <- numOfSquares + 1

        // rotations
        for dc in 1..(maxCol-col) do
            for dr in 1..(maxRow-row) do
                // up-right
                let rightUp = (row + dr, col + dc)
                let (rur, ruc) = rightUp
                // down-right
                let rightdown = (rur + dc, ruc - dr)
                let (rdr, rdc) = rightdown
                // down-left
                let leftdown = (row + dc, col - dr)
                let rotated = [rightUp; rightdown; leftdown]
                if rotated |> Seq.forall(fun t -> trees.Contains t) then
                    numOfSquares <- numOfSquares + 1
    numOfSquares

let execute() =
    //let path = "day03/test_input_03.txt"
    let path = "day03/day03_input.txt"
    parseContent (LocalHelper.GetLinesFromFile path)
    countTreeSquares()