using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2026.Challenges;

[Challenge(8)]
public class Challenge08
{
    [Part(1, "qrchgnvjnqjhgnqr")]
    public string Part1(string input)
    {
        var (seed, start, length) = ParseInput(input);

        var value = seed;
        var passwordLength = value.Length;
        var n = 0;
        for (n = 0; ; n++)
        {
            value = Step(value, n);
            passwordLength += n + 1;

            if (passwordLength >= start + length)
                break;
        }

        start = start - n - 2;
        return value[start..(start + length)];
    }

    [Part(2, "hgqnvjrchhjqrchg")]
    public string Part2(string input)
    {
        var (seed, start, length) = ParseInput(input);
        long offset = 100_000_000_000_000L;
        long ustart = start + offset;
        long end = ustart + length;

        long steps = 0;
        long passwordLength = seed.Length;

        while (passwordLength <= end)
        {
            passwordLength += steps;
            steps++;
        }

        return Enumerable.Range(0, length).Select(i => GetCharAt(ustart + i, seed, steps)).ToArray().AsString();
    }

    private static char GetCharAt(long position, string seed, long steps)
    {
        for (var n = steps - 1; n >= 0; n--)
        {
            long length = (seed.Length + (n * (n - 1) / 2)) - 1;
            position = position < length
                ? position + 1 
                : n - (position - length);
        }

        return seed[(int)position];
    }

    private string Step(string value, int n)
    {
        string take = value[..(n + 1)];
        return value[1..] + take.Reverse();
    }

    private static (string Seed, int Start, int Length) ParseInput(string input) => input
        .Lines()
        .Transform(lines => (
            lines.First().Extract<string>(@"Seed: (.+)"),
            lines.Second().Extract<int>(@"Password start: (\d+)"),
            lines.Third().Extract<int>(@"Password length: (\d+)")
        ));
}
