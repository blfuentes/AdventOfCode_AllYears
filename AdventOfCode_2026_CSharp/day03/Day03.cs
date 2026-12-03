using System.Data;
using BenchmarkDotNet.Attributes;

namespace AdventOfCode_2026_CSharp.day03;

public class Day03(bool isTest = false) : BaseDay("03", isTest)
{
    #region Part 1
    [Benchmark]
    public int RunPart1()
    {
        var lines = File.ReadAllLines(InputPath);
        int numOfSquares = 0;
        (int maxRow, int maxCol) = (lines.Length - 1, lines[0].Length - 1);

        for (int row = 0; row < lines.Length; row++)
        {
            for (int col = 0; col < lines[row].Length; col++)
            {
                if (lines[row][col] == '#')
                {
                    foreach (var d in Enumerable.Range(1, lines.Length - row))
                    {
                        if (
                            (row + d) <= maxRow && (col + d) <= maxCol &&
                            lines[row][col + d] == '#' &&
                            lines[row + d][col + d] == '#' &&
                            lines[row + d][col] == '#'
                        )
                        {
                            numOfSquares++;
                        }
                    }
                }
            }
        }
        return numOfSquares;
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
        HashSet<(int Row, int Col)> trees = [];
        var lines = File.ReadAllLines(InputPath);
        for (int row = 0; row < lines.Length; row++)
        {
            for (int col = 0; col < lines[0].Length; col++)
            {
                if (lines[row][col] == '#')
                    _ = trees.Add((row, col));
            }
        }

        int numOfSquares = 0;
        (int row, int col)[] sorted = [.. trees.OrderBy(t => t.Row).ThenBy(t => t.Col)];
        for (int i = 0; i < sorted.Length - 1; i++)
        {
            // point 1
            (int row, int col) tree1 = sorted[i];

            for (int j = i + 1; j < sorted.Length - 1; j++)
            {
                // point 2
                (int row, int col) tree2 = sorted[j];

                (int dr, int dc) = (tree2.row - tree1.row, tree2.col - tree1.col);
                if (dc > 0)
                {
                    // point 3
                    (int row, int col) tree3 = (tree2.row + dc, tree2.col - dr);
                    // point 4
                    var tree4 = (tree1.row + dc, tree3.col - dc);
                    if (
                        trees.Contains(tree1) &&
                        trees.Contains(tree2) &&
                        trees.Contains(tree3) &&
                        trees.Contains(tree4)
                    )
                    {
                        numOfSquares++;
                    }
                }


            }
        }

        return numOfSquares;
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
