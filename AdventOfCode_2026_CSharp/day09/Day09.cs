using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Disassemblers;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AdventOfCode_2026_CSharp.day09;

public class Day09 : BaseDay
{
    record struct Location(int Row, int Col);

    private readonly int _maxRow;
    private readonly int _maxCol;

    private readonly Dictionary<Location, char> _known;
    private readonly HashSet<Location> _obstructions;
    private readonly HashSet<Location> _damaged;

    private readonly HashSet<char> _possible = ['-', '|', 'F', 'L', '7', 'J'];
    private readonly HashSet<char> _hasRight = ['-', 'F', 'L'];
    private readonly HashSet<char> _hasLeft = ['-', '7', 'J'];
    private readonly HashSet<char> _hasUp = ['|', 'L', 'J'];
    private readonly HashSet<char> _hasDown = ['|', 'F', '7'];

    private readonly HashSet<char> _topBorder = ['-', 'F', '7'];
    private readonly HashSet<char> _bottomBorder = ['-', 'J', 'L'];
    private readonly HashSet<char> _leftBorder = ['|', 'F', 'L'];
    private readonly HashSet<char> _rightBorder = ['|', 'J', '7'];

    public Day09(bool isTest = false) : base("09", isTest)
    {
        var lines = File.ReadAllLines(InputPath);
        _known = [];
        _obstructions = [];
        _damaged = [];

        (_maxRow, _maxCol) = (lines.Length - 1, lines[0].Length - 1);

        foreach (var (line, rIdx) in lines.Select((s, i) => (s, i)))
        {
            foreach (var (c, cIdx) in line.Select((c, i) => (c, i)))
            {
                Location loc = new(rIdx, cIdx);

                switch (c)
                {
                    case '#':
                        _obstructions.Add(loc);
                        break;
                    case '.':
                        _damaged.Add(loc);
                        break;
                    default:
                        _known.Add(loc, c);
                        break;
                }

            }
        }
    }

    void PrintMap(Tracker tracker)
    {
        Location loc;
        for (int i = 0; i <= _maxRow; i++)
        {
            for (int j = 0; j <= _maxCol; j++)
            {
                loc = new(i, j);
                char c = loc switch
                {
                    var _ when tracker.TDamaged.Contains(loc) => '.',
                    var _ when _obstructions.Contains(loc) => '#',
                    _ => tracker.TKnown[loc]
                };
                Console.Write(c);
            }
            Console.WriteLine(Environment.NewLine);
        }
    }

    static long PrintTime(Location pos, char shape)
    {
        long basePrintTime = shape switch
        {
            '|' => 2L,
            '-' => 3L,
            'F' => 5L,
            '7' => 7L,
            'L' => 11L,
            'J' => 13L,
            _ => throw new ArgumentOutOfRangeException(nameof(shape))
        };
        return basePrintTime * (1L + pos.Row + 1000 * pos.Col);
    }

    static long MapValue(Tracker tracker) =>
        tracker.TKnown.Sum(kvp => PrintTime(kvp.Key, kvp.Value));

    HashSet<char> CompatibleOf(char c, (int, int) dir)
    {
        switch (dir)
        {
            case (0, 1): // what I can have right
                return c switch
                {
                    '#' => _leftBorder,

                    '|' => _leftBorder,
                    '-' => _hasLeft,

                    'F' => _hasLeft,
                    '7' => _leftBorder,
                    'L' => _hasLeft,
                    'J' => _leftBorder,

                    _ => _possible
                };
            case (0, -1): // what I can have left
                return c switch
                {
                    '#' => _rightBorder,

                    '|' => _rightBorder,
                    '-' => _hasRight,

                    'F' => _rightBorder,
                    '7' => _hasRight,
                    'L' => _rightBorder,
                    'J' => _hasRight,

                    _ => _possible
                };
            case (1, 0): // what I can have down
                return c switch
                {
                    '#' => _topBorder,

                    '|' => _hasUp,
                    '-' => _topBorder,

                    'F' => _hasUp,
                    '7' => _hasUp,
                    'L' => _topBorder,
                    'J' => _topBorder,

                    _ => _possible
                };
            case (-1, 0): // what I can have up
                return c switch
                {
                    '#' => _bottomBorder,

                    '|' => _hasDown,
                    '-' => _bottomBorder,

                    'F' => _bottomBorder,
                    '7' => _bottomBorder,
                    'L' => _hasDown,
                    'J' => _hasDown,

                    _ => _possible
                };
            default:
                return [];
        }
    }

    static int SortKey(Location a, Location b) =>
        (a.Row, a.Col).CompareTo((b.Row, b.Col));
    private readonly Comparer<Location> _comparer = Comparer<Location>.Create(SortKey);

