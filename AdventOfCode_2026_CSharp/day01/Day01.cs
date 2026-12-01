using System.Windows.Markup;
using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2026_CSharp.day01;

public class Day01(bool isTest = false) : BaseDay("01", isTest)
{
    #region Part 1
    [Benchmark]
    public int RunPart1()
    {
        return File.ReadAllLines(InputPath)
            .CountBy(l => l)
            .OrderBy(g => g.Value)
            .TakeLast(3)
            .Select(a => int.Parse(a.Key))
            .Aggregate((a, b) => a * b);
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
        return File.ReadAllLines(InputPath)
            .CountBy(l => l)
            .OrderBy(g => g.Value)
            .Take(3)
            .Select(a => int.Parse(a.Key))
            .Aggregate((a, b) => a * b);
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
