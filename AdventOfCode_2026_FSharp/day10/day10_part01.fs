module day10_part01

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
    robotmap.Robots
    |> Seq.sumBy(fun rb ->
        let start = rb.Value
        let visited = HashSet<Int2D>()
        let queue = Queue<(Int2D*int64)>()
        let mutable distance = 0L
        let mutable found = false
        queue.Enqueue((start, 0))
        visited.Add(start) |> ignore
        while not found && queue.Count > 0 do
            let (pos, d) = queue.Dequeue()
            if robotmap.Exits.Contains(pos) then
                found <- true
                distance <- d
            else
                for (dr, dc) in [(0, 1); (0, -1); (1, 0); (-1, 0)] do
                    let newPos = { Row = pos.Row + dr; Col = pos.Col + dc }
                    if not (robotmap.Walls.Contains(newPos)) && visited.Add(newPos) then
                        queue.Enqueue((newPos, d + 1L))
                
        int64(distance)
    )

let solve() =
    maps
    |> Seq.map findPath
    |> Seq.reduce ((*))

let execute() =
    //let path = "day10/test_input_10.txt"
    let path = "day10/day10_input.txt"
    parseContent(LocalHelper.GetContentFromFile path)
    solve()