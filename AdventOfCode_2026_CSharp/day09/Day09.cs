using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using BenchmarkDotNet.Attributes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AdventOfCode_2026_CSharp.day09;

public class Day09 : BaseDay
{
    struct Location
    {
        public int Row;
        public int Col;
    }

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
                Location loc = new() { Row = rIdx, Col = cIdx };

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

    void PrintMap()
    {
        Location loc;
        for (int i = 0; i <= _maxRow; i++)
        {
            for (int j = 0; j <= _maxCol; j++)
            {
                loc = new() { Row = i, Col = j };
                char c = loc switch
                {
                    var _ when _damaged.Contains(loc) => '.',
                    var _ when _obstructions.Contains(loc) => '#',
                    _ => _known[loc]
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

    bool IsPerfectLoop(Tracker tracker, Location goal)
    {
        var current = tracker.TKnown.Keys.Min(_comparer);

        (int dr, int dc) = _known[current] switch
        {
            'F' or 'L' or '-' => (0, 1),
            '7' or '|' => ((1, 0))
        };

        // int traveled = 0;
        do
        {
            Console.WriteLine($"Found {tracker.TKnown[current]} with dir:{dr},{dc}");
            (current.Row, current.Col) = (current.Row + dr, current.Col + dc);
            if (!tracker.TKnown.TryGetValue(current, out var shape))
            {
                Console.WriteLine($"Location {current.Row},{current.Col} is damaged");
                break;
            }
            (dr, dc) = NextDir((dr, dc), shape);
            if ((dr, dc) == (0, 0))
            {
                Console.WriteLine($"Couldn't find next dir for {tracker.TKnown[current]}");
                break;
            }
            // traveled++;
        } while (!current.Equals(goal));

        return current.Equals(goal);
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

    IEnumerable<char> Candidates(Tracker tracker, Location damage)
    {
        Location up = new() { Row = damage.Row - 1, Col = damage.Col };
        Location down = new() { Row = damage.Row + 1, Col = damage.Col };
        Location left = new() { Row = damage.Row, Col = damage.Col - 1 };
        Location right = new() { Row = damage.Row, Col = damage.Col + 1 };

        char p;

        p = ShapeOfLocation(tracker, up);
        var compatibleUp = IsValidLocation(up) ?
            CompatibleOf(p, (1, 0)) : _topBorder;

        p = ShapeOfLocation(tracker, down);
        var compatibleDown = IsValidLocation(down) ?
            CompatibleOf(p, (-1, 0)) : _bottomBorder;

        p = ShapeOfLocation(tracker, left);
        var compatibleLeft = IsValidLocation(left) ?
            CompatibleOf(p, (0, 1)) : _leftBorder;

        p = ShapeOfLocation(tracker, right);
        var compatibleRight = IsValidLocation(right) ?
            CompatibleOf(p, (0, -1)) : _rightBorder;

        return compatibleUp
                .Intersect(compatibleDown)
                .Intersect(compatibleLeft)
                .Intersect(compatibleRight);
    }

    void ReconstructPCB(Tracker tracker)
    {
        int currentKnown = 0;
        while (currentKnown != tracker.TKnown.Count)
        {
            currentKnown = tracker.TKnown.Count;

            HashSet<Location> solved = [];
            foreach (var damage in tracker.TDamaged)
            {
                Location up = new() { Row = damage.Row - 1, Col = damage.Col };
                Location down = new() { Row = damage.Row + 1, Col = damage.Col };
                Location left = new() { Row = damage.Row, Col = damage.Col - 1 };
                Location right = new() { Row = damage.Row, Col = damage.Col + 1 };

                char p;

                p = ShapeOfLocation(tracker, up);
                var compatibleUp = IsValidLocation(up) ?
                    CompatibleOf(p, (1, 0)) : _topBorder;

                p = ShapeOfLocation(tracker, down);
                var compatibleDown = IsValidLocation(down) ?
                    CompatibleOf(p, (-1, 0)) : _bottomBorder;

                p = ShapeOfLocation(tracker, left);
                var compatibleLeft = IsValidLocation(left) ?
                    CompatibleOf(p, (0, 1)) : _leftBorder;

                p = ShapeOfLocation(tracker, right);
                var compatibleRight = IsValidLocation(right) ?
                    CompatibleOf(p, (0, -1)) : _rightBorder;

                var matches = compatibleUp
                    .Intersect(compatibleDown)
                    .Intersect(compatibleLeft)
                    .Intersect(compatibleRight);

                if (matches.Count() == 1)
                { // unique solution
                    tracker.TKnown.Add(damage, matches.First());
                    solved.Add(damage);
                }
            }

            tracker.TDamaged.ExceptWith(solved);
        }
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

        return tracker.TKnown.Sum(kvp => PrintTime(kvp.Key, kvp.Value));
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

    record Tracker(Dictionary<Location, char> TKnown, HashSet<Location> TDamaged);

    [Benchmark]
    public int RunPart2()
    {
        Tracker tracker = new([with(_known)], [with(_damaged)]);
        ReconstructPCB(tracker);
        Console.WriteLine($"Unkown: {_known.Count}");
        bool isComplete = IsPerfectLoop(tracker, _known.Keys.First());
        Console.WriteLine($"PCB is{(isComplete ? "" : " not")} complete");

        var startLoc = _damaged.First();
        Queue<(Location, Tracker)> queue = [];
        queue.Enqueue((startLoc, tracker));

        while (queue.Count > 0)
        {
            (Location loc, Tracker ctracker) = queue.Dequeue();
            var candidates = Candidates(ctracker, loc);
            ctracker.TDamaged.ExceptWith([loc]);

            foreach (var c in candidates)
            {
                HashSet<Location> tdamaged = [with(ctracker.TDamaged)];
                Dictionary<Location, char> tknown = [with(ctracker.TKnown)];
                tknown.Add(loc, c);
                if (IsPerfectLoop(ctracker, loc))
                {
                    queue.Enqueue((ctracker.TDamaged.First(), new(tknown, tdamaged)));
                }
            }
        }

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
