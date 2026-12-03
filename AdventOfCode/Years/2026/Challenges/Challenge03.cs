using System.Collections.Immutable;
using CodingChallenge.Utilities;
using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2026.Challenges;

[Challenge(3)]
public class Challenge03
{
    [Part(1, "309")]
    public string Part1(string input)
    {
        var grid = input.ToGrid();

        var trees = grid.Where(kv => kv.Value == '#').Select(kv => kv.Key).ToList();
        var count = 0;

        foreach(var p1 in trees)
        {
            foreach(var p2 in trees.Where(p => p != p1 && p.X == p1.X && p.Y > p1.Y))
            {
                var line = p2 - p1;
                var p3 = p2 + new Point2(line.Y, -line.X);
                var p4 = p1 + new Point2(line.Y, -line.X);
                var vertices = new[] {p1, p2, p3, p4};
                if (vertices.All(p => grid.Bounds.Contains(p) && grid[p] == '#'))
                    count++;
            }
        }

        return count.ToString();
    }

    [Part(2, "1321")]
    public string Part2(string input)
    {
        var grid = input.ToGrid();

        var trees = grid.Where(kv => kv.Value == '#').Select(kv => kv.Key).ToList();
        var count = 0;

        foreach(var p1 in trees)
        {
            foreach(var p2 in trees.Where(p => p != p1 && p.X >= p1.X && p.Y > p1.Y))
            {
                var line = p2 - p1;
                var p3 = p2 + new Point2(line.Y, -line.X);
                var p4 = p1 + new Point2(line.Y, -line.X);
                var vertices = new[] {p1, p2, p3, p4};
                if (vertices.All(p => grid.Bounds.Contains(p) && grid[p] == '#'))
                    count++;
            }
        }

        return count.ToString();
    }
}