using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2026_CSharp.day10;

public class Day10 : BaseDay
{
    record Lake(
        HashSet<(int Row, int Col)> Robots,
        HashSet<(int Row, int Col)> Shelters,
        HashSet<(int Row, int Col)> Crystals);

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
            HashSet<(int, int)> robots = [];
            HashSet<(int, int)> shelters = [];
            HashSet<(int, int)> crystals = [];

            foreach (var line in section.EnumerateLines())
            {
                int col = 0;
                foreach (var c in line)
                {
                    switch (c)
                    {
                        case '#':
                            crystals.Add((row, col));
                            break;
                        case '@':
                            robots.Add((row, col));
                            break;
                        case 'S':
                            shelters.Add((row, col));
                            break;
                    }
                    col++;
                }
                row++;
            }

            _lakes[lakeIdx++] = new(robots, shelters, crystals);
        }
    }

    #region Part 1

    List<(int dr, int dc)> _neighbours = [(0, -1), (0, 1), (-1, 0), (1, 0)];

    long FindPath(Lake lake, (int Row, int Col) start)
    {
        Queue<((int r, int c), long d)> queue = [];
        HashSet<(int r, int c)> visited = [];

        queue.Enqueue((start, 0L));
        visited.Add(start);
        while (queue.TryDequeue(out ((int r, int c) p, long d) current))
        {
            if (lake.Shelters.Contains(current.p))
            {
                return current.d;
            }
            else
            {
                foreach ((int dr, int dc) in _neighbours)
                {
                    var p = (current.p.r + dr, current.p.c + dc);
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
