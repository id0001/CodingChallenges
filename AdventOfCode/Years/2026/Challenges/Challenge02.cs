using CodingChallenge.Utilities.Attributes;
using System.Collections.Immutable;

namespace AdventOfCode2026.Challenges;

[Challenge(2)]
public class Challenge02
{
    private const string Sequence = "roygbv";
    private static readonly ImmutableDictionary<char, int> SequenceIndex = Sequence.Select((c, i) => (c, i)).ToImmutableDictionary(x => x.c, x => x.i);

    [Part(1, "3527")]
    public string Part1(string input) => CalculateDistance(input);

    [Part(2, "5851")]
    public string Part2(string input) => CalculateDistance(input.OrderByDescending(c => SequenceIndex[c] == 0 ? Sequence.Length : SequenceIndex[c]));

    private static string CalculateDistance(IEnumerable<char> input) => input
            .Aggregate((Distance: 0, Current: 'r'), (acc, next) => (acc.Distance + GetDistance(acc.Current, next), next))
            .Distance
            .ToString();

    private static int GetDistance(char from, char to) => ((SequenceIndex[to] - SequenceIndex[from] + 5) % 6) + 1;
}
