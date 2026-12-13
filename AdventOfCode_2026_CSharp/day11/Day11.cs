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
                (OpType.Add, Int64.Parse(parts[4])) :
                (OpType.Diff, Int64.Parse(parts[2]));
            (CondType cond, long condValue) = parts.Length == 5 ?
                (CondType.None, 0) :
                (parts[7] == "<" ? (CondType.LessThan, Int64.Parse(parts[8])) : (CondType.GreaterThan, Int64.Parse(parts[8])));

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
