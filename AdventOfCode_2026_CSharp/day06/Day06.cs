using System.Text.RegularExpressions;
using BenchmarkDotNet.Attributes;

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

    int DistancesFrom(int start)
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

    #region Part 1
    [Benchmark]
    public int RunPart1()
    {
        var distances =
            _connections.Keys
            .Select(k => (k, distance: DistancesFrom(k)));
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

    [GeneratedRegex(@"\d+")]
    private static partial Regex NumbersRegex();
}
