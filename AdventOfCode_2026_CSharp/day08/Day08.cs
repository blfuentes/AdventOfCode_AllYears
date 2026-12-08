using BenchmarkDotNet.Attributes;
using Perfolizer.Mathematics.Distributions.ContinuousDistributions;

namespace AdventOfCode_2026_CSharp.day08;

public class Day08 : BaseDay
{
    private readonly string _seed;
    private readonly long _start;
    private readonly int _length;

    public Day08(bool isTest = false) : base("08", isTest)
    {
        var lines = File.ReadAllLines(InputPath);
        _seed = lines[0].Split(": ")[1];
        (_start, _length) = (int.Parse(lines[1].Split(": ")[1]), int.Parse(lines[2].Split(": ")[1]));
    }

    static long GrowthAtNth(long n) => n * (n + 1L) / 2L;

    // binary search
    char CharacterAt(long index)
    {
        while (index >= _seed.Length)
        {
            (long low, long high) = (1, 1);
            while (_seed.Length + GrowthAtNth(high) <= index)
                high *= 2;
            while (low < high)
            {
                long mid = low + (high - low) / 2;
                if (_seed.Length + GrowthAtNth(mid) > index)
                    high = mid;
                else
                    low = mid + 1;
            }

            long step = low;
            long lengthBefore = _seed.Length + GrowthAtNth(step - 1);
            long offset = index - lengthBefore;

            index = 2 * step - 2 - offset;
        }
        return _seed[(int)index];
    }

    #region Part 1
    [Benchmark]
    public string RunPart1()
    {
        // long n = 1L;
        // long increment;
        // long currentLength = _seed.Length;
        // while (currentLength < _start + _length)
        // {
        //     increment = GrowthAtNth(n);
        //     currentLength = _seed.Length + increment;
        //     Console.WriteLine($"At n:{n,2} - increment: {increment,3} - total length:{currentLength,3}");
        //     n++;
        // }


        char[] result = new char[_length];
        for (int i = 0; i < _length; i++)
        {
            result[i] = CharacterAt(_start - 1 + i);
        }

        return new string(result);
        // we found n, when the string length is enough to handle the password length

        // at n = 1 - length: 6
        // pos 0 -> 0

        // at n = 2 - length: 8
        // pos 0 -> 2
        // pos 1 -> 1

        // at n = 3 - 
        // pos 0 -> 4
        // pos 1 -> 3
        // pos 2 -> 2

        // at n = 4
        // pos 0 -> 2
        // pos 1 -> 0
        // pos 2 -> 4
        // pos 3 -> 3

        // at n = 5
        // pos 0 -> 4
        // pos 1 -> 1
        // pos 2 -> 2
        // pos 3 -> 0
        // pos 4 -> 4

        // at n = 6
        // pos 0 -> 2
        // pos 1 -> 3
        // pos 2 -> 4
        // pos 3 -> 1
        // pos 4 -> 2
        // pos 5 -> 0

        // at n = 7
        // pos 0 -> 0
        // pos 1 -> 2
        // pos 2 -> 2
        // pos 3 -> 3
        // pos 4 -> 4
        // pos 5 -> 1
        // pos 6 -> 2

        // at n = 8
        // pos 0 -> 3
        // pos 1 -> 4
        // pos 2 -> 0
        // pos 3 -> 2
        // pos 4 -> 2
        // pos 5 -> 3
        // pos 6 -> 4
        // pos 7 -> 1

        // at n = 9
        // pos 0 -> 1
        // pos 1 -> 4
        // pos 2 -> 3
        // pos 3 -> 4
        // pos 4 -> 0
        // pos 5 -> 2
        // pos 6 -> 2 
        // pos 7 -> 3
        // pos 8 -> 4

        // at n = 10
        // pos 0 -> 0
        // pos 1 -> 2
        // pos 2 -> 1
        // pos 3 -> 4
        // pos 4 -> 3
        // pos 5 -> 4
        // pos 6 -> 0
        // pos 7 -> 2
        // pos 8 -> 2
        // pos 9 -> 4

        // at n = 11
        // pos 0 -> 2
        // pos 1 -> 4
        // pos 2 -> 0
        // pos 3 -> 2
        // pos 4 -> 1
        // pos 5 -> 4
        // pos 6 -> 3
        // pos 7 -> 4
        // pos 8 -> 0
        // pos 9 -> 2
        // pos 10 -> 2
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
    public string RunPart2()
    {
        char[] result = new char[_length];
        for (int i = 0; i < _length; i++)
        {
            result[i] = CharacterAt(_start - 1 + i + 100_000_000_000_000L);
        }

        return new string(result);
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
