using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2026_CSharp.day11;

public class Day11 : BaseDay
{
    enum OpType
    {
        Add,
        Diff
    }

    enum CondType
    {
        None,
        LessThan,
        GreaterThan
    }

    struct Instruction(long Value, OpType Op, CondType Cond, long CondValue = 0L)
    {
        public long Value = Value;
        public OpType Op = Op;
        public CondType Cond = Cond;
        public long CondValue = CondValue;
    }

    static long Sum(long Acc, long Value) => Acc + Value;
    static long Diff(long Value, long Acc) => Value - Acc;
    static bool LessThan(long Acc, long Value) => Acc < Value;
    static bool GreaterThan(long Acc, long Value) => Acc > Value;

    private readonly List<Instruction> _instructions;

    public Day11(bool isTest = false) : base("11", isTest)
    {
        _instructions = [];
        foreach (var line in Content.EnumerateLines())
        {
            var parts = line.ToString().Split(" ");
            // long value = Int64.Parse(parts[2]);
            (var o, long value) = parts[3] == "+" ?
                (OpType.Add, long.Parse(parts[4])) :
                (OpType.Diff, long.Parse(parts[2]));
            (CondType cond, long condValue) = parts.Length == 5 ?
                (CondType.None, 0) :
                (parts[7] == "<" ? (CondType.LessThan, long.Parse(parts[8])) : (CondType.GreaterThan, long.Parse(parts[8])));

            Instruction ins = new(value, o, cond, condValue);
            _instructions.Add(ins);
        }
    }

    static long Apply(Instruction ins, long Acc)
    {
        return ins.Op switch
        {
            OpType.Add => Acc + ins.Value,
            OpType.Diff => ins.Value - Acc
        };
    }

    static long Execute(Instruction ins, long Acc)
    {
        long result = Acc;
        switch (ins.Cond)
        {
            case CondType.None:
                result = Apply(ins, Acc);
                break;
            case CondType.GreaterThan:
                if (GreaterThan(Acc, ins.CondValue))
                    result = Apply(ins, Acc);
                break;
            case CondType.LessThan:
                if (LessThan(Acc, ins.CondValue))
                    result = Apply(ins, Acc);
                break;
        }

        return result;
    }

    #region Part 1
    [Benchmark]
    public long RunPart1()
    {
        long acc = 2026L;
        foreach (var ins in _instructions)
            acc = Execute(ins, acc);
        return acc;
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
    struct Range(long From, long To)
    {
        public long From = From;
        public long To = To;
    }

    static Range ReverseExecute(Instruction ins, Range range)
    {
        (long prevLowAcc, long prevHighAcc) = ins.Op switch
        {
            OpType.Add => (range.From - ins.Value, range.To - ins.Value),
            OpType.Diff => (ins.Value - range.To, ins.Value - range.From)
        };

        return new Range(prevLowAcc, prevHighAcc);
    }

    [Benchmark]
    public long RunPart2()
    {
        long targetValue = 2026L;
        HashSet<long> rangeValues = [];

        List<Range> ranges = [new(targetValue, targetValue)];

        _instructions.Reverse();
        foreach (var ins in _instructions)
        {
            List<Range> nextRanges = [];
            foreach (var targetRange in ranges)
            {
                switch (ins.Cond)
                {
                    case CondType.None:
                        Range newRange = ReverseExecute(ins, targetRange);
                        nextRanges.Add(newRange);
                        break;
                    case CondType.LessThan:
                        long maxValue = ins.CondValue;
                        // if false...
                        Range skippedLess = new(Math.Max(targetRange.From, maxValue), targetRange.To);

                        // if true...
                        Range newLessRange = ReverseExecute(ins, targetRange);
                        newLessRange.To = Math.Min(newLessRange.To, maxValue - 1L);

                        if (skippedLess.From <= skippedLess.To)
                            nextRanges.Add(skippedLess);

                        if (newLessRange.From <= newLessRange.To)
                            nextRanges.Add(newLessRange);

                        break;
                    case CondType.GreaterThan:
                        long minValue = ins.CondValue;
                        // if false...
                        Range skippedGreater = new(targetRange.From, Math.Min(targetRange.To, minValue));
                        // if true...
                        Range newGreaterRange = ReverseExecute(ins, targetRange);
                        newGreaterRange.From = Math.Max(newGreaterRange.From, minValue + 1L);

                        if (skippedGreater.From <= skippedGreater.To)
                            nextRanges.Add(skippedGreater);

                        if (newGreaterRange.From <= newGreaterRange.To)
                            nextRanges.Add(newGreaterRange);
                        break;
                }
            }

            // merge overlapped ranges
            List<Range> merged = [];
            Range[] sorted = [.. nextRanges.OrderBy(r => r.From)];
            Range currentRange = new();
            bool isnew = true;
            foreach (var r in sorted)
            {
                if (isnew)
                {
                    currentRange = r;
                    isnew = false;
                }
                else
                {
                    if (r.From <= currentRange.To + 1)
                    {
                        currentRange.To = Math.Max(currentRange.To, r.To);
                    }
                    else
                    {
                        merged.Add(currentRange);
                        currentRange = r;
                    }
                }
            }
            if (nextRanges.Count > 0)
                merged.Add(currentRange);
            ranges = merged;
        }

        return ranges.Sum(r => 1L + (r.To - r.From));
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
