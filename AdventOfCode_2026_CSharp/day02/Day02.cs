using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2026_CSharp.day02;

public class Day02(bool isTest = false) : BaseDay("02", isTest)
{
    private readonly string _colorPattern = "roygbv";
    private readonly string _priorityPattern = "rvbgyo";

    #region Part 1
    [Benchmark]
    public int RunPart1()
    {
        int traveling = 0;
        int currentIdx = 0;
        foreach (var i in Content)
        {
            var index = _colorPattern.IndexOf(i);
            traveling += (index == currentIdx) ?
                _colorPattern.Length :
                (index - currentIdx + _colorPattern.Length) % _colorPattern.Length;
            currentIdx = index;
        }
        return traveling;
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
        int traveling = 0;
        int currentIdx = 0;
        foreach (var i in Content.OrderBy(_priorityPattern.IndexOf))
        {
            var index = _colorPattern.IndexOf(i);
            traveling += (index == currentIdx) ?
                _colorPattern.Length :
                (index - currentIdx + _colorPattern.Length) % _colorPattern.Length;
            currentIdx = index;
        }
        return traveling;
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
