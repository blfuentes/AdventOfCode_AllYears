module day07_part01
  
open AdventOfCode_2026_FSharp.Modules
open AdventOfCode_Utilities_FSharp

open System.Collections.Generic

type Location =
    | Basic of Id: string * X:int * Y: int
    | Reference of Id: string * X:int * Y:int * Ref:string
    | Between of Id: string * Left:string * Right:string

let parseContent (lines: string array) =
    let locations = Dictionary<string, Location>()
    let duplicated = HashSet<Location>()
    for line in lines do
        let parts = line.Split(" ")
        let point =
            match parts.Length with
            | 4 -> // Basic type
                let (x, y) = (int(parts[3].Split(",")[0]), int(parts[3].Split(",")[1]))
                Basic(parts[0], x, y)
            | 5 -> // Reference type
                let (x, y) = (int(parts[2].Split(",")[0]), int(parts[2].Split(",")[1]))
                Reference(parts[0], x, y, parts[4])
            | 6 -> // Between type
                Between(parts[0], parts[3], parts[5])
            | _ -> failwith "cannot parse line"
        if locations.ContainsKey(parts[0]) then
            duplicated.Add(point)|> ignore
            duplicated.Add(locations[parts[0]]) |> ignore
            locations.Remove(parts[0]) |> ignore
        else
            locations.Add(parts[0], point)
    (locations, duplicated)

let solveLocations(locations: Dictionary<string, Location>) =
    let queue = Queue<Location>()
    //for location in locations.Values do
    //    queue.Enqueue(location)
    queue.Enqueue(locations["SHOVEL"])
    while queue.Count > 0 do
        let current = queue.Dequeue()
        match current with
        | Basic(id, x, y) -> // basic doesn't need to be processed again
            ignore()
        | Reference(id, x, y, ref) -> // check if I know the reference
            match locations[ref] with
            | Basic(ri, rx, ry) ->
                let (nx, ny) = (x + rx, y + ry)
                locations[id] <- Basic(id, nx, ny)
            | _ ->
                queue.Enqueue(locations[ref])
                queue.Enqueue(current)
        | Between(id, left, right) -> // check if I know both sides
            match (locations[left], locations[right]) with
            | (Basic(li, lx, ly), Basic(ri, rx, ry)) ->
                let (nx, ny) = ((rx + lx)/ 2, (ry + ly) / 2)
                locations[id] <- Basic(id, nx, ny)
            | (Basic(_, _, _), _) ->
                queue.Enqueue(locations[right])
                queue.Enqueue(current)
            | (_, Basic(_, _, _)) ->
                queue.Enqueue(locations[left])
                queue.Enqueue(current)
            | (_, _) ->
                queue.Enqueue(locations[left])
                queue.Enqueue(locations[right])
                queue.Enqueue(current)

    
    let (sx, sy) =
        match locations["SHOVEL"] with
        | Basic(id, x, y) ->
            (x, y)
        | _ ->
            failwith "cannot resolve"
         
    sprintf "%d,%d" sx sy
let execute() =
    //let path = "day07/test_input_07.txt"
    let path = "day07/day07_input.txt"
    let (locations, duplicated) = parseContent(LocalHelper.GetLinesFromFile path)
    solveLocations locations