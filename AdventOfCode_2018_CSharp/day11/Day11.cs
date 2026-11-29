using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2018_CSharp.day11;

public class Day11 : BaseDay
{
    private const int MaxX = 300;
    private const int MaxY = 300;

    private readonly int _serialNumber;

    private readonly Dictionary<(int X, int Y), int> _powerLevels = [];
    private readonly Dictionary<(int X, int Y), int> _sectionValues = [];

    int PowerLevel((int X, int Y) cell)
    {
        // Rack ID
        int rackId = cell.X + 10;
        // 
        int powerLevel = rackId * cell.Y;
        powerLevel += _serialNumber;
        powerLevel *= rackId;

        powerLevel = (powerLevel / 100) % 10;//GetHundreds(powerLevel);
        powerLevel -= 5;

        return powerLevel;
    }

    public Day11(bool isTest = false) : base("11", isTest)
    {
        _serialNumber = int.Parse(Content);
    }

    #region Part 1
    [Benchmark]
    public string RunPart1()
    {
        for (int x = 1; x <= MaxX; x++)
        {
            for (int y = 1; y <= MaxY; y++)
            {
                int value = 0;
                for (int rx = x - 1; rx <= x + 1; rx++)
                {
                    for (int ry = y - 1; ry <= y + 1; ry++)
                    {
                        if (rx > 0 && ry > 0)
                        {
                            if (!_powerLevels.TryGetValue((rx, ry), out int pl))
                            {
                                pl = PowerLevel((rx, ry));
                                _powerLevels.Add((rx, ry), pl);
                            }
                            value += pl;
                        }
                    }
                }
                _sectionValues.Add((x, y), value);
            }
        }
        var max = _sectionValues.MaxBy(s => s.Value);

        return $"{max.Key.X - 1},{max.Key.Y - 1}";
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
        int[,] sums = new int[MaxX + 1, MaxY + 1];
        for (int x = 1; x <= MaxX; x++)
        {
            for (int y = 1; y <= MaxY; y++)
            {
                sums[x, y] = PowerLevel((x, y))
                    + sums[x - 1, y] + sums[x, y - 1] - sums[x - 1, y - 1];
            }
        }

        int maxValue = int.MinValue;
        (int X, int Y, int Size) maxSoFar = (1, 1, 1);
        for (int x = 1; x <= MaxX; x++)
        {
            for (int y = 1; y <= MaxY; y++)
            {
                int availableSize = Math.Min(MaxX - x + 1, MaxY - y + 1);
                for (int size = 1; size <= availableSize; size++)
                {
                    int right = x + size - 1;
                    int bottom = y + size - 1;
                    int value = sums[right, bottom] - sums[x - 1, bottom]
                        - sums[right, y - 1] + sums[x - 1, y - 1];
                    if (value > maxValue)
                    {
                        maxValue = value;
                        maxSoFar = (x, y, size);
                    }
                }
            }
        }

        return $"{maxSoFar.X},{maxSoFar.Y},{maxSoFar.Size}";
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
