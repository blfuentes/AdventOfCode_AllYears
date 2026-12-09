module day09_part02


open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

open System.Collections.Generic


type Point = {
    Row: int
    Col: int
}

type RepairError =
    | NoValidShape of Point
    | PrematureLoop of Point

let mutable (maxRow, maxCol) = (0, 0)
let obstructions = HashSet<Point>()
let damaged = HashSet<Point>()
let known = Dictionary<Point, char>()

let hasRight = ['-'; 'F'; 'L']
let hasLeft= ['-'; 'J'; '7']
let hasUp = ['|'; 'L'; 'J']
let hasDown= ['|'; '7'; 'F']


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

let possibleShapes(p: Point) =
    let leftPoint = { Row = p.Row; Col = p.Col - 1 }
    let rightPoint = { Row = p.Row; Col = p.Col + 1 }
    let upPoint = { Row = p.Row - 1; Col = p.Col }
    let downPoint = { Row = p.Row + 1; Col = p.Col }

    let compatible neighbor matchNeighbor candidateConnects =
        match known.TryGetValue(neighbor) with
        | true, c -> (matchNeighbor c |> Option.isSome) = candidateConnects
        | false, _ when damaged.Contains(neighbor) -> true
        | false, _ -> not candidateConnects

    ['-'; '|'; 'F'; '7'; 'L'; 'J']
    |> List.filter (fun c ->
        compatible leftPoint rightMatchOf (List.contains c hasLeft)
        && compatible rightPoint leftMatchOf (List.contains c hasRight)
        && compatible upPoint downMatchOf (List.contains c hasUp)
        && compatible downPoint upMatchOf (List.contains c hasDown))

let hasTwoConnections(p: Point) =
    match possibleShapes p with
    | [c] -> Ok (Some c)
    | [] -> Error p
    | _ -> Ok None

let bestTileToTry() =
    damaged
    |> Seq.map (fun p -> p, possibleShapes p)
    |> Seq.sortBy (fun (_, shapes) -> List.length shapes)
    |> Seq.tryHead

let tryReconstructBoard() =
    let mutable damageCount = 0
    let mutable contradiction = None
    while damageCount <> damaged.Count && Option.isNone contradiction do
        damageCount <- damaged.Count
        for p in damaged |> Seq.toArray do
            if Option.isNone contradiction then
                match hasTwoConnections p with
                | Ok (Some c) ->
                    known.Add(p, c)
                    damaged.Remove(p) |> ignore
                | Ok None -> ()
                | Error point -> contradiction <- Some point
    match contradiction with
    | Some point -> Error point
    | None -> Ok ()

let reconstructBoard() =
    match tryReconstructBoard() with
    | Ok () -> ()
    | Error p -> failwithf "No valid trace at row %d, column %d" p.Row p.Col

let knownConnections (p: Point) =
    let shape = known[p]
    [ { Row = p.Row; Col = p.Col - 1 }, hasLeft, hasRight
      { Row = p.Row; Col = p.Col + 1 }, hasRight, hasLeft
      { Row = p.Row - 1; Col = p.Col }, hasUp, hasDown
      { Row = p.Row + 1; Col = p.Col }, hasDown, hasUp ]
    |> List.choose (fun (neighbor, outgoing, incoming) ->
        match known.TryGetValue(neighbor) with
        | true, neighborShape when List.contains shape outgoing && List.contains neighborShape incoming ->
            Some neighbor
        | _ -> None)

let findUnfinishedLoop() =
    let visited = HashSet<Point>()
    let totalTraces = known.Count + damaged.Count

    known.Keys
    |> Seq.tryPick (fun start ->
        if visited.Contains(start) then
            None
        else
            let pending = Queue<Point>()
            let mutable componentSize = 0
            let mutable closed = true
            visited.Add(start) |> ignore
            pending.Enqueue(start)

            while pending.Count > 0 do
                let point = pending.Dequeue()
                let neighbors = knownConnections point
                componentSize <- componentSize + 1
                if List.length neighbors <> 2 then
                    closed <- false
                for neighbor in neighbors do
                    if visited.Add(neighbor) then
                        pending.Enqueue(neighbor)

            if closed && componentSize < totalTraces then Some start else None)

let snapshotBoard() =
    Dictionary<Point, char>(known), HashSet<Point>(damaged)

let restoreBoard (savedKnown: Dictionary<Point, char>, savedDamaged: HashSet<Point>) =
    known.Clear()
    for KeyValue(point, shape) in savedKnown do
        known.Add(point, shape)
    damaged.Clear()
    damaged.UnionWith(savedDamaged)

let tryShape (p: Point) (shape: char) =
    let savedBoard = snapshotBoard()
    known.Add(p, shape)
    damaged.Remove(p) |> ignore

    let result =
        match tryReconstructBoard() with
        | Error point -> Error (NoValidShape point)
        | Ok () ->
            match findUnfinishedLoop() with
            | Some point -> Error (PrematureLoop point)
            | None -> Ok ()

    match result with
    | Ok () -> Ok ()
    | Error error ->
        restoreBoard savedBoard
        Error error

let isSingleLoop() =
    damaged.Count = 0
    && known.Count > 0
    && (known.Keys |> Seq.forall (fun point -> knownConnections point |> List.length = 2))
    && Option.isNone (findUnfinishedLoop())

let solveBoard() =
    let originalBoard = snapshotBoard()

    let rec search() =
        match bestTileToTry() with
        | None -> isSingleLoop()
        | Some (_, []) -> false
        | Some (point, shapes) ->
            let savedBoard = snapshotBoard()
            shapes
            |> List.exists (fun shape ->
                match tryShape point shape with
                | Ok () when search() -> true
                | _ ->
                    restoreBoard savedBoard
                    false)

    let solved =
        match tryReconstructBoard() with
        | Error _ -> false
        | Ok () when Option.isSome (findUnfinishedLoop()) -> false
        | Ok () -> search()

    if not solved then
        restoreBoard originalBoard
    solved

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

let timeToPrint(board: Dictionary<Point, char>) =
    board
    |> Seq.sumBy(fun kvp -> factorOf(kvp.Value, kvp.Key))

let execute() =
    // let path = "day09/test_input_09.txt"
    let path = "day09/day09_input.txt"
    parseContent (LocalHelper.GetLinesFromFile path)
    let _ = solveBoard()
    timeToPrint known
