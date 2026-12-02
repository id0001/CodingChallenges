using CodingChallenge.Utilities.Attributes;

namespace AdventOfCode2026.Challenges;

[Challenge(2)]
public class Challenge02
{
    private const string Sequence = "roygbv";

    [Part(1, "3527")]
    public string Part1(string input)
    {
        int distance = 0;
        char current = 'r';

        var distances = new Dictionary<(char, char), int>();
        for (var y = 0; y < Sequence.Length; y++)
        {
            for (var x = 0; x < Sequence.Length; x++)
            {
                int n = (y + x + 1) % 6;
                distances.Add((Sequence[y], Sequence[n]), x + 1);
            }
        }

        foreach (var c in input)
        {
            distance += distances[(current, c)];
            current = c;
        }

        return distance.ToString();
    }

    [Part(2, "5851")]
    public string Part2(string input)
    {
        var program = input.CountBy(x => x).ToDictionary();

        int distance = 0;
        char current = 'r';
        while (program.Any(x => x.Value > 0))
        {
            for (var y = 6; y > 1; y--)
            {
                var next = Sequence[(Sequence.IndexOf(current) + y) % 6];
                if (program.GetValueOrDefault(next, 0) > 0)
                {
                    distance += y;
                    program[next]--;
                    current = next;
                    break;
                }
            }
        }

        return distance.ToString();
    }
}
