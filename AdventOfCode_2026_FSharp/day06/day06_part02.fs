module day06_part02

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp
open System.Collections.Generic
open System.Text.RegularExpressions

let Connections = Dictionary<int, HashSet<int>>()

let parseContent(lines: string array) =
    Connections.Clear()
    let parseLine (line: string) =
        let numbers = Regex.Matches(line, @"\d+") |> Seq.map(fun m -> (int)m.Value) |> List.ofSeq
        let id::conns = numbers

        numbers |> List.iter(fun n ->
            Connections.TryAdd(n, HashSet<int>()) |> ignore
        )
        
        conns |> List.iter (fun c ->
            Connections[id].Add(c) |> ignore
            Connections[c].Add(id) |> ignore
        )

    lines |> Array.iter parseLine

let distancesFrom (start: int) =
    let distances = Dictionary<int, int>()
    let toTravel = Queue<int>()

    distances.Add(start, 0)
    toTravel.Enqueue(start)
    while toTravel.Count > 0 do
        let pos = toTravel.Dequeue()
        for conn in Connections[pos] do
            if distances.TryAdd(conn, distances[pos] + 1) then
                toTravel.Enqueue(conn)

    distances

let reconstructGrid() =
    let side = int (sqrt (float Connections.Count))

    let corners =
        Connections
        |> Seq.filter (fun entry -> entry.Value.Count = 2)
        |> Seq.map (fun entry -> entry.Key)
        |> Seq.toArray

    let fromA = distancesFrom corners[0]
    let cornerB =
        corners
        |> Array.find (fun corner -> fromA[corner] = side - 1)
    let fromB = distancesFrom cornerB

    Connections.Keys
    |> Seq.map (fun light ->
        let da, db = fromA[light], fromB[light]
        let x = (da - db + side - 1) / 2
        let y = (da + db - (side - 1)) / 2
        light, (x, y))
    |> Map.ofSeq

let findCoordinates (known: (int * (int * int)) list) target =
    let grid = reconstructGrid()
    let (anchor, (anchorX, anchorY)) = List.head known
    let orientations =
        [ for swap in [false; true] do
            for sx in [-1; 1] do
                for sy in [-1; 1] do
                    yield fun (x, y) ->
                        if swap then (sx * y, sy * x) else (sx * x, sy * y) ]

    orientations
    |> List.pick (fun orient ->
        let x, y = orient grid[anchor]
        let dx, dy = anchorX - x, anchorY - y
        let translate (x, y) = (x + dx, y + dy)
        if known |> List.forall (fun (light, position) -> grid[light] |> orient |> translate = position) then
            Some (grid[target] |> orient |> translate)
        else
            None)

let execute() =
    //let path = "day06/test_input_06.txt"
    let path = "day06/day06_input.txt"
    parseContent (LocalHelper.GetLinesFromFile path)
    let x, y = findCoordinates [1, (47, 30); 2, (29, 59); 3, (56, 35)] 2026
    sprintf "%d,%d" x y