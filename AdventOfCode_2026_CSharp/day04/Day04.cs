using BenchmarkDotNet.Attributes;
using Dia2Lib;

namespace AdventOfCode_2026_CSharp.day04;

public class Day04(bool isTest = false) : BaseDay("04", isTest)
{
    static int MinimunRequired(ReadOnlySpan<char> input)
    {
        bool found = false;
        int min = 1;
        while (!found)
        {
            char[] toCheck = new char[input.Length];
            for (int i = 0; i < input.Length; i++)
            {
                found = true;
                (int idx, int c) = (i % min, input[i]);
                if (c != '?')
                {
                    if (toCheck[idx] == '\0')
                    {
                        toCheck[idx] = input[i];
                    }
                    else if (c != toCheck[idx])
                    {
                        found = false;
                        break;
                    }
                }
            }
            if (!found)
                min++;
        }

        return min;
    }

    #region Part 1
    [Benchmark]
    public int RunPart1()
    {
        int result = 0;
        foreach (var line in Content.AsSpan().EnumerateLines())
            result += MinimunRequired(line);

        return result;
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
        return MinimunRequired(Content.ReplaceLineEndings(""));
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
