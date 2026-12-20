using BenchmarkDotNet.Attributes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AdventOfCode_2018_CSharp.day13;

public class Day13 : BaseDay
{
    private readonly char[][] _map;

    private readonly Dictionary<(int Row, int Col), Cart> _carts;

    class Cart((int, int) Pos, (int, int) Dir, int TurnState)
    {
        public (int Row, int Col) Pos = Pos;
        public (int Dr, int Dc) Dir = Dir;
        public int TurnState = TurnState;
    }

    public Day13(bool isTest = false) : base("13", isTest)
    {
        var lines = File.ReadAllLines(InputPath);

        (int rowlength, int collength) = (lines.Length, lines[0].Length);
        _map = new char[rowlength][];
        _carts = [];

        foreach ((string line, int r) in lines.Select((l, i) => (l, i)))
        {
            _map[r] = new char[collength];
            foreach ((char s, int c) in line.Select((c, i) => (c, i)))
            {
                _map[r][c] =
                    (s == '>' || s == '<') ? '-' :
                    ((s == '^' || s == 'v') ? '|' : s);
                var dir = s switch
                {
                    '>' => (0, 1),
                    '<' => (0, -1),
                    'v' => (1, 0),
                    '^' => (-1, 0),
                    _ => (0, 0)
                };
                if (dir != (0, 0))
                {
                    _carts.Add((r, c), new((r, c), dir, 0));
                }
            }
        }
    }

    static (int, int) NextTurn((int, int) dir, int turn)
    {
        return dir switch
        {
            (0, 1) => (turn % 3) switch
            {
                0 => (-1, 0),
                1 => dir,
                2 => (1, 0),
            },
            (0, -1) => (turn % 3) switch
            {
                0 => (1, 0),
                1 => dir,
                2 => (-1, 0),
            },
            (1, 0) => (turn % 3) switch
            {
                0 => (0, 1),
                1 => dir,
                2 => (0, -1),
            },
            (-1, 0) => (turn % 3) switch
            {
                0 => (0, -1),
                1 => dir,
                2 => (0, 1),
            },
            _ => (0, 0),
        };
    }

    void Move(Cart cart)
    {
        char m = _map[cart.Pos.Row][cart.Pos.Col];
        if (m == '/')
        {
            switch (cart.Dir)
            {
                case (0, 1):
                    cart.Dir = (-1, 0);
                    break;
                case (0, -1):
                    cart.Dir = (1, 0);
                    break;
                case (1, 0):
                    cart.Dir = (0, -1);
                    break;
                case (-1, 0):
                    cart.Dir = (0, 1);
                    break;
            }
        }
        else if (m == '\\')
        {
            switch (cart.Dir)
            {
                case (0, 1):
                    cart.Dir = (1, 0);
                    break;
                case (0, -1):
                    cart.Dir = (-1, 0);
                    break;
                case (1, 0):
                    cart.Dir = (0, 1);
                    break;
                case (-1, 0):
                    cart.Dir = (0, -1);
                    break;
            }
        }
        else if (m == '+')
        {
            cart.Dir = NextTurn(cart.Dir, cart.TurnState++);
        }

        cart.Pos = (cart.Pos.Row + cart.Dir.Dr, cart.Pos.Col + cart.Dir.Dc);
    }

    static char SymbolOfDir((int, int) dir)
    {
        return dir switch
        {
            (0, 1) => '>',
            (0, -1) => '<',
            (1, 0) => 'v',
            (-1, 0) => '^'
        };
    }

    void PrintMap()
    {
        for (int r = 0; r < _map.GetLength(0); r++)
        {
            for (int c = 0; c < _map[0].GetLength(0); c++)
            {
                char s;
                if (_carts.TryGetValue((r, c), out var cart))
                {
                    s = SymbolOfDir(cart.Dir);
                }
                else
                {
                    s = _map[r][c];
                }
                Console.Write(s);
            }
            Console.WriteLine();
        }
    }

    #region Part 1
    [Benchmark]
    public string RunPart1()
    {
        string position = "";
        bool crashed = false;
        while (!crashed)
        {
            Dictionary<(int Row, int Col), Cart> newCarts = [with(_carts)];
            foreach (var cart in newCarts.OrderBy(kvp => kvp.Key.Row))
            {
                Move(cart.Value);
                if (_carts.ContainsKey(cart.Value.Pos))
                {
                    position = $"{cart.Value.Pos.Col},{cart.Value.Pos.Row}";
                    crashed = true;
                }
                if (!crashed)
                    _carts.Add(cart.Value.Pos, cart.Value);
                _carts.Remove(cart.Key);

                if (crashed) break;
            }
        }
        return position;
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
        string position = "";
        while (_carts.Count > 1)
        {
            Dictionary<(int Row, int Col), Cart> newCarts = [with(_carts)];
            foreach (var cart in newCarts.OrderBy(kvp => kvp.Key.Row).ThenBy(kvp => kvp.Key.Col))
            {
                if (!_carts.ContainsKey(cart.Key)) continue;
                Move(cart.Value);
                if (!_carts.ContainsKey(cart.Value.Pos))
                {
                    _carts.Add(cart.Value.Pos, cart.Value);
                }
                else
                {
                    _carts.Remove(cart.Value.Pos);
                }
                _carts.Remove(cart.Key);
            }
        }
        position = $"{_carts.First().Value.Pos.Col},{_carts.First().Value.Pos.Row}";
        return position;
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
