module day12_part01

open System
open System.Collections.Generic
open System.Text.RegularExpressions
open AdventOfCode_2026_FSharp.Modules

type Room =
    { Recursive: string array
      Mundane: string array }

let parseContent (lines: string array) =
    let sections = ResizeArray<ResizeArray<string>>()
    for rawLine in lines do
        let line = rawLine.Trim()
        if line.StartsWith("Room \"") then
            sections.Add(ResizeArray<string>())
            sections[sections.Count - 1].Add(line)
        elif line <> "" then
            sections[sections.Count - 1].Add(line)

    let mutable rooms = Map.empty
    for section in sections do
        let header = Regex.Match(section[0], "^Room \"(.)\":$")
        let name = header.Groups[1].Value[0]
        let size = (section.Count - 1) / 2
        let recursive = Array.init size (fun i -> section[i + 1])
        let mundane = Array.init size (fun i -> section[i + size + 1])
        rooms <- Map.add name { Recursive = recursive; Mundane = mundane } rooms
    rooms

let private infinity = Int64.MaxValue

let private mundaneDistances name (grid: string array) =
    let n = grid.Length
    let middle = n / 2
    let ports = [| (0, middle); (middle, n - 1); (n - 1, middle); (middle, 0) |]

    let result = Array2D.create 4 4 infinity
    for source = 0 to 3 do
        let distances = Array2D.create n n -1
        let queue = Queue<int * int>()
        let row, col = ports[source]
        distances[row, col] <- 0
        queue.Enqueue(row, col)
        while queue.Count > 0 do
            let r, c = queue.Dequeue()
            for dr, dc in [| -1, 0; 0, 1; 1, 0; 0, -1 |] do
                let nr, nc = r + dr, c + dc
                if nr >= 0 && nr < n && nc >= 0 && nc < n &&
                   grid[nr][nc] = '.' && distances[nr, nc] = -1 then
                    distances[nr, nc] <- distances[r, c] + 1
                    queue.Enqueue(nr, nc)
        for target = 0 to 3 do
            let r, c = ports[target]
            if distances[r, c] >= 0 then
                result[source, target] <- int64 distances[r, c]
    result

let private compose name (room: Room) (children: Map<char, int64[,]>) =
    let n = room.Recursive.Length
    let node r c side = ((r * n + c) * 4) + side
    let graph = Array.init (n * n * 4) (fun _ -> ResizeArray<struct (int * int64)>())
    let addEdge a b weight =
        graph[a].Add(struct (b, weight))
        graph[b].Add(struct (a, weight))

    for r = 0 to n - 1 do
        for c = 0 to n - 1 do
            let distances = children[room.Recursive[r][c]]
            for a = 0 to 3 do
                for b = a + 1 to 3 do
                    if distances[a, b] <> infinity then
                        addEdge (node r c a) (node r c b) distances[a, b]
            if c + 1 < n then addEdge (node r c 1) (node r (c + 1) 3) 1L
            if r + 1 < n then addEdge (node r c 2) (node (r + 1) c 0) 1L

    let boundary =
        [| for i = 0 to n - 1 do
               yield node 0 i 0, i = n / 2
               yield node i (n - 1) 1, i = n / 2
               yield node (n - 1) i 2, i = n / 2
               yield node i 0 3, i = n / 2 |]
    let components = Array.create graph.Length -1
    let queue = Queue<int>()
    let mutable componentCount = 0
    for start = 0 to graph.Length - 1 do
        if components[start] = -1 then
            components[start] <- componentCount
            queue.Enqueue(start)
            while queue.Count > 0 do
                let current = queue.Dequeue()
                for struct (next, _) in graph[current] do
                    if components[next] = -1 then
                        components[next] <- componentCount
                        queue.Enqueue(next)
            componentCount <- componentCount + 1

    let boundaryCount = Array.zeroCreate componentCount
    for port, _ in boundary do
        let group = components[port]
        boundaryCount[group] <- boundaryCount[group] + 1

    let middle = n / 2
    let ports =
        [| node 0 middle 0
           node middle (n - 1) 1
           node (n - 1) middle 2
           node middle 0 3 |]
    let result = Array2D.create 4 4 infinity
    for source = 0 to 3 do
        let distances = Array.create graph.Length infinity
        let pending = PriorityQueue<int, int64>()
        distances[ports[source]] <- 0L
        pending.Enqueue(ports[source], 0L)
        while pending.Count > 0 do
            let mutable current = 0
            let mutable distance = 0L
            if pending.TryDequeue(&current, &distance) && distance = distances[current] then
                for struct (next, weight) in graph[current] do
                    let candidate = distance + weight
                    if candidate < distances[next] then
                        distances[next] <- candidate
                        pending.Enqueue(next, candidate)
        for target = 0 to 3 do
            result[source, target] <- distances[ports[target]]
    result

let solve expansions rooms =
    let mutable distances = rooms |> Map.map (fun name room -> mundaneDistances name room.Mundane)
    for _ = 0 to expansions do
        let previous = distances
        distances <- rooms |> Map.map (fun name room -> compose name room previous)
    let answer = distances['T'][3, 1]

    answer

let execute() =
    //let path = "day12/test_input_12.txt"
    let path = "day12/day12_input.txt"
    LocalHelper.GetLinesFromFile path
    |> parseContent
    |> solve 8
