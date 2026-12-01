using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2026.Challenges;

[Challenge(1)]
public class Challenge01
{
    [Part(1, "206750750")]
    public string Part1(string input) => input
        .Lines(line => line.As<int>())
        .GroupBy(n => n)
        .OrderByDescending(x => x.Count())
        .Select(x => x.Key)
        .Take(3)
        .Product()
        .ToString();

    [Part(2, "25145320")]
    public string Part2(string input) => input
        .Lines(line => line.As<int>())
        .GroupBy(n => n)
        .OrderBy(x => x.Count())
        .Select(x => x.Key)
        .Take(3)
        .Product()
        .ToString();
}
