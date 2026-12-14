using CodingChallenge.Utilities.Collections.Graphs;
using CodingChallenge.Utilities.Collections.Graphs.Algorithms;
using System.Numerics;

namespace CodingChallenge.Utilities.Extensions
{
    public static partial class GraphExtensions
    {
        extension<TVertex, TNumber>(IWeightedImplicitGraph<TVertex, TNumber> source)
            where TVertex : notnull, IEquatable<TVertex>
            where TNumber : IBinaryInteger<TNumber>
        {
            public AStarAlgorithm<TVertex, TNumber> AStar(Func<TVertex, TNumber> heuristic)
                => new AStarAlgorithm<TVertex, TNumber>(source.OutEdges, heuristic);

            public AStarAlgorithm<TVertex, TNumber> Dijkstra()
                => new AStarAlgorithm<TVertex, TNumber>(source.OutEdges, _ => TNumber.Zero);
        }

        extension<TVertex>(IImplicitGraph<TVertex> source)
            where TVertex : notnull, IEquatable<TVertex>
        {
            public BreadthFirstSearchAlgorithm<TVertex> Bfs()
            => new BreadthFirstSearchAlgorithm<TVertex>(source.OutEdges);

            public DepthFirstSearchAlgorithm<TVertex> Dfs()
                => new DepthFirstSearchAlgorithm<TVertex>(source.OutEdges);
        }

        extension<TVertex>(IWeightedExplicitGraph<TVertex, int> source)
            where TVertex : notnull, IEquatable<TVertex>
        {
            public FloydWarshallAlgorithm<TVertex> FloydWarshall()
            {
                ArgumentNullException.ThrowIfNull(source);

                var vertices = source.Vertices.ToList();
                var edges = vertices.SelectMany(source.OutEdges).ToList();
                return new FloydWarshallAlgorithm<TVertex>(vertices, edges);
            }
        }
    }
}
