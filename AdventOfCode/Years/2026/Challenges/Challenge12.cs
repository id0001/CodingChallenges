using CodingChallenge.Utilities;
using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Collections;
using CodingChallenge.Utilities.Collections.Graphs;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2026.Challenges;

[Challenge(12)]
public class Challenge12
{
    [Part(1, "960368508048404")]
    public string Part1(string input)
    {
        var rooms = ParseInput(input);

        var distanceTable = GetMundaneDistances(rooms);
        for (var i = 0; i < 9; i++)
            distanceTable = GetDistanceTableForTemplate(rooms, distanceTable);

        return distanceTable['T'][(new Point2(0, rooms['T'].Template.Height / 2), new Point2(rooms['T'].Template.Width - 1, rooms['T'].Template.Height / 2))].ToString();
    }

    private static Dictionary<char, Dictionary<(Point2, Point2), long>> GetDistanceTableForTemplate(Dictionary<char, Room> rooms, Dictionary<char, Dictionary<(Point2, Point2), long>> distances)
    {
        var result = new Dictionary<char, Dictionary<(Point2, Point2), long>>();
        foreach (var (_, room) in rooms)
        {
            var graph = new WeightedGraph<Point2, long>();
            result[room.Id] = new Dictionary<(Point2, Point2), long>();

            int width = room.Template.Width;
            int height = room.Template.Height;

            for (var y = 0; y < room.Template.Height; y++)
            {
                for (var x = 0; x < room.Template.Width; x++)
                {
                    var p = new Point2(x, y);
                    var offset = new Point2(x * width, y * width);

                    var c = room.Template[p];

                    var top = new Point2(room.Template.Width / 2, 0) + offset;
                    var right = new Point2(room.Template.Width - 1, room.Template.Height / 2) + offset;
                    var bottom = new Point2(room.Template.Width / 2, room.Template.Height - 1) + offset;
                    var left = new Point2(0, room.Template.Height / 2) + offset;

                    foreach (var (key, value) in distances[c])
                        graph.AddEdge(key.Item1 + offset, key.Item2 + offset, value);

                    if (y > 0)
                        graph.AddEdge(top, top.Up, 1);

                    if (x < width - 1)
                        graph.AddEdge(right, right.Right, 1);

                    if (y < height - 1)
                        graph.AddEdge(bottom, bottom.Down, 1);

                    if (x > 0)
                        graph.AddEdge(left, left.Left, 1);
                }
            }

            var vl = new Point2(0, (room.Template.Height * room.Template.Height) / 2);
            var vt = new Point2((room.Template.Width * room.Template.Width) / 2, 0);
            var vr = new Point2(room.Template.Width * room.Template.Width - 1, (room.Template.Height * room.Template.Height) / 2);
            var vb = new Point2((room.Template.Width * room.Template.Width) / 2, room.Template.Height * room.Template.Height - 1);
            var vertices = new List<Point2> { vl, vt, vr, vb };

            if(graph.Dijkstra().TryCost(vl, vt, out var cost1))
                result[room.Id].Add((new Point2(0, height/2), new Point2(width/2, 0)), cost1);

            if(graph.Dijkstra().TryCost(vt, vr, out var cost2))
                result[room.Id].Add((new Point2(width / 2, 0), new Point2(width - 1, height / 2)), cost2);

            if(graph.Dijkstra().TryCost(vr, vb,out var cost3))
                result[room.Id].Add((new Point2(width - 1, height / 2), new Point2(width / 2, height - 1)), cost3);

            if(graph.Dijkstra().TryCost(vb, vl, out var cost4))
                result[room.Id].Add((new Point2(width / 2, height - 1), new Point2(0, height / 2)), cost4);

            if(graph.Dijkstra().TryCost(vl, vr, out var cost5))
                result[room.Id].Add((new Point2(0, height / 2), new Point2(width - 1, height / 2)), cost5);

            if(graph.Dijkstra().TryCost(vt, vb, out var cost6))
                result[room.Id].Add((new Point2(width / 2, 0), new Point2(width / 2, height - 1)), cost6);
        }

        return result;
    }

    private static Dictionary<char, Dictionary<(Point2, Point2), long>> GetMundaneDistances(Dictionary<char, Room> rooms)
    {
        var result = new Dictionary<char, Dictionary<(Point2, Point2), long>>();


        foreach (var room in rooms.Values)
        {
            result.Add(room.Id, new Dictionary<(Point2, Point2), long>());
            var bfs = Graph.Implicit<Point2>(v => GetMundaneAdjacent(room.Mundane, v)).Bfs();
            var vertices = room.Mundane.Bounds.Border.Where(x => room.Mundane[x] == '.').ToList();

            foreach (var pair in vertices.Combinations(2))
            {
                if (bfs.TryShortestPath(pair[0], pair[1], out var path))
                    result[room.Id].Add((pair[0], pair[1]), path.Length - 1);
            }
        }

        return result;
    }

    private static IEnumerable<(Point2, Point2)> GetMundaneAdjacent(Grid2<char> grid, Point2 current) => current
        .GetNeighbors()
        .Where(n => grid.Bounds.Contains(n) && grid[n] == '.')
        .Select(n => (current, n));

    private static IEnumerable<(TemplateLocation, TemplateLocation)> GetTemplateAdjacent(Grid2<char> grid, Dictionary<char, Dictionary<(Point2, Point2), int>> distanceTable, TemplateLocation current)
    {
        var distances = distanceTable[grid[current.Position]];
        var edges = distances.Where(x => x.Key.Item1 == current.Side);

        foreach (var edge in edges)
        {
            var next = new TemplateLocation(edge.Key.Item2, current.Position);
            yield return (current, next);
        }
    }

    private static Dictionary<char, Room> ParseInput(string input)
    {
        var rooms = input.Paragraphs(3).ToList();
        var result = new Dictionary<char, Room>();

        foreach (var room in rooms)
        {
            var parts = room.Paragraphs().ToList();
            var id = parts[0].Extract<char>(@"Room ""(\w)"":");
            var template = parts[1].ToGrid();
            var mundane = parts[2].ToGrid();
            result.Add(id, new Room(id, template, mundane));
        }

        return result;
    }


    private sealed record Room(char Id, Grid2<char> Template, Grid2<char> Mundane);

    private sealed record TemplateLocation(Point2 Position, Point2 Side);
}
