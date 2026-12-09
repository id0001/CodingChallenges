using CodingChallenge.Utilities;
using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Collections;
using CodingChallenge.Utilities.Collections.Immutable;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2026.Challenges;

[Challenge(9)]
public class Challenge09
{
    [Part(1, "8048844179")]
    public string Part1(string input)
    {
        var board = input.ToGrid();
        FixInitialBoard(board);
        return GetPrintScore(board).ToString();
    }

    [Part(2, "8753653269")]
    public string Part2(string input)
    {
        var board = input.ToGrid();
        FixInitialBoard(board);

        var completeBoard = BuildCompleteBoard(board.ToImmutableGrid());
        return GetPrintScore(completeBoard!).ToString();
    }

    private void FixInitialBoard(Grid2<char> grid)
    {
        var queue = new Queue<Point2>([.. grid.Where(x => x.Value == '.').Select(x => x.Key)]);
        while(queue.Count > 0)
        {
            var current = queue.Dequeue();
            var potentials = GetPotentialTraces(grid, current);
            if(potentials.Count == 1)
            {
                grid[current] = potentials.Single();

                EnqueIfDamaged(queue, grid, current.Up);
                EnqueIfDamaged(queue, grid, current.Down);
                EnqueIfDamaged(queue, grid, current.Left);
                EnqueIfDamaged(queue, grid, current.Right);
            }
        }
    }

    private static void EnqueIfDamaged(Queue<Point2> queue, IGrid2<char> grid, Point2 p)
    {
        if (grid.Bounds.Contains(p) && grid[p] == '.')
            queue.Enqueue(p);
    }

    private static ImmutableGrid2<char>? BuildCompleteBoard(ImmutableGrid2<char> grid)
    {
        // Get the first damaged trace
        var damagedTraces = grid.Where(x => x.Value == '.').Select(x => (Point2?)x.Key).FirstOrDefault();

        // If there are no damaged traces left the board is complete
        if (!damagedTraces.HasValue)
            return grid;

        // For all potential traces for the damaged trace, try to build a complete board recursively
        var potentials = GetPotentialTraces(grid, damagedTraces.Value);
        foreach (var potential in potentials)
        {
            var newGrid = grid.Set(damagedTraces.Value, potential); // Set the potential trace in the grid
            //newGrid = FixSimpleBoard(newGrid); // Fix any simple traces that can be determined from the new grid

            if (DetectLoop(newGrid, damagedTraces.Value) == LoopState.False) // If the new grid creates a false loop, skip it
                continue;

            var result = BuildCompleteBoard(newGrid);
            if (result is not null)
                return result;
        }

        return null;
    }
    private static IReadOnlySet<char> GetPotentialTraces(IGrid2<char> grid, Point2 p)
    {
        HashSet<char> potentials = ['|', '-', 'F', '7', 'L', 'J'];

        if (!grid.Bounds.Contains(p.Left) || (grid[p.Left] is '#' or '7' or 'J' or '|'))
        {
            potentials.Remove('-');
            potentials.Remove('7');
            potentials.Remove('J');
        }

        if (!grid.Bounds.Contains(p.Right) || (grid[p.Right] is '#' or 'L' or 'F' or '|'))
        {
            potentials.Remove('-');
            potentials.Remove('L');
            potentials.Remove('F');
        }

        if (!grid.Bounds.Contains(p.Up) || (grid[p.Up] is '#' or 'L' or 'J' or '-'))
        {
            potentials.Remove('|');
            potentials.Remove('L');
            potentials.Remove('J');
        }

        if (!grid.Bounds.Contains(p.Down) || (grid[p.Down] is '#' or '7' or 'F' or '-'))
        {
            potentials.Remove('|');
            potentials.Remove('7');
            potentials.Remove('F');
        }

        if (grid.Bounds.Contains(p.Up) && grid[p.Up] is 'F' or '7' or '|')
        {
            potentials.Remove('-');
            potentials.Remove('F');
            potentials.Remove('7');
        }

        if (grid.Bounds.Contains(p.Down) && grid[p.Down] is 'L' or 'J' or '|')
        {
            potentials.Remove('-');
            potentials.Remove('L');
            potentials.Remove('J');
        }

        if (grid.Bounds.Contains(p.Left) && grid[p.Left] is 'F' or 'L' or '-')
        {
            potentials.Remove('|');
            potentials.Remove('F');
            potentials.Remove('L');
        }

        if (grid.Bounds.Contains(p.Right) && grid[p.Right] is '7' or 'J' or '-')
        {
            potentials.Remove('|');
            potentials.Remove('7');
            potentials.Remove('J');
        }

        if (grid.Bounds.Contains(p.Up) && grid.Bounds.Contains(p.Right) && grid[p.Up] == 'F' && grid[p.Right] == 'J')
            potentials.Remove('L');

        if (grid.Bounds.Contains(p.Up) && grid.Bounds.Contains(p.Left) && grid[p.Up] == '7' && grid[p.Left] == 'L')
            potentials.Remove('J');

        if (grid.Bounds.Contains(p.Down) && grid.Bounds.Contains(p.Right) && grid[p.Down] == 'L' && grid[p.Right] == '7')
            potentials.Remove('F');

        if (grid.Bounds.Contains(p.Down) && grid.Bounds.Contains(p.Left) && grid[p.Down] == 'J' && grid[p.Left] == 'F')
            potentials.Remove('7');

        return potentials;
    }

    private static long GetPrintScore(IGrid2<char> grid) => grid.Where(x => x.Value is '|' or '-' or 'F' or '7' or 'L' or 'J').Sum(x => GetCost(x.Key, x.Value));

    private static long GetCost(Point2 p, char c) => GetFactor(p) * c switch
    {
        '|' => 2L,
        '-' => 3L,
        'F' => 5L,
        '7' => 7L,
        'L' => 11L,
        'J' => 13L,
        _ => throw new ArgumentOutOfRangeException(nameof(c), c, null)
    };

    private static long GetFactor(Point2 p) => 1 + p.Y + (p.X * 1000);

    private static LoopState DetectLoop(IGrid2<char> grid, Point2 start)
    {
        var current = new Pose2(start, Face.Right);
        current = UpdateDirection(grid, current);

        var visited = new HashSet<Point2>();
        while (!visited.Contains(current.Position))
        {
            visited.Add(current.Position);
            current = current.Step();
            if (grid[current.Position] == '.')
                return LoopState.Incomplete; // Found a gap in the loop, so it's not a complete loop

            current = UpdateDirection(grid, current);
        }

        return visited.Count == grid.Count(x => x.Value != '#')
            ? LoopState.Complete
            : LoopState.False;
    }

    private static Pose2 UpdateDirection(IGrid2<char> grid, Pose2 current) => (grid[current.Position], current.Face) switch
    {
        ('F', Face.Up) => current.TurnRight(),
        ('F', Face.Left) => current.TurnLeft(),
        ('7', Face.Right) => current.TurnRight(),
        ('7', Face.Up) => current.TurnLeft(),
        ('L', Face.Left) => current.TurnRight(),
        ('L', Face.Down) => current.TurnLeft(),
        ('J', Face.Down) => current.TurnRight(),
        ('J', Face.Right) => current.TurnLeft(),
        ('-', var f) when (f == Face.Up || f == Face.Down) => current with { Face = Face.Right }, // Only initial
        ('|', var f) when (f == Face.Left || f == Face.Right) => current with { Face = Face.Down }, // Only initial
        _ => current
    };

    private enum LoopState
    {
        Incomplete,
        Complete,
        False
    }
}
