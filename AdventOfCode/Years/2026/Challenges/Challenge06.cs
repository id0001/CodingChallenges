using CodingChallenge.Utilities;
using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Collections.Graphs;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2026.Challenges;

[Challenge(6)]
public class Challenge06
{
    [Part(1, "1657")]
    public string Part1(string input)
    {
        var graph = new Graph<int>();
        foreach (var line in input.Lines())
        {
            var split = line.SplitBy("-");
            var id = split[0].As<int>();
            var edges = split[1].SplitBy(",").Select(x => x.As<int>()).ToList();
            graph.AddVertex(id);
            foreach (var edge in edges)
                graph.AddEdge(id, edge);
        }

        var corners = graph.Vertices.Where(x => graph.OutEdges(x).Count() == 2).ToList();
        foreach (var vertex in graph.Vertices.Except(corners))
        {
            var c1 = graph.Bfs().Distance(vertex, corners[0]);
            var c2 = graph.Bfs().Distance(vertex, corners[1]);
            if (c1 != c2)
                continue;

            var c3 = graph.Bfs().Distance(vertex, corners[2]);
            var c4 = graph.Bfs().Distance(vertex, corners[3]);
            if (c3 != c4)
                continue;

            if (c3 != c1 || c4 != c2 || c3 != c2 || c4 != c1)
                continue;

            return vertex.ToString();
        }

        throw new InvalidOperationException("No solution found.");
    }

    [Part(2, "30,40")]
    public string Part2(string input)
    {
        var graph = new Graph<int>();
        foreach (var line in input.Lines())
        {
            var split = line.SplitBy("-");
            var id = split[0].As<int>();
            var edges = split[1].SplitBy(",").Select(x => x.As<int>()).ToList();
            graph.AddVertex(id);
            foreach (var edge in edges)
                graph.AddEdge(id, edge);
        }

        var p1 = new Point2(47, 30);
        var p2 = new Point2(29, 59);
        var p3 = new Point2(56, 35);

        var d1 = graph.Bfs().Distance(1, 2026);
        var d2 = graph.Bfs().Distance(2, 2026);
        var d3 = graph.Bfs().Distance(3, 2026);

        var candidateSet1 = p1.ManhattanBorder(d1).ToHashSet();
        var candidateSet2 = p2.ManhattanBorder(d2).ToHashSet();
        var candidateSet3 = p3.ManhattanBorder(d3).ToHashSet();

        var candidates = candidateSet1.Intersect(candidateSet2).Intersect(candidateSet3).ToHashSet();

        var candidateIds1 = graph.Bfs().Distances(1).Where(d => d.Value == d1).Select(d => d.Key);
        var candidateIds2 = graph.Bfs().Distances(2).Where(d => d.Value == d2).Select(d => d.Key);
        var candidateIds3 = graph.Bfs().Distances(3).Where(d => d.Value == d3).Select(d => d.Key);

        var candidateIds = candidateIds1.Intersect(candidateIds2).Intersect(candidateIds3).ToHashSet();

        var corners = graph.Vertices.Where(x => graph.OutDegrees(x) == 2).ToList();
        var id4 = corners.First(c => graph.Bfs().Distance(c, candidateIds.First()) != graph.Bfs().Distance(c, candidateIds.Second()));

        var d14 = graph.Bfs().Distance(1, id4);
        var d24 = graph.Bfs().Distance(2, id4);
        var d34 = graph.Bfs().Distance(3, id4);

        var candidateSet14 = p1.ManhattanBorder(d14).ToHashSet();
        var candidateSet24 = p2.ManhattanBorder(d24).ToHashSet();
        var candidateSet34 = p3.ManhattanBorder(d34).ToHashSet();

        var candidatesFromCorner = candidateSet14.Intersect(candidateSet24).Intersect(candidateSet34).ToList();

        foreach (var cor in candidatesFromCorner)
        {
            foreach (var pos in candidates)
            {
                if (Point2.ManhattanDistance(pos, cor) == graph.Bfs().Distance(id4, 2026))
                    return pos.ToString();
            }
        }

        throw new InvalidOperationException("No solution found.");
    }
}
