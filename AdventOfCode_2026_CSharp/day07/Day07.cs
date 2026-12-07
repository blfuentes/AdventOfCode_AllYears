using BenchmarkDotNet.Attributes;
using Microsoft.Z3;

namespace AdventOfCode_2026_CSharp.day07;

public class Day07 : BaseDay
{
    public readonly union Location(Basic, Reference, Between);

    struct Basic { public string Id; public int X; public int Y; }
    struct Reference { public string Id; public int X; public int Y; public string Ref; }
    struct Between { public string Id; public string Left; public string Right; }

    private readonly Dictionary<string, Location> _locations = [];
    private readonly Dictionary<string, List<Location>> _locationsMultiple = [];


    public Day07(bool isTest = false) : base("07", isTest)
    {
        foreach (var line in Content.EnumerateLines())
        {
            var parts = line.ToString().Split(" ");
            string id = parts[0];
            Location loc = default;
            (int x, int y) = (0, 0);
            switch (parts.Length)
            {
                case 4:
                    (x, y) = (int.Parse(parts[3].Split(",")[0]), int.Parse(parts[3].Split(",")[1]));
                    loc = new Basic() { Id = id, X = x, Y = y };
                    break;
                case 5:
                    (x, y) = (int.Parse(parts[2].Split(",")[0]), int.Parse(parts[2].Split(",")[1]));
                    loc = new Reference() { Id = id, X = x, Y = y, Ref = parts[4] };
                    break;
                case 6:
                    (string left, string right) = (parts[3], parts[5]);
                    loc = new Between() { Id = id, Left = left, Right = right };
                    break;
            }

            if (_locationsMultiple.TryGetValue(id, out List<Location>? value))
            {
                value.Add(loc);
            }
            else
            {
                _locationsMultiple.Add(id, [loc]);
            }
            _ = _locations.TryAdd(id, loc);
        }
    }

    #region Part 1
    [Benchmark]
    public string RunPart1()
    {
        Queue<Location> queue = [];

        queue.Enqueue(_locations["SHOVEL"]);
        while (queue.TryDequeue(out var location))
        {
            if (location is Reference l)
            {
                if (_locations[l.Ref] is Basic b)
                {
                    _locations[l.Id] = new Basic() { Id = l.Id, X = b.X + l.X, Y = b.Y + l.Y };
                }
                else
                {
                    queue.Enqueue(_locations[l.Ref]);
                    queue.Enqueue(location);
                }
            }
            else if (location is Between b)
            {
                switch (_locations[b.Left], _locations[b.Right])
                {
                    case (Basic left, Basic right):
                        (int x, int y) = ((left.X + right.X) / 2, (left.Y + right.Y) / 2);
                        _locations[b.Id] = new Basic() { Id = b.Id, X = x, Y = y };
                        break;
                    case (Basic _, var right):
                        queue.Enqueue(right);
                        queue.Enqueue(location);
                        break;
                    case (var left, Basic _):
                        queue.Enqueue(left);
                        queue.Enqueue(location);
                        break;
                    default:
                        queue.Enqueue(_locations[b.Left]);
                        queue.Enqueue(_locations[b.Right]);
                        queue.Enqueue(location);
                        break;
                }
            }
        }
        string result = "";
        if (_locations["SHOVEL"] is Basic shovel)
        {
            result = $"{shovel.X},{shovel.Y}";
        }
        return result;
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
        using var context = new Context(new Dictionary<string, string> { ["model_validate"] = "false" });
        using var solver = context.MkSolver();
        var variables = new Dictionary<string, (RealExpr X, RealExpr Y)>();

        (RealExpr X, RealExpr Y) GetVariables(string name)
        {
            if (!variables.TryGetValue(name, out var coordinates))
            {
                coordinates = (context.MkRealConst(name + "_x"), context.MkRealConst(name + "_y"));
                variables.Add(name, coordinates);
            }
            return coordinates;
        }

        foreach (var location in _locationsMultiple.Values.SelectMany(locations => locations))
        {
            if (location is Basic basic)
            {
                var (x, y) = GetVariables(basic.Id);
                solver.Assert(context.MkEq(x, context.MkReal(basic.X)));
                solver.Assert(context.MkEq(y, context.MkReal(basic.Y)));
            }
            else if (location is Reference reference)
            {
                var (x, y) = GetVariables(reference.Id);
                var (refX, refY) = GetVariables(reference.Ref);
                solver.Assert(context.MkEq(x, context.MkAdd(refX, context.MkReal(reference.X))));
                solver.Assert(context.MkEq(y, context.MkAdd(refY, context.MkReal(reference.Y))));
            }
            else if (location is Between between)
            {
                var (x, y) = GetVariables(between.Id);
                var (leftX, leftY) = GetVariables(between.Left);
                var (rightX, rightY) = GetVariables(between.Right);
                solver.Assert(context.MkEq(context.MkMul(context.MkReal(2), x), context.MkAdd(leftX, rightX)));
                solver.Assert(context.MkEq(context.MkMul(context.MkReal(2), y), context.MkAdd(leftY, rightY)));
            }
            else
            {
                throw new InvalidOperationException("Invalid location definition.");
            }
        }

        var status = solver.Check();
        if (status == Status.UNSATISFIABLE)
            throw new InvalidOperationException("unsatisfiable");
        if (status != Status.SATISFIABLE)
            throw new InvalidOperationException($"Z3 could not solve the locations: {solver.ReasonUnknown}");
        if (!variables.TryGetValue("X", out var target))
            throw new InvalidOperationException("X not found");

        using var model = solver.Model;
        var xValue = (RatNum)model.Eval(target.X, false);
        var yValue = (RatNum)model.Eval(target.Y, false);
        var resultX = (int)(xValue.Numerator.BigInteger / xValue.Denominator.BigInteger);
        var resultY = (int)(yValue.Numerator.BigInteger / yValue.Denominator.BigInteger);
        return $"{resultX},{resultY}";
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