    static (int dr, int dc) NextDir((int r, int c) dir, char shape)
    {
        return (shape, dir) switch
        {
            // |
            ('|', (-1, 0)) => (-1, 0),
            ('|', (1, 0)) => (1, 0),

            // -
            ('-', (0, -1)) => (0, -1),
            ('-', (0, 1)) => (0, 1),

            // F
            ('F', (-1, 0)) => (0, 1),
            ('F', (0, -1)) => (1, 0),

            // 7
            ('7', (-1, 0)) => (0, -1),
            ('7', (0, 1)) => (1, 0),

            // L
            ('L', (1, 0)) => (0, 1),
            ('L', (0, -1)) => (-1, 0),

            // J
            ('J', (1, 0)) => (0, -1),
            ('J', (0, 1)) => (-1, 0),
            _ => (0, 0)
        };
    }

    bool IsPerfectLoop(Tracker tracker)
    {
        var current = tracker.TKnown.Keys.Min(_comparer);
        var goal = current;
        (int dr, int dc) = tracker.TKnown[current] switch
        {
            'F' or 'L' or '-' => (0, 1),
            '7' or '|' => ((1, 0))
        };

        int steps = 0;
        bool broken = false;
        do
        {
            // Console.WriteLine($"Found {tracker.TKnown[current]} with dir:{dr},{dc}");
            (current.Row, current.Col) = (current.Row + dr, current.Col + dc);
            steps++;
            if (!tracker.TKnown.TryGetValue(current, out var shape))
            {
                // Console.WriteLine($"Location {current.Row},{current.Col} is damaged");
                broken = true;
                break;
            }
            (dr, dc) = NextDir((dr, dc), shape);
            if ((dr, dc) == (0, 0))
            {
                // Console.WriteLine($"Couldn't find next dir for {tracker.TKnown[current]}");
                broken = true;
                break;
            }
        } while (!current.Equals(goal));

        return !broken && tracker.TDamaged.Count == 0 && steps == tracker.TKnown.Count;
    }


    bool IsValidLocation(Location pos)
    {
        return
            pos.Row >= 0 && pos.Row <= _maxRow &&
            pos.Col >= 0 && pos.Col <= _maxCol;
    }

    char ShapeOfLocation(Tracker tracker, Location pos)
    {
        if (tracker.TKnown.TryGetValue(pos, out char p))
            return p;
        if (_obstructions.Contains(pos))
            return '#';
        return '.';
    }

    static readonly char[] Shapes = ['-', '|', 'F', 'L', '7', 'J'];

    List<char> Candidates(Tracker tracker, Location damage)
    {
        Location up = new(damage.Row - 1, damage.Col);
        Location down = new(damage.Row + 1, damage.Col);
        Location left = new(damage.Row, damage.Col - 1);
        Location right = new(damage.Row, damage.Col + 1);

        var compatibleUp = IsValidLocation(up) ?
            CompatibleOf(ShapeOfLocation(tracker, up), (1, 0)) : _topBorder;
        var compatibleDown = IsValidLocation(down) ?
            CompatibleOf(ShapeOfLocation(tracker, down), (-1, 0)) : _bottomBorder;
        var compatibleLeft = IsValidLocation(left) ?
            CompatibleOf(ShapeOfLocation(tracker, left), (0, 1)) : _leftBorder;
        var compatibleRight = IsValidLocation(right) ?
            CompatibleOf(ShapeOfLocation(tracker, right), (0, -1)) : _rightBorder;

        List<char> result = new(2);
        foreach (var shape in Shapes)
        {
            if (compatibleUp.Contains(shape) && compatibleDown.Contains(shape) &&
                compatibleLeft.Contains(shape) && compatibleRight.Contains(shape))
                result.Add(shape);
        }
        return result;
    }

    bool ReconstructPCB(Tracker tracker) =>
        ReconstructPCB(tracker, tracker.TDamaged.ToList());

    bool ReconstructPCB(Tracker tracker, IEnumerable<Location> seeds)
    {
        Queue<Location> pending = new(seeds);
        while (pending.Count > 0)
        {
            var damage = pending.Dequeue();
            if (!tracker.TDamaged.Contains(damage))
                continue;

            var matchList = Candidates(tracker, damage);
            if (matchList.Count == 0)
                return false;

            if (matchList.Count == 1)
            { // unique solution
                tracker.TKnown.Add(damage, matchList[0]);
                tracker.TDamaged.Remove(damage);
                if (!Connect(tracker, damage, matchList[0]))
                    return false;
                pending.Enqueue(new(damage.Row - 1, damage.Col));
                pending.Enqueue(new(damage.Row + 1, damage.Col));
                pending.Enqueue(new(damage.Row, damage.Col - 1));
                pending.Enqueue(new(damage.Row, damage.Col + 1));
            }
        }
        return true;
    }

