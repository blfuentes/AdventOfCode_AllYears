module day06_part01

open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp
open System.Collections.Generic
open System.Text.RegularExpressions

let Connections = Dictionary<int, HashSet<int>>()

let parseContent(lines: string array) =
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

let sumDistances (start: int) =
    let visited = HashSet<int>()
    let toTravel = Queue<int*int>()
    let mutable total = 0

    visited.Add(start) |> ignore
    toTravel.Enqueue(start, 0)
    while toTravel.Count > 0 do
        let (pos, distance) = toTravel.Dequeue()
        total <- total + distance
        for conn in Connections[pos] do
            if visited.Add(conn) then
                toTravel.Enqueue(conn, distance + 1)
    total

let buildDistanceMap() =
    Connections.Keys |> Seq.minBy sumDistances


let execute() =
    //let path = "day06/test_input_06.txt"
    let path = "day06/day06_input.txt"
    parseContent (LocalHelper.GetLinesFromFile path)
    buildDistanceMap()
