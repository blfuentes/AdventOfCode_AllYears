using System.Text.RegularExpressions;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Mathematics;

namespace AdventOfCode_2018_CSharp.day10;

public partial class Day10 : BaseDay
{
    record Point((int X, int Y) Pos, (int X, int Y) Vel)
    {
        public (int X, int Y) Pos = Pos;
        public (int X, int Y) Vel = Vel;
        public void Update()
        {
            this.Pos.X += Vel.X;
            this.Pos.Y += Vel.Y;
        }
        public void Revert()
        {
            this.Pos.X -= Vel.X;
            this.Pos.Y -= Vel.Y;
        }
    }
    private readonly Point[] _points;

    public Day10(bool isTest = false) : base("10", isTest)
    {
        var lines = File.ReadAllLines(InputPath);
        _points = new Point[lines.Length];

        for (int i = 0; i < lines.Length; i++)
        {
            int[] numbers = [.. NumbersRegex().Matches(lines[i]).Select(m => int.Parse(m.Value))];
            _points[i] = new Point((numbers[0], numbers[1]), (numbers[2], numbers[3]));
        }
    }

    void PrintMessage()
    {
        int minX = _points.Min(p => p.Pos.X);
        int maxX = _points.Max(p => p.Pos.X);
        int minY = _points.Min(p => p.Pos.Y);
        int maxY = _points.Max(p => p.Pos.Y);

        var positions = _points.Select(p => p.Pos).ToHashSet();

        if (Math.Abs(maxX - minX) < 200 && Math.Abs(maxY - minY) < 200)
        {
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                    Console.Write(positions.Contains((x, y)) ? '#' : '.');

                Console.WriteLine();
            }
        }
    }

    #region Part 1
    [Benchmark]
    public int RunPart1()
    {
        int minX = _points.Min(p => p.Pos.X);
        int maxX = _points.Max(p => p.Pos.X);
        int minY = _points.Min(p => p.Pos.Y);
        int maxY = _points.Max(p => p.Pos.Y);

        int separation = Math.Abs(maxX - minX) + Math.Abs(maxY - minY);
        int newSeparation = separation;
        do
        {
            separation = newSeparation;
            foreach (var point in _points)
                point.Update();
            minX = _points.Min(p => p.Pos.X);
            maxX = _points.Max(p => p.Pos.X);
            minY = _points.Min(p => p.Pos.Y);
            maxY = _points.Max(p => p.Pos.Y);
            newSeparation = Math.Abs(maxX - minX) + Math.Abs(maxY - minY);
        } while (newSeparation < separation);
        foreach (var point in _points)
            point.Revert();
        PrintMessage();

        return 0;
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
        int minX = _points.Min(p => p.Pos.X);
        int maxX = _points.Max(p => p.Pos.X);
        int minY = _points.Min(p => p.Pos.Y);
        int maxY = _points.Max(p => p.Pos.Y);

        int separation = Math.Abs(maxX - minX) + Math.Abs(maxY - minY);
        int newSeparation = separation;
        int seconds = 0;
        do
        {
            seconds++;
            separation = newSeparation;
            foreach (var point in _points)
                point.Update();
            minX = _points.Min(p => p.Pos.X);
            maxX = _points.Max(p => p.Pos.X);
            minY = _points.Min(p => p.Pos.Y);
            maxY = _points.Max(p => p.Pos.Y);
            newSeparation = Math.Abs(maxX - minX) + Math.Abs(maxY - minY);
        } while (newSeparation < separation);

        return seconds - 1;
    }

    public override string SolvePart2()
    {
        StopWatch.Start();
        var result = RunPart2();
        StopWatch.Stop();
        return $"Final result Day {Day} part 2: {result} in {Utils.FormatTime(StopWatch.ElapsedTicks)}.";
    }
    #endregion

    [GeneratedRegex(@"-?\d+")]
    private static partial Regex NumbersRegex();
}
