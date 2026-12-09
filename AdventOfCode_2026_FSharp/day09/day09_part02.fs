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

let private neighboringPoints (p: Point) =
    [ { Row = p.Row; Col = p.Col - 1 }
      { Row = p.Row; Col = p.Col + 1 }
      { Row = p.Row - 1; Col = p.Col }
      { Row = p.Row + 1; Col = p.Col } ]

let private tryReconstructFrom (onRepair: Point -> unit) (initialPoints: Point seq) =
    let pending = Queue<Point>()
    let queued = HashSet<Point>()
    let mutable contradiction = None

    let enqueue p =
        if damaged.Contains(p) && queued.Add(p) then
            pending.Enqueue(p)

    initialPoints |> Seq.iter enqueue
    while pending.Count > 0 && Option.isNone contradiction do
        let p = pending.Dequeue()
        queued.Remove(p) |> ignore
        match hasTwoConnections p with
        | Ok (Some c) ->
            known.Add(p, c)
            damaged.Remove(p) |> ignore
            onRepair p
            neighboringPoints p |> List.iter enqueue
        | Ok None -> ()
        | Error point -> contradiction <- Some point
    match contradiction with
    | Some point -> Error point
    | None -> Ok ()

let tryReconstructBoard() =
    tryReconstructFrom ignore damaged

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

type private LoopChange =
    | AddedPoint of Point
    | JoinedComponents of child: Point * parent: Point * oldSize: int
    | FoundLoop of Point option

type private LoopTracker(totalTraces: int) =
    let parents = Dictionary<Point, Point>()
    let sizes = Dictionary<Point, int>()
    let changes = ResizeArray<LoopChange>()
    let mutable unfinishedLoop = None

    let root point =
        let mutable current = point
        while parents[current] <> current do
            current <- parents[current]
        current

    member _.Checkpoint = changes.Count
    member _.UnfinishedLoop = unfinishedLoop

    member _.Add(point: Point) =
        parents.Add(point, point)
        sizes.Add(point, 1)
        changes.Add(AddedPoint point)
        for neighbor in knownConnections point do
            if parents.ContainsKey(neighbor) then
                let first = root point
                let second = root neighbor
                if first = second then
                    if sizes[first] < totalTraces then
                        changes.Add(FoundLoop unfinishedLoop)
                        unfinishedLoop <- Some point
                else
                    let parent, child =
                        if sizes[first] >= sizes[second] then first, second
                        else second, first
                    changes.Add(JoinedComponents(child, parent, sizes[parent]))
                    parents[child] <- parent
                    sizes[parent] <- sizes[parent] + sizes[child]

    member _.Rollback(checkpoint: int) =
        for i in changes.Count - 1 .. -1 .. checkpoint do
            match changes[i] with
            | AddedPoint point ->
                parents.Remove(point) |> ignore
                sizes.Remove(point) |> ignore
            | JoinedComponents(child, parent, oldSize) ->
                parents[child] <- child
                sizes[parent] <- oldSize
            | FoundLoop previous -> unfinishedLoop <- previous
        changes.RemoveRange(checkpoint, changes.Count - checkpoint)

    member _.Commit() = changes.Clear()

let private createLoopTracker() =
    let tracker = LoopTracker(known.Count + damaged.Count)
    for point in known.Keys do
        tracker.Add(point)
    tracker.Commit()
    tracker

let snapshotBoard() =
    Dictionary<Point, char>(known), HashSet<Point>(damaged)

let restoreBoard (savedKnown: Dictionary<Point, char>, savedDamaged: HashSet<Point>) =
    known.Clear()
    for KeyValue(point, shape) in savedKnown do
        known.Add(point, shape)
    damaged.Clear()
    damaged.UnionWith(savedDamaged)

let private tryShapeFrom (tracker: LoopTracker) (initialPoints: seq<Point>) (p: Point) (shape: char) =
    let savedBoard = snapshotBoard()
    let checkpoint = tracker.Checkpoint
    known.Add(p, shape)
    damaged.Remove(p) |> ignore
    tracker.Add(p)

    let result =
        match tryReconstructFrom tracker.Add initialPoints with
        | Error point -> Error (NoValidShape point)
        | Ok () ->
            match tracker.UnfinishedLoop with
            | Some point -> Error (PrematureLoop point)
            | None -> Ok ()

    match result with
    | Ok () -> Ok ()
    | Error error ->
        restoreBoard savedBoard
        tracker.Rollback(checkpoint)
        Error error

let tryShape (p: Point) (shape: char) =
    tryShapeFrom (createLoopTracker()) damaged p shape

let isSingleLoop() =
    damaged.Count = 0
    && known.Count > 0
    && (known.Keys |> Seq.forall (fun point -> knownConnections point |> List.length = 2))
    && Option.isNone (findUnfinishedLoop())

let solveBoard() =
    let originalBoard = snapshotBoard()

    let rec search (tracker: LoopTracker) =
        match bestTileToTry() with
        | None -> isSingleLoop()
        | Some (_, []) -> false
        | Some (point, shapes) ->
            let savedBoard = snapshotBoard()
            let checkpoint = tracker.Checkpoint
            shapes
            |> List.exists (fun shape ->
                match tryShapeFrom tracker (neighboringPoints point) point shape with
                | Ok () when search tracker -> true
                | _ ->
                    restoreBoard savedBoard
                    tracker.Rollback(checkpoint)
                    false)

    let solved =
        match tryReconstructBoard() with
        | Error _ -> false
        | Ok () ->
            let tracker = createLoopTracker()
            Option.isNone tracker.UnfinishedLoop && search tracker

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
