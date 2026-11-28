using System.Text.RegularExpressions;
using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2018_CSharp.day09;

public partial class Day09 : BaseDay
{
    private readonly int _numOfPlayers;
    private readonly int _lastMarble;

    record Marble(int Value, Marble Next, Marble Prev)
    {
        public int Value = Value;
        public Marble Next = Next;
        public Marble Prev = Prev;
    }

    public Day09(bool isTest = false) : base("09", isTest)
    {
        int[] numbers = [.. NumbersRegex().Matches(Content).Select(m => int.Parse(m.Value))];
        _numOfPlayers = numbers[0];
        _lastMarble = numbers[1];
    }

    #region Part 1
    [Benchmark]
    public int RunPart1()
    {
        int currentMarble = 0;
        int insertIdx = 1;
        int[] scores = new int[_numOfPlayers];
        List<int> marbles = [currentMarble];

        // Console.WriteLine($"[-] {string.Join(" ", marbles.Select(m => $"{m,2}"))}");
        while (currentMarble < _lastMarble)
        {
            for (int elf = 0; elf < _numOfPlayers; elf++)
            {
                if (currentMarble == _lastMarble)
                    break;

                currentMarble++;
                if (currentMarble % 23 == 0)
                {
                    scores[elf] += currentMarble;
                    int removeIdx = ((insertIdx - 7) + marbles.Count) % marbles.Count;
                    scores[elf] += marbles[removeIdx];
                    marbles.RemoveAt(removeIdx);
                    insertIdx = removeIdx;
                }
                else
                {
                    insertIdx = (insertIdx + 2) % marbles.Count;
                    if (insertIdx == 0)
                        insertIdx = marbles.Count;

                    marbles.Insert(insertIdx, currentMarble);
                }
                // Console.WriteLine($"[{elf + 1}] {string.Join(" ", marbles.Select(m => $"{m,2}"))}");
            }
        }
        return scores.Max();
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
        int marbleCount = 0;
        long[] scores = new long[_numOfPlayers];
        // List<int> marbles = [currentMarble];

        Marble currentMarble = new(marbleCount, null, null);
        currentMarble.Next = currentMarble;
        currentMarble.Prev = currentMarble;

        int limit = _lastMarble * 100;
        while (marbleCount < limit)
        {
            for (int elf = 0; elf < _numOfPlayers; elf++)
            {
                if (marbleCount == limit)
                    break;

                marbleCount++;
                if (marbleCount % 23 == 0)
                {
                    scores[elf] += marbleCount;
                    Marble tmpMarble = currentMarble;
                    for (int i = 0; i < 7; i++)
                    {
                        tmpMarble = tmpMarble.Prev;
                    }
                    scores[elf] += tmpMarble.Value;
                    tmpMarble.Next.Prev = tmpMarble.Prev;
                    tmpMarble.Prev.Next = tmpMarble.Next;
                    currentMarble = tmpMarble.Next;
                }
                else
                {
                    Marble newMarble = new(
                        marbleCount,
                        currentMarble.Next.Next,
                        currentMarble.Next
                    );
                    currentMarble.Next.Next.Prev = newMarble;
                    currentMarble.Next.Next = newMarble;
                    currentMarble = newMarble;
                }
            }
        }
        return scores.Max();
    }

    public override string SolvePart2()
    {
        StopWatch.Start();
        var result = RunPart2();
        StopWatch.Stop();
        return $"Final result Day {Day} part 2: {result} in {Utils.FormatTime(StopWatch.ElapsedTicks)}.";
    }
    #endregion

    [GeneratedRegex(@"\d+")]
    private static partial Regex NumbersRegex();
}
