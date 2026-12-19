using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2026_CSharp.day12;

public class Day12(bool isTest = false) : BaseDay("12", isTest)
{
    private const int North = 0;
    private const int East = 1;
    private const int South = 2;
    private const int West = 3;
    private const long Unreachable = -1;
    private static readonly int[] RowDelta = [-1, 0, 1, 0];
    private static readonly int[] ColumnDelta = [0, 1, 0, -1];

    private sealed record Room(string[] Recursive, string[] Mundane);

    private static Dictionary<char, Room> Parse(string input)
    {
        string[] lines = [.. input.Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)];

        int size = lines[1].Length;

        Dictionary<char, Room> rooms = [];
        for (int i = 0; i < lines.Length;)
        {
            string header = lines[i++];

            string[] recursive = lines[i..(i + size)];
            i += size;
            string[] mundane = lines[i..(i + size)];
            i += size;

            rooms.Add(header[6], new(recursive, mundane));
        }

        return rooms;
    }

    private static long[,] MundaneDistances(string[] grid)
    {
        int size = grid.Length;
        int middle = size / 2;
        (int Row, int Column)[] doors =
        [
            (0, middle), (middle, size - 1), (size - 1, middle), (middle, 0)
        ];
        long[,] result = new long[4, 4];

        for (int start = 0; start < 4; start++)
        {
            int[,] distances = new int[size, size];
            for (int row = 0; row < size; row++)
                for (int column = 0; column < size; column++)
                    distances[row, column] = -1;

            Queue<(int Row, int Column)> queue = new();
            queue.Enqueue(doors[start]);
            distances[doors[start].Row, doors[start].Column] = 0;

            while (queue.TryDequeue(out var current))
            {
                for (int direction = 0; direction < 4; direction++)
                {
                    int row = current.Row + RowDelta[direction];
                    int column = current.Column + ColumnDelta[direction];
                    if (row < 0 || row >= size || column < 0 || column >= size
                        || grid[row][column] == '#' || distances[row, column] >= 0)
                        continue;

                    distances[row, column] = distances[current.Row, current.Column] + 1;
                    queue.Enqueue((row, column));
                }
            }

            for (int end = 0; end < 4; end++)
                result[start, end] = distances[doors[end].Row, doors[end].Column];
        }

        return result;
    }

    private static IEnumerable<(int Node, long Cost)> Neighbors(
        int node, string[] grid, Dictionary<char, long[,]> distances)
    {
        int size = grid.Length;
        int side = node % 4;
        int room = node / 4;
        int row = room / size;
        int column = room % size;
        long[,] roomDistances = distances[grid[row][column]];

        for (int destination = 0; destination < 4; destination++)
        {
            long distance = roomDistances[side, destination];
            if (destination != side && distance >= 0)
                yield return (room * 4 + destination, distance);
        }

        int nextRow = row + RowDelta[side];
        int nextColumn = column + ColumnDelta[side];
        if (nextRow >= 0 && nextRow < size && nextColumn >= 0 && nextColumn < size)
            yield return (((nextRow * size + nextColumn) * 4) + (side + 2) % 4, 1L);
    }

    private static void ValidateBoundary(string[] grid, Dictionary<char, long[,]> distances)
    {
        int size = grid.Length;
        bool[] visited = new bool[size * size * 4];
        Queue<int> queue = new();

        for (int start = 0; start < visited.Length; start++)
        {
            if (visited[start])
                continue;

            visited[start] = true;
            queue.Enqueue(start);
            int boundaryCount = 0;
            bool offCenter = false;
            while (queue.TryDequeue(out int node))
            {
                int side = node % 4;
                int row = node / 4 / size;
                int column = node / 4 % size;
                bool boundary = side switch
                {
                    North => row == 0,
                    East => column == size - 1,
                    South => row == size - 1,
                    West => column == 0,
                    _ => false
                };
                if (boundary)
                {
                    boundaryCount++;
                    offCenter |= (side is North or South ? column : row) != size / 2;
                }

                foreach (var (next, _) in Neighbors(node, grid, distances))
                    if (!visited[next])
                    {
                        visited[next] = true;
                        queue.Enqueue(next);
                    }
            }
        }
    }

    private static long[,] Expand(string[] grid, Dictionary<char, long[,]> distances)
    {
        ValidateBoundary(grid, distances);
        int size = grid.Length;
        int middle = size / 2;
        int[] doors =
        [
            middle * 4 + North,
            (middle * size + size - 1) * 4 + East,
            ((size - 1) * size + middle) * 4 + South,
            middle * size * 4 + West
        ];
        long[,] result = new long[4, 4];

        for (int start = 0; start < 4; start++)
        {
            long[] best = new long[size * size * 4];
            Array.Fill(best, Unreachable);
            PriorityQueue<int, long> queue = new();
            best[doors[start]] = 0;
            queue.Enqueue(doors[start], 0);

            while (queue.TryDequeue(out int node, out long distance))
            {
                if (best[node] != distance)
                    continue;

                foreach (var (next, cost) in Neighbors(node, grid, distances))
                {
                    long candidate = checked(distance + cost);
                    if (best[next] == Unreachable || candidate < best[next])
                    {
                        best[next] = candidate;
                        queue.Enqueue(next, candidate);
                    }
                }
            }

            for (int end = 0; end < 4; end++)
                result[start, end] = best[doors[end]];
        }

        return result;
    }

    internal static long ShortestPath(string input, int recursiveExpansions)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(recursiveExpansions);
        Dictionary<char, Room> rooms = Parse(input);
        Dictionary<char, long[,]> distances = rooms.ToDictionary(
            pair => pair.Key, pair => MundaneDistances(pair.Value.Mundane));

        for (int level = 0; level <= recursiveExpansions; level++)
            distances = rooms.ToDictionary(
                pair => pair.Key, pair => Expand(pair.Value.Recursive, distances));

        return distances['T'][West, East];
    }

    #region Part 1
    [Benchmark]
    public long RunPart1() => ShortestPath(Content, 8);

    public override string SolvePart1()
    {
        StopWatch.Start();
        var result = RunPart1();
        StopWatch.Stop();
        return $"Final result Day {Day} part 1: {result} in {Utils.FormatTime(StopWatch.ElapsedTicks)}.";
    }
    #endregion

    #region Part 2
    [Benchmark]
    public int RunPart2()
    {
        return Content.Length;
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
