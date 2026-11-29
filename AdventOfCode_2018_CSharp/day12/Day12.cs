using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2018_CSharp.day12;

public class Day12 : BaseDay
{
    private readonly string _state;
    private readonly List<(string Pattern, char Value)> _rules;

    public static IEnumerable<int> AllIndexesOf(string str, string value)
    {
        ArgumentNullException.ThrowIfNull(str);
        ArgumentNullException.ThrowIfNull(value);

        for (int index = 0; index <= str.Length - value.Length; index++)
        {
            if (str.AsSpan(index, value.Length).SequenceEqual(value))
                yield return index;
        }
    }

    public Day12(bool isTest = false) : base("12", isTest)
    {
        var lines = File.ReadAllLines(InputPath);
        _rules = [with(lines[2..].Length)];
        _state = lines[0].Split(": ")[1];
        foreach (var line in lines[2..])
        {
            _rules.Add((line[..5], line[9]));
        }
    }

    void Generation()
    {
        Dictionary<int, char> replacements = [];

        for (int idx = 0; idx < _state.Length; idx++)
        {
            string tocheck = "";
            if (idx < 2)
            {
                tocheck = (new string('.', 2 - idx)) + _state[idx..(idx + (5 - idx))];
            }
            else if (idx >= _state.Length - 2)
            {
                tocheck = _state[(idx - 2)..(idx + 2)];
            }
            else
            {
                tocheck = _state[(idx - 2)..(idx + 2)];
            }


        }
    }

    #region Part 1
    [Benchmark]
    public int RunPart1()
    {
        int generations = 0;
        Console.WriteLine($"{generations,2}: {string.Join("", _state)}");
        while (++generations <= 20)
        {
            Generation();
            Console.WriteLine($"{generations,2}: {string.Join("", _state)}");
        }

        return _state.Count(s => s == '#');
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
