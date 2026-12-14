using System.Numerics;

namespace CodingChallenge.Utilities.Collections.Graphs.Algorithms
{
    public sealed record AStarAlgorithm<TVertex, TNumber>(Func<TVertex, IEnumerable<(TVertex Source, TVertex Target, TNumber Weight)>> OutEdges, Func<TVertex, TNumber> Heuristic)
        where TVertex : notnull, IEquatable<TVertex>
        where TNumber : IBinaryInteger<TNumber>;
}
