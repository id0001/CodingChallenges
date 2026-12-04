using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Collections.Graphs;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2026.Challenges;

[Challenge(4)]
public class Challenge04
{
    [Part(1, "8052")]
    public string Part1(string input) => input
        .Lines(FindCycleLength)
        .Sum()
        .ToString();

    [Part(2, "1984")]
    public string Part2(string input) => input
        .Replace(Environment.NewLine, "")
        .Transform(FindCycleLength)
        .ToString();

    private static int FindCycleLength(string input)
    {
        outer: for (var i = 1; i <= input.Length; i++)
        {
            var pattern = input[..i].ToCharArray();
            for (var j = i; j < input.Length; j++)
            {
                if (pattern[j % pattern.Length] == '?' && input[j] != '?')
                    pattern[j % pattern.Length] = input[j];

                if (pattern[j % pattern.Length] != input[j] && input[j] != '?')
                    continue outer;
            }

            return pattern.Length;
        }

        return input.Length;
    }
}