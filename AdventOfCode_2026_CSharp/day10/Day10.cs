using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2026_CSharp.day10;

public class Day10 : BaseDay
{
    record Lake(
        HashSet<Location> Robots,
        HashSet<Location> Shelters,
        HashSet<Location> Crystals,
        HashSet<Location> Free
        );

    private readonly Lake[] _lakes;

    public Day10(bool isTest = false) : base("10", isTest)
    {
        string sectionSeparator = "\n\n";
        if (Content.Contains("\r\n"))
            sectionSeparator = "\r\n\r\n";

        int lakeIdx = 0;
        string[] sections = Content.Split(sectionSeparator);
        _lakes = new Lake[sections.Length];

        foreach (var section in sections)
        {
            int row = 0;
            HashSet<Location> robots = [];
            HashSet<Location> shelters = [];
            HashSet<Location> crystals = [];
            HashSet<Location> free = [];

            foreach (var line in section.EnumerateLines())
            {
                int col = 0;
                foreach (var c in line)
                {
                    Location lo = new(row, col);
                    switch (c)
                    {
                        case '#':
                            crystals.Add(lo);
                            break;
                        case '@':
                            robots.Add(lo);
                            free.Add(lo);
                            break;
                        case 'S':
                            shelters.Add(lo);
                            free.Add(lo);
                            break;
                        default:
                            free.Add(lo);
                            break;
                    }
                    col++;
                }
                row++;
            }

            _lakes[lakeIdx++] = new(robots, shelters, crystals, free);
        }
    }

    #region Part 1

    List<(int dr, int dc)> _neighbours = [(0, -1), (0, 1), (-1, 0), (1, 0)];

    long FindPath(Lake lake, Location start)
    {
        Queue<(Location, long d)> queue = [];
        HashSet<Location> visited = [];

        queue.Enqueue((start, 0L));
        visited.Add(start);
        while (queue.TryDequeue(out (Location p, long d) current))
        {
            if (lake.Shelters.Contains(current.p))
            {
                return current.d;
            }
            else
            {
                foreach ((int dr, int dc) in _neighbours)
                {
                    var p = new Location(current.p.Row + dr, current.p.Col + dc);
                    if (visited.Add(p) && !lake.Crystals.Contains(p))
                    {
                        queue.Enqueue((p, current.d + 1L));
                    }
                }
            }
        }
        return -1;
    }

    [Benchmark]
    public long RunPart1()
    {
        return
            _lakes
            .Select(l => l.Robots.Sum(r => FindPath(l, r)))
            .Aggregate(1L, (acc, p) => acc * p);
    }

    public override string SolvePart1()
    {
        StopWatch.Start();
        var result = RunPart1();
        StopWatch.Stop();
        return $"Final result Day {Day} part 1: {result} in {Utils.FormatTime(StopWatch.ElapsedTicks)}.";
    }
    #endregion

    #region Part 2
    record struct Location(int Row, int Col)
    {
        public int Row = Row;
        public int Col = Col;
    }
    long FindSimultaneous(Lake lake)
    {
        // build all distances to shelters
        Dictionary<Location, long> alldistances = [];
        Queue<(Location target, long distance)> shelterqueue = [];
        HashSet<Location> scanvisited = [];
        foreach (var shelter in lake.Shelters)
        {
            shelterqueue.Enqueue((shelter, 0));
        }
        while (shelterqueue.TryDequeue(out (Location t, long d) current))
        {
            scanvisited.Add(current.t);
            alldistances.Add(current.t, current.d);
            foreach ((int dr, int dc) in _neighbours)
            {
                var newPos = new Location(current.t.Row + dr, current.t.Col + dc);
                if (!lake.Crystals.Contains(newPos) && scanvisited.Add(newPos))
                {
                    shelterqueue.Enqueue((newPos, current.d + 1L));
                }
            }
        }

        long Euristic(List<Location> positions)
        {
            return
                alldistances
                .Where(kvp => positions.Contains(kvp.Key))
                .Max(kvp => kvp.Value);

        }

        static string KeyOf(List<Location> locations)
        {
            return String.Join("|", locations.Select(l => $"{l.Row}-{l.Col}"));
        }

        Dictionary<string, long> Visited = [];
        PriorityQueue<(List<Location> Robots, long Distance), long> priorityQueue = new();
        List<Location> startingState = [.. lake.Robots.Select(r => new Location(r.Row, r.Col))];

        Visited.Add(KeyOf(startingState), 0);

        priorityQueue.Enqueue((startingState, 0), 0);

        while (priorityQueue.TryDequeue(out (List<Location> robots, long distance) current, out long prio))
        {
            // if (priorityQueue.Count % 1000 == 0)
            //     Console.WriteLine($"Queue size: {priorityQueue.Count}");

            if (current.robots.All(lake.Shelters.Contains))
            {
                // all robots reached at same time...
                return current.distance;
            }
            else
            {
                foreach ((int dr, int dc) in _neighbours)
                {
                    List<Location> newPositions = [];
                    foreach (var robot in current.robots)
                    {
                        var newPos = new Location(robot.Row + dr, robot.Col + dc);
                        if (!lake.Crystals.Contains(newPos))
                            newPositions.Add(newPos);
                        else
                            newPositions.Add(robot);
                    }
                    var h = Euristic(newPositions);
                    var g = current.distance + 1L;
                    long newPrio = g + h;
                    string key = KeyOf(newPositions);
                    if (Visited.TryAdd(key, g))
                    {
                        priorityQueue.Enqueue((newPositions, g), newPrio);
                    }
                    else
                    {
                        if (Visited[key] > g)
                        {
                            Visited[key] = g;
                            priorityQueue.Enqueue((newPositions, g), newPrio);
                        }
                    }
                }
            }
        }

        return -1;
    }

    [Benchmark]
    public long RunPart2()
    {
        return
            _lakes
            .Select(FindSimultaneous)
            .Aggregate(1L, (acc, p) => acc * p);
    }

    public override string SolvePart2()
    {
        StopWatch.Start();
        var result = RunPart2();
        StopWatch.Stop();
        return $"Final result Day {Day} part 2: {result} in {Utils.FormatTime(StopWatch.ElapsedTicks)}.";
    }
    #endregion
}
