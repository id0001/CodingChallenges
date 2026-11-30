using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Extensions;
using CodingChallenge.Utilities.Mathematics;

namespace AdventOfCode2020.Challenges;

[Challenge(13)]
public class Challenge13
{
    [Part(1, "4782")]
    public string Part1(string input)
    {
        var (earliestDeparture, offsets) = ParseInput(input);

        var ordered = offsets
            .Keys
            .ToDictionary(kv => kv, kv => (int)(Math.Ceiling(earliestDeparture / (double)kv) * kv))
            .OrderBy(kv => kv.Value)
            .ToArray();

        return (ordered[0].Key * (ordered[0].Value - earliestDeparture)).ToString();
    }

    [Part(2, "1118684865113056")]
    public string Part2(string input)
    {
        var (earliestDeparture, offsets) = ParseInput(input);
        var moduli = offsets.Keys.ToArray();
        var remainders = offsets.Select(kv => kv.Key - kv.Value).ToArray();
        return NumberTheory.ChineseRemainderTheorem(moduli, remainders).ToString();
    }

    private static (long EarliestDeparture, Dictionary<long, long> Offsets) ParseInput(string input)
    {
        var lines = input.Lines().ToArray();
        var earliestDeparture = lines[0].As<long>();
        var offsets = new Dictionary<long, long>();

        var offset = 0;
        foreach (var s in lines[1].SplitBy(","))
        {
            if (s != "x")
            {
                offsets.Add(s.As<long>(), offset);
            }

            offset++;
        }

        return (earliestDeparture, offsets);
    }
}
