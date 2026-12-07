using CodingChallenge.Utilities;
using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Extensions;
using Microsoft.Z3;
using System.Collections.Immutable;

namespace AdventOfCode2026.Challenges;

[Challenge(7)]
public class Challenge07
{
    [Part(1, "13156,13841")]
    public string Part1(string input)
    {
        var instructions = input.Lines(ParseLine).GroupBy(x => x.Name).ToDictionary(x => x.Key, x => x.ToList());

        var cache = new Dictionary<string, Point2>();
        var result = GetLocation("SHOVEL", instructions, cache, []);
        return result?.ToString() ?? throw new InvalidOperationException("Could not find location for SHOVEL");
    }

    [Part(2, "18726,13976")]
    public string Part2(string input)
    {
        var instructions = input.Lines(ParseLine).ToList();

        var context = new Context();
        var solver = context.MkSolver();

        var locations = new Dictionary<string, RealExpr>();

        foreach (var instruction in instructions)
            instruction.AddEquation(solver, context, locations);

        if (solver.Check() == Status.SATISFIABLE)
        {
            var model = solver.Model;
            var x = model.Evaluate(locations["X_X"]).ToString();
            var y = model.Evaluate(locations["X_Y"]).ToString();
            return $"{x},{y}";
        }

        throw new InvalidOperationException("Could not find a solution for X");
    }

    private static Point2? GetLocation(string name, Dictionary<string, List<Instruction>> instructions, Dictionary<string, Point2> cache, ImmutableHashSet<string> visited)
    {
        if (cache.ContainsKey(name))
            return cache[name];

        if (visited.Contains(name))
            return null; // Prevent infinite recursion

        var items = instructions[name];
        if (items.FirstOrDefault(x => x is LocationInstruction) is LocationInstruction location)
        {
            cache[name] = location.Location;
            return location.Location;
        }

        foreach (var item in items)
        {
            switch (item)
            {
                case OffsetInstruction offset:
                    var fromLocation = GetLocation(offset.From, instructions, cache, visited.Add(name));
                    if (fromLocation.HasValue)
                    {
                        var loc = fromLocation.Value + offset.Offset;
                        cache[name] = loc;
                        return loc;
                    }
                    break;
                case BetweenInstruction between:
                    var aLocation = GetLocation(between.A, instructions, cache, visited.Add(name));
                    var bLocation = GetLocation(between.B, instructions, cache, visited.Add(name));
                    if (aLocation.HasValue && bLocation.HasValue)
                    {
                        var loc = new Point2((aLocation.Value.X + bLocation.Value.X) / 2, (aLocation.Value.Y + bLocation.Value.Y) / 2);
                        cache[name] = loc;
                        return loc;
                    }
                    break;
            }
        }

        return null; // Found no valid location for the given name
    }

    private static Instruction ParseLine(string line)
    {
        if (line.TryExtract<string, int, int>(@"(.+) is at (\d+),(\d+)", out var name, out var x, out var y))
        {
            return new LocationInstruction(name, new Point2(x, y));
        }
        else if (line.TryExtract<string, int, int, string>(@"(.+) is ([+-]\d+),([+-]\d+) from (.+)", out name, out x, out y, out var from))
        {
            return new OffsetInstruction(name, new Point2(x, y), from);
        }
        else if (line.TryExtract<string, string, string>(@"(.+) is between (.+) and (.+)", out name, out var a, out var b))
        {
            return new BetweenInstruction(name, a, b);
        }

        throw new InvalidOperationException($"Invalid instruction: {line}");
    }

    private union Instruction(LocationInstruction, OffsetInstruction, BetweenInstruction)
    {
        public string Name => this switch
        {
            LocationInstruction l => l.Name,
            OffsetInstruction o => o.Name,
            BetweenInstruction b => b.Name
        };

        public void AddEquation(Solver solver, Context ctx, Dictionary<string, RealExpr> locations)
        {
            switch (this)
            {
                case LocationInstruction l:
                    l.AddEquation(solver, ctx, locations);
                    break;
                case OffsetInstruction o:
                    o.AddEquation(solver, ctx, locations);
                    break;
                case BetweenInstruction b:
                    b.AddEquation(solver, ctx, locations);
                    break;
            }
        }
    }

    private record LocationInstruction(string Name, Point2 Location)
    {
        public void AddEquation(Solver solver, Context ctx, Dictionary<string, RealExpr> locations)
        {
            var x = locations.GetOrAdd(Name + "_X", () => ctx.MkRealConst(Name + "_X"));
            var y = locations.GetOrAdd(Name + "_Y", () => ctx.MkRealConst(Name + "_Y"));

            solver.Add(ctx.MkEq(x, ctx.MkReal(Location.X)));
            solver.Add(ctx.MkEq(y, ctx.MkReal(Location.Y)));
        }
    }
    private record OffsetInstruction(string Name, Point2 Offset, string From)
    {
        public void AddEquation(Solver solver, Context ctx, Dictionary<string, RealExpr> locations)
        {
            var x = locations.GetOrAdd(Name + "_X", () => ctx.MkRealConst(Name + "_X"));
            var y = locations.GetOrAdd(Name + "_Y", () => ctx.MkRealConst(Name + "_Y"));
            var fX = locations.GetOrAdd(From + "_X", () => ctx.MkRealConst(From + "_X"));
            var fY = locations.GetOrAdd(From + "_Y", () => ctx.MkRealConst(From + "_Y"));

            solver.Add(ctx.MkEq(x, ctx.MkAdd(fX, ctx.MkReal(Offset.X))));
            solver.Add(ctx.MkEq(y, ctx.MkAdd(fY, ctx.MkReal(Offset.Y))));
        }
    }

    private record BetweenInstruction(string Name, string A, string B)
    {
        public void AddEquation(Solver solver, Context ctx, Dictionary<string, RealExpr> locations)
        {
            var x = locations.GetOrAdd(Name + "_X", () => ctx.MkRealConst(Name + "_X"));
            var y = locations.GetOrAdd(Name + "_Y", () => ctx.MkRealConst(Name + "_Y"));
            var aX = locations.GetOrAdd(A + "_X", () => ctx.MkRealConst(A + "_X"));
            var aY = locations.GetOrAdd(A + "_Y", () => ctx.MkRealConst(A + "_Y"));
            var bX = locations.GetOrAdd(B + "_X", () => ctx.MkRealConst(B + "_X"));
            var bY = locations.GetOrAdd(B + "_Y", () => ctx.MkRealConst(B + "_Y"));

            solver.Add(ctx.MkEq(ctx.MkMul(ctx.MkReal(2), x), ctx.MkAdd(aX, bX)));
            solver.Add(ctx.MkEq(ctx.MkMul(ctx.MkReal(2), y), ctx.MkAdd(aY, bY)));
        }
    }
}
