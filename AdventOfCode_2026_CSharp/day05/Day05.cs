using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2026_CSharp.day05;

public class Day05 : BaseDay
{
    public readonly union Button(AButton, MulButton, DivButton, ReplaceButton, OctButton, BkspButton);

    struct AButton { public int Value; }
    struct MulButton { public int Value; }
    struct DivButton { public int Value; }
    struct ReplaceButton { public int Val1; public int Val2; }

    struct OctButton;
    struct BkspButton;

    public readonly Button[] _microwave;

    public Day05(bool isTest = false) : base("05", isTest)
    {
        var buttons = Content.Split(" ");
        _microwave = new Button[buttons.Length];
        for (int i = 0; i < buttons.Length; i++)
        {
            Button newButton = buttons[i] switch
            {
                var b when b.Contains("oct") => new OctButton(),
                var b when b.Contains("bksp") => new BkspButton(),
                var b when b[1] == '*' => new MulButton() { Value = b[2] - '0' },
                var b when b[1] == '/' => new DivButton() { Value = b[2] - '0' },
                var b when b[2] == '-' => new ReplaceButton() { Val1 = b[1] - '0', Val2 = b[4] - '0' },
                var b => new AButton() { Value = b[1] - '0' }

            };
            _microwave[i] = newButton;
        }
    }

    static int Replace(int value, int val1, int val2)
    {
        if (value == 0)
            return val1 == 0 ? val2 : 0;

        int replaced = 0;
        Stack<int> values = [];
        while (value > 0)
        {
            int digit = value % 10;
            value /= 10;
            if (digit == val1)
                digit = val2;
            values.Push(digit);
        }
        while (values.TryPop(out var v))
        {
            replaced = replaced * 10 + v;
        }

        return replaced;
    }

    static int AsOctal(int value)
    {
        int octalValue = 0;
        Stack<int> values = [];
        while (value > 0)
        {
            int digit = value % 8;
            value /= 8;
            values.Push(digit);
        }
        while (values.TryPop(out var v))
        {
            octalValue = octalValue * 10 + v;
        }
        return octalValue;
    }

    static int Execute(Button button, int state)
    {
        if (button is AButton b)
        {
            return state == 0 ? b.Value : state * 10 + b.Value;
        }
        if (button is MulButton bb)
        {
            return state * bb.Value; ;
        }
        if (button is DivButton bbb)
        {
            return state / bbb.Value;
        }
        if (button is ReplaceButton bbbb)
        {
            return Replace(state, bbbb.Val1, bbbb.Val2);
        }
        if (button is OctButton)
        {
            return AsOctal(state);
        }
        if (button is BkspButton)
        {
            return state / 10;
        }
        return 0;
    }

    #region Part 1
    [Benchmark]
    public int RunPart1()
    {
        HashSet<int> values = [];
        List<int> currentValues = [0];
        int pushes = 3;
        while (pushes-- > 0)
        {
            List<int> newValues = [];
            foreach (var button in _microwave)
            {
                foreach (var value in currentValues)
                {
                    var v = Execute(button, value);
                    newValues.Add(v);
                    values.Add(v);
                }
            }
            currentValues = [.. newValues];
        }

        return values.Sum();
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
        HashSet<int> values = [0];
        List<int> currentValues = [0];
        while (currentValues.Count > 0)
        {
            List<int> newValues = [];
            foreach (var button in _microwave)
            {
                foreach (var value in currentValues)
                {
                    var v = Execute(button, value);
                    if (v < 10_000 && values.Add(v))
                    {
                        newValues.Add(v);
                    }
                }
            }
            currentValues = newValues;
        }

        return values.Sum();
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