    #region Part 1
    [Benchmark]
    public long RunPart1()
    {
        // PrintMap();

        Tracker tracker = new([with(_known)], [with(_damaged)]);
        ReconstructPCB(tracker);

        // Console.WriteLine("=========");
        // PrintMap();

        return MapValue(tracker);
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

    record Tracker(Dictionary<Location, char> TKnown, HashSet<Location> TDamaged)
    {
        public int[]? Parent;
        public int[]? Size;
        public int Width;
        public int Total;

        public Tracker Copy() => new([with(TKnown)], [with(TDamaged)])
        {
            Parent = (int[]?)Parent?.Clone(),
            Size = (int[]?)Size?.Clone(),
            Width = Width,
            Total = Total
        };
    };

    static readonly (int dr, int dc)[] VerticalDirs = [(-1, 0), (1, 0)];
    static readonly (int dr, int dc)[] HorizontalDirs = [(0, -1), (0, 1)];
    static readonly (int dr, int dc)[] FDirs = [(1, 0), (0, 1)];
    static readonly (int dr, int dc)[] SevenDirs = [(1, 0), (0, -1)];
    static readonly (int dr, int dc)[] LDirs = [(-1, 0), (0, 1)];
    static readonly (int dr, int dc)[] JDirs = [(-1, 0), (0, -1)];

    static (int dr, int dc)[] DirsOf(char shape) => shape switch
    {
        '|' => VerticalDirs,
        '-' => HorizontalDirs,
        'F' => FDirs,
        '7' => SevenDirs,
        'L' => LDirs,
        'J' => JDirs,
        _ => throw new ArgumentOutOfRangeException(nameof(shape))
    };

    static int Find(int[] parent, int x)
    {
        while (parent[x] != x)
            x = parent[x];
        return x;
    }

    bool Connect(Tracker t, Location cell, char shape, bool backwardOnly = false)
    {
        if (t.Parent is null || t.Size is null)
            return true;

        foreach (var (dr, dc) in DirsOf(shape))
        {
            if (backwardOnly && dr + dc > 0)
                continue;

            Location n = new(cell.Row + dr, cell.Col + dc);
            if (!t.TKnown.TryGetValue(n, out var neighbourShape) ||
                !DirsOf(neighbourShape).Contains((-dr, -dc)))
                continue;

            int a = Find(t.Parent, cell.Row * t.Width + cell.Col);
            int b = Find(t.Parent, n.Row * t.Width + n.Col);
            if (a == b)
            {
                if (t.Size[a] != t.Total)
                    return false;
                continue;
            }

            if (t.Size[a] < t.Size[b])
                (a, b) = (b, a);
            t.Parent[b] = a;
            t.Size[a] += t.Size[b];
        }
        return true;
    }

    bool InitUnionFind(Tracker t)
    {
        int width = _maxCol + 1;
        int cells = (_maxRow + 1) * width;
        t.Width = width;
        t.Parent = new int[cells];
        t.Size = new int[cells];
        for (int i = 0; i < cells; i++)
        {
            t.Parent[i] = i;
            t.Size[i] = 1;
        }
        t.Total = cells - _obstructions.Count;

        foreach (var (cell, shape) in t.TKnown)
        {
            if (!Connect(t, cell, shape, backwardOnly: true))
                return false;
        }
        return true;
    }

    [Benchmark]
    public long RunPart2()
    {
        Tracker tracker = new([with(_known)], [with(_damaged)]);
        ReconstructPCB(tracker);
        // Console.WriteLine($"Unkown: {tracker.TKnown.Count}");
        // bool isComplete = IsPerfectLoop(tracker);
        // Console.WriteLine($"PCB is{(isComplete ? "" : " not")} complete");

        if (!InitUnionFind(tracker))
            return 0;
        if (tracker.TDamaged.Count == 0)
            return IsPerfectLoop(tracker) ? MapValue(tracker) : 0;

        long? result = Solve(tracker);
        return result ?? 0;
    }

    Location PickCell(Tracker t) => t.TDamaged.Min(_comparer);

    long? Solve(Tracker root)
    {
        Stack<Tracker> stack = new();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var tracker = stack.Pop();

            var loc = PickCell(tracker);
            foreach (var c in Candidates(tracker, loc))
            {
                var next = tracker.Copy();
                next.TKnown.Add(loc, c);
                next.TDamaged.Remove(loc);

                Location[] neighbours = [
                    new(loc.Row - 1, loc.Col),
                    new(loc.Row + 1, loc.Col),
                    new(loc.Row, loc.Col - 1),
                    new(loc.Row, loc.Col + 1)];

                if (!Connect(next, loc, c) || !ReconstructPCB(next, neighbours))
                {
                    continue;
                }

                if (next.TDamaged.Count > 0)
                    stack.Push(next);
                else if (IsPerfectLoop(next))
                {
                    return MapValue(next);
                }
            }
        }

        return null;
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
