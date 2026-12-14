using CodingChallenge.Utilities.Collections.Graphs.Algorithms;
using CodingChallenge.Utilities.Exceptions;
using System.Numerics;

namespace CodingChallenge.Utilities.Extensions
{
    public static partial class AStarExtensions
    {
        extension<TVertex, TNumber>(AStarAlgorithm<TVertex, TNumber> source)
            where TVertex : notnull, IEquatable<TVertex>
            where TNumber : IBinaryInteger<TNumber>
        {
            public TNumber Cost(TVertex from, TVertex to)
            => Cost(source, from, c => c.Equals(to));

            public TNumber Cost(TVertex from, Func<TVertex, bool> isFinished)
            {
                if (!TryCost(source, from, isFinished, out var cost))
                    throw new PathNotFoundException();

                return cost;
            }

            public bool TryCost(TVertex from, TVertex to, out TNumber cost)
                => TryCost(source, from, c => c.Equals(to), out cost);

            public bool TryCost(TVertex from, Func<TVertex, bool> isFinished, out TNumber cost)
            {
                ArgumentNullException.ThrowIfNull(source);
                ArgumentNullException.ThrowIfNull(isFinished);

                PriorityQueue<TVertex, TNumber> queue = new([(from, TNumber.Zero)]);
                Dictionary<TVertex, TNumber> costSoFar = new() { { from, TNumber.Zero } };

                while (queue.Count > 0)
                {
                    var currentVertex = queue.Dequeue();

                    if (isFinished(currentVertex))
                    {
                        cost = costSoFar[currentVertex];
                        return true;
                    }

                    foreach (var nextEdge in source.OutEdges(currentVertex))
                    {
                        var newCost = costSoFar[currentVertex] + nextEdge.Weight;
                        if (!costSoFar.ContainsKey(nextEdge.Target) || newCost < costSoFar[nextEdge.Target])
                        {
                            costSoFar[nextEdge.Target] = newCost;
                            queue.Enqueue(nextEdge.Target, newCost + source.Heuristic(nextEdge.Target));
                        }
                    }
                }

                cost = -TNumber.One;
                return false;
            }
        }
    }
}
