using CodingChallenge.Utilities;
using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Collections;
using CodingChallenge.Utilities.Extensions;
using Spectre.Console;

namespace AdventOfCode2026.Challenges;

[Challenge(9)]
public class Challenge09
{
    [Part(1, "8048844179")]
    public string Part1(string input)
    {
        var board = new Board(input.ToGrid(), false);
        return board.GetCost().ToString();
    }

    private static void EnqueueNeighbors(Queue<Point2> queue, IGrid2<char> grid, Point2 p)
    {
        foreach (var neighbor in p.GetNeighbors())
        {
            if (grid.Bounds.Contains(neighbor) && grid[neighbor] == '.')
                queue.Enqueue(neighbor);
        }
    }

    [Part(2, "8753653269")]
    public string Part2(string input)
    {
        var board = new Board(input.ToGrid(), true);
        return board.GetCost().ToString();
    }

    private class Board
    {
        private static readonly Dictionary<char, HashSet<Face>> AdjacentConnectionMap = new()
        {
            { '|', [Face.Up, Face.Down] },
            { '-', [Face.Left, Face.Right] },
            { 'F', [Face.Down, Face.Right] },
            { '7', [Face.Left, Face.Down] },
            { 'L', [Face.Up, Face.Right] },
            { 'J', [Face.Left, Face.Up] }
        };

        private static readonly Dictionary<HashSet<Point2>, char> ConnectionTraceMap = new()
        {
            { [ new Point2(0,-1), new Point2(0,1) ],  '|' },
            { [ new Point2(-1,0), new Point2(1,0) ],  '-' },
            { [ new Point2(0,1), new Point2(1,0) ],  'F' },
            { [ new Point2(-1,0), new Point2(0,1) ],  '7' },
            { [ new Point2(0,-1), new Point2(1,0) ],  'L' },
            { [ new Point2(0,-1), new Point2(-1,0) ],  'J' }
        };

        private readonly Dictionary<Point2, HashSet<Point2>> _strongConnections = new();
        private readonly Dictionary<Point2, HashSet<Point2>> _weakConnections = new();
        private readonly DisjointSet<Point2> _loops = new();
        private readonly Queue<Point2> _pending = new();

        public Board(Grid2<char> grid, bool singleLoop)
        {
            var active = grid.Where(x => x.Value != '#').Select(x => x.Key).ToHashSet();

            foreach (var current in active)
            {
                _strongConnections[current] = []; // Initialize with empty sets
                _weakConnections[current] = current.GetNeighbors().Where(active.Contains).ToHashSet(); // Initialize with neighboring positions
                _loops.MakeSet(current); // Create a separate loop set for each position
                _pending.Enqueue(current); // Add position to pending queue for processing
            }

            // For each predetermined connection in the grid, set these in the closed map and remove them from the open map
            foreach (var current in active)
            {
                if (AdjacentConnectionMap.TryGetValue(grid[current], out var facing))
                {
                    var neighbors = facing.Select(f => current + Point2.GetDirection(f)).ToHashSet();
                    foreach (var neighbor in neighbors)
                        Connect(current, neighbor);
                }
            }

            do
            {
                while (_pending.TryDequeue(out var current))
                    TryMakeConnections(current);

                if (singleLoop)
                {
                    foreach (var current in active)
                        PreventMultipleLoops(current);
                }

            } while (_pending.Count > 0);
        }

        public long GetCost() => _strongConnections.Where(x => GetCharAt(x.Key) != '.').Sum(x => GetCost(x.Key, GetCharAt(x.Key)));

        private void TryMakeConnections(Point2 current)
        {
            var strongCount = _strongConnections[current].Count;
            var weakCount = _weakConnections[current].Count;

            if (strongCount == 2)
            {
                // The position is fully connected, so remove all open connections to prevent further connections
                foreach (var neighbor in _weakConnections[current].ToArray())
                    Reduce(current, neighbor);
            }
            else if (strongCount + weakCount <= 2)
            {
                // The position can only connect to the remaining open connections, so connect to all of them
                foreach (var neighbor in _weakConnections[current].ToArray())
                    Connect(current, neighbor);
            }
        }

        private void PreventMultipleLoops(Point2 current)
        {
            // If any of the open connections are already connected in the loop set, then they cannot be connected to prevent multiple loops
            foreach (var neighbor in _weakConnections[current].Where(n => _loops.AreConnected(current, n)).ToArray())
                Reduce(current, neighbor);
        }

        private void Connect(Point2 a, Point2 b)
        {
            // Remove the positions from the weak map
            _weakConnections[a].Remove(b);
            _weakConnections[b].Remove(a);

            // Add the positions in the strong map
            _strongConnections[a].Add(b);
            _strongConnections[b].Add(a);

            // Union the positions in the loop set to indicate they are connected
            _loops.Union(a, b);

            // Enqueue the positions for further processing
            _pending.Enqueue(a);
            _pending.Enqueue(b);
        }

        private void Reduce(Point2 a, Point2 b)
        {
            // Remove the positions from the weak map
            _weakConnections[a].Remove(b);
            _weakConnections[b].Remove(a);

            // Enqueue the positions for further processing
            _pending.Enqueue(a);
            _pending.Enqueue(b);
        }

        private char GetCharAt(Point2 p)
        {
            var directions = _strongConnections[p].Select(n => n - p).ToHashSet();
            return ConnectionTraceMap
                .Where(x => x.Key.SetEquals(directions))
                .Select(x => x.Value).DefaultIfEmpty('.')
                .FirstOrDefault();
        }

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
    }
}
