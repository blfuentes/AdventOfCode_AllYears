using System.Text.RegularExpressions;
using BenchmarkDotNet.Attributes;
using Microsoft.VisualBasic;

namespace AdventOfCode_2026_CSharp.day06;

public partial class Day06 : BaseDay
{
    private readonly Dictionary<int, HashSet<int>> _connections = [];
    public Day06(bool isTest = false) : base("06", isTest)
    {
        var lines = File.ReadAllLines(InputPath);
        foreach (var line in lines)
        {
            int[] numbers = [.. NumbersRegex().Matches(line).Select(m => int.Parse(m.Value))];
            foreach (var number in numbers)
            {
                _connections.TryAdd(number, []);
            }
            foreach (var conn in numbers[1..])
            {
                _connections[numbers[0]].Add(conn);
                _connections[conn].Add(numbers[0]);
            }
        }
    }


    #region Part 1
    int SumOfDistances(int start)
    {
        int total = 0;
        HashSet<int> visited = [];
        Queue<(int p, int distance)> toVisit = [];
        toVisit.Enqueue((start, 0));

        while (toVisit.TryDequeue(out var current))
        {
            visited.Add(current.p);
            total += current.distance;
            foreach (var conn in _connections[current.p])
            {
                if (visited.Add(conn))
                {
                    toVisit.Enqueue((conn, current.distance + 1));
                }
            }
        }

        return total;
    }

    [Benchmark]
    public int RunPart1()
    {
        var distances =
            _connections.Keys
            .Select(k => (k, distance: SumOfDistances(k)));
        return distances.MinBy(d => d.distance).k;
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

    Dictionary<int, int> Distances(int start)
    {
        HashSet<int> visited = [];
        Queue<(int p, int distance)> toVisit = [];
        toVisit.Enqueue((start, 0));
        Dictionary<int, int> distances = [];
        while (toVisit.TryDequeue(out var current))
        {
            visited.Add(current.p);
            distances.Add(current.p, current.distance);
            foreach (var conn in _connections[current.p])
            {
                if (visited.Add(conn))
                {
                    toVisit.Enqueue((conn, current.distance + 1));
                }
            }
        }

        return distances;
    }

    [Benchmark]
    public string RunPart2()
    {
        int sideLength = (int)Math.Sqrt(_connections.Count);
        var corners = _connections.Where(c => c.Value.Count == 2);
        int cornerA = corners.First().Key;
        var dA = Distances(cornerA);
        int cornerB = corners.First(c => dA[c.Key] == sideLength - 1).Key;
        var dB = Distances(cornerB);

        Dictionary<int, (int x, int y)> positions = [];
        foreach (var c in _connections.Keys)
        {
            (int da, int db) = (dA[c], dB[c]);
            int x = (da - db + sideLength - 1) / 2;
            int y = (da + db - (sideLength - 1)) / 2;
            positions.Add(c, (x, y));
        }

        static (int x, int y) Orientate((bool s, int x, int y) o, (int x, int y) pos)
        {
            return o.s ? (o.x * pos.y, o.y * pos.x) : (o.x * pos.x, o.y * pos.y);
        }

        int[] signs = [-1, 1];
        List<(bool s, int x, int y)> orientations = [];
        foreach (var swap in (bool[])[true, false])
        {
            foreach (var sx in signs)
            {
                foreach (var sy in signs)
                {
                    orientations.Add((swap, sx, sy));
                }
            }
        }

        Dictionary<int, (int x, int y)> knowns = IsTest
            ? new() { { 1, (11, 20) }, { 2, (10, 22) }, { 3, (12, 20) } }
            : new() { { 1, (47, 30) }, { 2, (29, 59) }, { 3, (56, 35) } };

        foreach (var orientation in orientations)
        {
            var anchor = Orientate(orientation, positions[1]);
            int dx = knowns[1].x - anchor.x;
            int dy = knowns[1].y - anchor.y;
            bool matches = knowns.All(known =>
            {
                var point = Orientate(orientation, positions[known.Key]);
                return (point.x + dx, point.y + dy) == known.Value;
            });
            if (matches)
            {
                var (x, y) = Orientate(orientation, positions[IsTest ? 7 : 2026]);
                return $"{x + dx},{y + dy}";
            }
        }
        return "0,0";
    }

    public override string SolvePart2()
    {
        StopWatch.Start();
        var result = RunPart2();
        StopWatch.Stop();
        return $"Final result Day {Day} part 2: {result} in {Utils.FormatTime(StopWatch.ElapsedTicks)}.";
    }
    #endregion

    [GeneratedRegex(@"\d+")]
    private static partial Regex NumbersRegex();
}
