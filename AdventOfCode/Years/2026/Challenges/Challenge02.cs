using CodingChallenge.Utilities.Attributes;

namespace AdventOfCode2026.Challenges;

[Challenge(2)]
public class Challenge02
{
    private const string Sequence = "roygbv";
    private static readonly Dictionary<char, int> SequenceIndex = Sequence.Select((c, i) => (c, i)).ToDictionary(x => x.c, x => x.i);

    [Part(1, "3527")]
    public string Part1(string input) => input
        .Aggregate((Distance: 0, Current: 'r'), (acc, next) => (acc.Distance + GetDistance(acc.Current, next), next))
        .Distance
        .ToString();

    [Part(2, "5851")]
    public string Part2(string input) => SortByDistanceDescending(input.ToCharArray())
        .Aggregate((Distance: 0, Current: 'r'), (acc, next) => (acc.Distance + GetDistance(acc.Current, next), next))
        .Distance
        .ToString();


    private static char[] SortByDistanceDescending(char[] sequence)
    {
        char[] copy = new char[sequence.Length];
        Array.Copy(sequence, copy, sequence.Length);

        const int maxDistance = 6;

        for (var i = 0; i < copy.Length; i++)
        {
            int furthestDistance = 0;
            for (var j = i + 1; j < copy.Length; j++)
            {
                var distance = GetDistance(copy[i], copy[j]);
                if (distance > furthestDistance)
                {
                    furthestDistance = distance;
                    (copy[i + 1], copy[j]) = (copy[j], copy[i + 1]);

                    if (furthestDistance == maxDistance)
                        break;
                }
            }
        }

        return copy;
    }

    private static int GetDistance(char from, char to)
    {
        var dist = (SequenceIndex[to] - SequenceIndex[from] + 6) % 6;
        return dist == 0 ? 6 : dist;
    }
}
