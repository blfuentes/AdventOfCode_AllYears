module day09_part02


open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

open System.Collections.Generic


type Point = {
    Row: int
    Col: int
}

let mutable (maxRow, maxCol) = (0, 0)
let obstructions = HashSet<Point>()
let damaged = HashSet<Point>()
let known = Dictionary<Point, char>()

let microOf(c: char) =
    match c with
    | '|' -> 2L
    | '-' -> 3L
    | 'F' -> 5L
    | '7' -> 7L
    | 'L' -> 11L
    | 'J' -> 13L
    | _ -> 0

let factorOf(c: char, p: Point) =
    microOf c * (1L + int64(p.Row) + 1_000L * int64(p.Col))

let hasRight = ['-'; 'F'; 'L']
let hasLeft= ['-'; 'J'; '7']
let hasUp = ['|'; 'L'; 'J']
let hasDown= ['|'; '7'; 'F']

let rightMatchOf (c:char) =
    match hasRight |> List.contains c with
    | true -> Some hasLeft
    | false -> None

let leftMatchOf(c: char) =
    match hasLeft |> List.contains c with
    | true -> Some hasRight
    | false -> None

let upMatchOf(c: char) =
    match hasUp |> List.contains c with
    | true -> Some hasDown
    | false -> None

let downMatchOf(c: char) =
    match hasDown |> List.contains c with
    | true -> Some hasUp
    | false -> None

let hasTwoConnections(p: Point) =
    let leftPoint = { Row = p.Row; Col = p.Col - 1 }
    let rightPoint = { Row = p.Row; Col = p.Col + 1 }
    let upPoint = { Row = p.Row - 1; Col = p.Col }
    let downPoint = { Row = p.Row + 1; Col = p.Col }

    let compatible neighbor matchNeighbor candidateConnects =
        match known.TryGetValue(neighbor) with
        | true, c -> (matchNeighbor c |> Option.isSome) = candidateConnects
        | false, _ when damaged.Contains(neighbor) -> true
        | false, _ -> not candidateConnects

    let candidates =
        ['-'; '|'; 'F'; '7'; 'L'; 'J']
        |> List.filter (fun c ->
            compatible leftPoint rightMatchOf (List.contains c hasLeft)
            && compatible rightPoint leftMatchOf (List.contains c hasRight)
            && compatible upPoint downMatchOf (List.contains c hasUp)
            && compatible downPoint upMatchOf (List.contains c hasDown))

    match candidates with
    | [c] -> Some c
    | [] -> failwithf "No valid trace at row %d, column %d" p.Row p.Col
    | _ -> None

let reconstructBoard() =
    let mutable damageCount = 0
    while damageCount <> damaged.Count do
        damageCount <- damaged.Count
        for p in damaged do
            match hasTwoConnections p with
            | Some c -> 
                known.Add(p, c) |> ignore
                damaged.Remove(p) |> ignore
            | None -> ()

let printBoard(board: Dictionary<Point, char>) =
    for row in 0..maxRow do
        for col in 0..maxCol do
            let p = { Row = row; Col = col }
            if obstructions.Contains(p) then
                printf "#"
            elif board.ContainsKey(p) then
                printf "%c" board[p]
            elif damaged.Contains(p) then
                printf "."
            else
                printf " "
        printfn ""

let parseContent(lines: string array) =
    maxRow <- lines.Length - 1
    maxCol <- lines[0].Length - 1

    for row in 0..maxRow do
        for col in 0..maxCol do
            let c = lines[row][col]
            let p = { Row = row; Col = col }
            match c with
            | '#' ->
                obstructions.Add(p) |> ignore
            | '.' ->
                damaged.Add(p) |> ignore
            | _ ->
                known.Add(p, c) |> ignore

let timeToPrint(board: Dictionary<Point, char>) =
    board
    |> Seq.sumBy(fun kvp -> factorOf(kvp.Value, kvp.Key))

let execute() =
    // let path = "day09/test_input_09.txt"
    let path = "day09/day09_input.txt"
    parseContent (LocalHelper.GetLinesFromFile path)
    reconstructBoard()
    // printBoard known
    timeToPrint known
