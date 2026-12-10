using CodingChallenge.Utilities;
using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Collections;
using CodingChallenge.Utilities.Collections.Graphs;
using CodingChallenge.Utilities.Collections.Immutable;
using CodingChallenge.Utilities.Extensions;
using System.Collections.Immutable;

namespace AdventOfCode2026.Challenges;

[Challenge(10)]
public class Challenge10
{
    [Part(1, "46134067200")]
    public string Part1(string input)
    {
        var grids = input.Paragraphs().Select(p => p.ToGrid()).ToArray();
        return grids.Select(RunGrid).Product().ToString();
    }

    [Part(2, "951400800")]
    public string Part2(string input)
    {
        var grids = input.Paragraphs().Select(p => p.ToGrid()).ToArray();
        var costs = grids.Select(RunGrid2).ToArray();
        return costs.Product().ToString();
    }

    private static long RunGrid(Grid2<char> grid)
    {
        var start = new State(FindRobots(grid), 0);
        var shelters = FindShelters(grid);

        return Graph.Implicit<State>(c => GetAjacent(grid, c)).Bfs().Distance(start, s => IsFinished(s.Robots, shelters));
    }

    private static long RunGrid2(Grid2<char> grid)
    {
        var robots = FindRobots(grid);
        var start = new State(robots, 0);
        var shelters = FindShelters2(grid);
        var minDistances = GetMinDistances(grid, shelters);

        var res = Graph.Implicit<State, int>(c => GetAjacent2(grid, c)).AStar(s => GetHeuristic(minDistances, s)).ShortestPath(start, s => IsFinished(s.Robots, shelters));
        return res.Cost;
    }

    private static bool IsFinished(ImmutableValueArray<Point2> robots, Point2[] shelters) => robots.All(r => shelters.Contains(r));

    private static IEnumerable<(State, State)> GetAjacent(Grid2<char> grid, State state)
    {
        int i = state.Index;
        while (grid[state.Robots[i]] == 'S')
        {
            i = (i + 1).Mod(state.Robots.Count);
            if (i == state.Index)
                yield break; // All robots are in shelters
        }

        foreach (var neighbor in state.Robots[i].GetNeighbors().Where(n => grid[n] != '#' && !state.Robots.Contains(n)))
            yield return (state, state with { Robots = state.Robots.SetItem(i, neighbor), Index = i });
    }

    private static IEnumerable<(State, State, int)> GetAjacent2(Grid2<char> grid, State state)
    {
        foreach (var dir in Point2.Directions)
        {
            var robots = state.Robots;
            for (var i = 0; i < robots.Count; i++)
            {
                if (grid[robots[i] + dir] != '#')
                    robots = robots.SetItem(i, robots[i] + dir);
            }

            if (robots != state.Robots)
                yield return (state, state with { Robots = robots }, 1);
        }
    }

    private static int GetHeuristic(Dictionary<Point2, int> distances, State state) => state.Robots.Max(r => distances[r]);

    private static Point2[] FindShelters2(Grid2<char> grid)
    {
        var start = new State(FindRobots(grid), 0);
        var shelters = FindShelters(grid);

        return Graph.Implicit<State>(c => GetAjacent(grid, c)).Bfs().ShortestPath(start, s => IsFinished(s.Robots, shelters)).Last().Robots.ToArray();
    }

    private static Dictionary<Point2, int> GetMinDistances(Grid2<char> grid, Point2[] shelters)
    {
        var walingGraph = Graph.Implicit<Point2>(p => p.GetNeighbors().Where(n => grid[n] != '#').Select(n => (p, n)));
        var shelterDistances = shelters.Select(s => walingGraph.Bfs().Distances(s)).ToArray();

        return shelterDistances
            .SelectMany(d => d)
            .GroupBy(kv => kv.Key)
            .ToDictionary(g => g.Key, g => g.Min(kv => kv.Value));
    }

    private static Point2[] FindRobots(Grid2<char> grid) => grid.Where(x => x.Value == '@').Select(x => x.Key).ToArray();

    private static Point2[] FindShelters(Grid2<char> grid) => grid.Where(x => x.Value == 'S').Select(x => x.Key).ToArray();

    private record State(ImmutableValueArray<Point2> Robots, int Index);
}
