module day10_part02

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp
open System.Collections.Generic

type Int2D = {
    Row: int
    Col: int
}

let mapSeparator = sprintf "%s%s" System.Environment.NewLine System.Environment.NewLine

type RobotMap = {
    Robots: Dictionary<int, Int2D>
    Exits: HashSet<Int2D>
    Walls: HashSet<Int2D>
}

let maps = HashSet<RobotMap>() 

let parseContent(content: string) =
    let inputSections = content.Split(mapSeparator)
    inputSections
    |> Array.iter(fun section ->
        let lines = section.Split(System.Environment.NewLine)
        let robotsSection = Dictionary<int, Int2D>()
        let exitsSection = HashSet<Int2D>()
        let wallsSection = HashSet<Int2D>()

        let mutable robotId = 0
        for row in 0..lines.Length - 1 do
            for col in 0..lines[0].Length - 1 do
                let c = lines[row][col]
                let cell = { Row = row; Col = col }
                match c with
                | '@' ->
                    robotsSection.Add(robotId, cell)
                    robotId <- robotId + 1
                | '#' ->
                    wallsSection.Add(cell) |> ignore
                | 'S' ->
                    exitsSection.Add(cell) |> ignore
                | _ -> ignore()

        maps.Add({ Robots = robotsSection; Exits = exitsSection; Walls = wallsSection}) |> ignore
    )

let findPath(robotmap: RobotMap) =
    let starts = robotmap.Robots.Values |> Array.ofSeq
    let directions = [| (0, 1); (0, -1); (1, 0); (-1, 0) |]
    let distances = Dictionary<Int2D, int64>()
    let distanceQueue = Queue<Int2D>()

    for exit in robotmap.Exits do
        distances.Add(exit, 0L)
        distanceQueue.Enqueue(exit)

    while distanceQueue.Count > 0 do
        let pos = distanceQueue.Dequeue()
        for (dr, dc) in directions do
            let next = { Row = pos.Row + dr; Col = pos.Col + dc }
            if not (robotmap.Walls.Contains(next)) && distances.TryAdd(next, distances[pos] + 1L) then
                distanceQueue.Enqueue(next)

    // the max distance is the lower bound
    let heuristic positions =
        positions
        |> Array.fold (fun longest pos -> max longest distances[pos]) 0L

    let queue = PriorityQueue<Int2D array * int64, int64 * int64>()
    let bestDistances = Dictionary<Int2D array, int64>(HashIdentity.Structural)
    bestDistances.Add(starts, 0L)
    queue.Enqueue((starts, 0L), (heuristic starts, 0L))

    let mutable result = None
    while Option.isNone result && queue.Count > 0 do
        let (positions, d) = queue.Dequeue()
        if bestDistances[positions] = d then
            if positions |> Array.forall robotmap.Exits.Contains then
                result <- Some d
            else
                for (dr, dc) in directions do
                    let next =
                        positions
                        |> Array.map (fun pos ->
                            let candidate = { Row = pos.Row + dr; Col = pos.Col + dc }
                            if robotmap.Walls.Contains(candidate) then pos else candidate)

                    let nextDistance = d + 1L
                    match bestDistances.TryGetValue(next) with
                    | true, previous when previous <= nextDistance -> ()
                    | _ ->
                        bestDistances[next] <- nextDistance
                        queue.Enqueue((next, nextDistance), (nextDistance + heuristic next, -nextDistance))

    match result with
    | Some distance -> distance
    | None -> failwith "cannot reach all exits???"

let solve() =
    maps
    |> Seq.map findPath
    |> Seq.reduce ((*))

let execute() =
    // let path = "day10/test_input_10.txt"
    let path = "day10/day10_input.txt"
    parseContent(LocalHelper.GetContentFromFile path)
    solve()