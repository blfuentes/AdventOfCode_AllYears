using System.Data;
using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2018_CSharp.day12;

public class Day12 : BaseDay
{
    private readonly Dictionary<long, char> _state;
    private readonly Dictionary<string, char> _rules;

    public Day12(bool isTest = false) : base("12", isTest)
    {
        var lines = File.ReadAllLines(InputPath);
        _rules = [with(lines[2..].Length)];
        _state = [];

        var stateline = lines[0].Split(": ")[1];
        for (int i = 0; i < stateline.Length; i++)
        {
            _state.Add(i, stateline[i]);
        }
        foreach (var line in lines[2..])
        {
            _rules.Add(line[..5], line[9]);
        }

        if (_rules.TryGetValue(".....", out var emptyResult) && emptyResult == '#')
        {
            throw new InvalidOperationException("The empty pattern cannot produce infinitely many plants.");
        }
    }

    string BuildSection(long middle)
    {
        char[] section = new char[5];
        int sIdx = 0;
        for (long idx = middle - 2; idx <= middle + 2; idx++)
        {
            if (_state.TryGetValue(idx, out char v))
            {
                section[sIdx] = v;
            }
            else
            {
                section[sIdx] = '.';
            }
            sIdx++;
        }

        return new string(section);
    }

    void Generation()
    {
        Dictionary<long, char> replacements = [];

        var plants = _state.Where(s => s.Value == '#').Select(s => s.Key).ToArray();
        if (plants.Length == 0)
        {
            _state.Clear();
            return;
        }

        var startIdx = plants.Min() - 2;
        var endIdx = plants.Max() + 2;
        for (long idx = startIdx; idx <= endIdx; idx++)
        {
            string tocheck = BuildSection(idx);
            if (_rules.TryGetValue(tocheck, out char v) && v == '#')
            {
                replacements.Add(idx, v);
            }
        }

        _state.Clear();
        foreach (var kvp in replacements)
        {
            _state.Add(kvp.Key, kvp.Value);
        }
    }

    #region Part 1
    [Benchmark]
    public int RunPart1()
    {
        int generations = 0;
        while (++generations <= 20)
            Generation();

        return checked((int)_state.Sum(s =>
        {
            if (s.Value == '#')
            {
                return s.Key;
            }
            else
            {
                return 0;
            }
        }));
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
    public long RunPart2()
    {
        const long targetGeneration = 50_000_000_000;
        long generations = 0;
        var seen = new Dictionary<string, (long Generation, long Leftmost)>();

        while (generations < targetGeneration)
        {
            var plants = _state.Where(s => s.Value == '#').Select(s => s.Key).Order().ToArray();
            if (plants.Length == 0)
            {
                return 0;
            }

            var leftmost = plants[0];
            var shape = string.Join(",", plants.Select(p => p - leftmost));
            if (seen.TryGetValue(shape, out var previous))
            {
                var cycleLength = generations - previous.Generation;
                var cycles = (targetGeneration - generations) / cycleLength;
                if (cycles > 0)
                {
                    var shift = cycles * (leftmost - previous.Leftmost);
                    _state.Clear();
                    foreach (var plant in plants)
                    {
                        _state.Add(plant + shift, '#');
                    }
                    generations += cycles * cycleLength;
                    continue;
                }
            }
            else
            {
                seen.Add(shape, (generations, leftmost));
            }

            Generation();
            generations++;
        }

        return _state.Where(s => s.Value == '#').Sum(s => s.Key);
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
