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
        var count = 0;

        for (var size = grid.RowCount; size > 1; size--)
        {
            for (var y = 0; y <= grid.RowCount - size; y++)
            {
                for (var x = 0; x <= grid.ColumnCount - size; x++)
                {
                    var rect = new Rectangle(x, y, size, size);
                    count += rect.Vertices.All(p => grid[p] == '#') ? 1 : 0;
                }
            }
        }

        return count.ToString();
    }

    [Part(2, "1321")]
    public string Part2(string input)
    {
        var grid = input.ToGrid();
        var trees = grid.Where(kv => kv.Value == '#').Select(kv => kv.Key).ToImmutableHashSet();
        var sets = new HashSet<HashSet<Point2>>(new SetComparer());
        foreach(var point in trees.Combinations(2))
        {
            var p1 = point[0];
            var p2 = point[1];
            var edge1 = p2.ToVector2() - p1.ToVector2();
            var edge2 = new Vector2(edge1.Y, -edge1.X);
            var edge3 = new Vector2(edge2.Y, -edge2.X);
            
            var p3 = new Point2(p2.X + (int)edge2.X, p2.Y + (int)edge2.Y);
            var p4 = new Point2(p3.X + (int)edge3.X, p3.Y + (int)edge3.Y);
            
            var set = new HashSet<Point2>([p1, p2, p3, p4]);
            if(!set.All(p => grid.Bounds.Contains(p)))
                continue;
            
            if(set.All(p => grid[p] == '#'))
            {
                sets.Add(set);
            }
        }

        return sets.Count.ToString();
    }
    
    private class SetComparer : IEqualityComparer<HashSet<Point2>>
    {
        public bool Equals(HashSet<Point2>? x, HashSet<Point2>? y)
        {
            if (x is null || y is null) return false;
            return x.SetEquals(y);
        }

        public int GetHashCode(HashSet<Point2> obj)
        {
            return obj.Aggregate(0, (current, p) => current ^ p.GetHashCode());
        }
    }
}