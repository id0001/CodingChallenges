using CodingChallenge.Utilities;
using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Collections;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2026.Challenges;

[Challenge(11)]
public class Challenge11
{
    [Part(1, "1997740")]
    public string Part1(string input)
    {
        long acc = 2026;
        foreach (var operation in input.Lines(ParseLine))
            acc = operation.Apply(acc);

        return acc.ToString();
    }

    [Part(2, "217035305109676")]
    public string Part2(string input)
    {
        var ranges = new List<Range<long>> { new Range<long>(2026, 2026) };
        foreach (var operation in input.Lines(ParseLine).Reverse())
        {
            var condition = operation.Condition;
            var prevRanges = new List<Range<long>>();

            foreach (var range in ranges.ToList())
            {
                long prevStart;
                long prevEnd;

                switch (operation.Symbol)
                {
                    case '+': // acc = acc + value
                        prevStart = range.Start - operation.Value;
                        prevEnd = range.End - operation.Value;
                        break;
                    case '-': // acc = value - acc
                        prevStart = operation.Value - range.End;
                        prevEnd = operation.Value - range.Start;
                        break;
                    default:
                        throw new NotImplementedException(operation.Symbol.ToString());
                }

                if (condition is not null)
                {
                    switch (condition.Symbol)
                    {
                        case '>':
                        {
                            var minEnd = Math.Min(range.End, condition.Value);
                            var maxStart = Math.Max(prevStart, condition.Value + 1);

                            if (range.Start <= minEnd)
                                prevRanges.Add(new Range<long>(range.Start, minEnd));
                            if (maxStart <= prevEnd)
                                prevRanges.Add(new Range<long>(maxStart, prevEnd));
                            break;
                        }
                        case '<':
                        {
                            var maxStart = Math.Max(range.Start, condition.Value);
                            var minEnd = Math.Min(prevEnd, condition.Value - 1);
                            if (maxStart <= range.End)
                                prevRanges.Add(new Range<long>(maxStart, range.End));
                            if (prevStart <= minEnd)
                                prevRanges.Add(new Range<long>(prevStart, minEnd));
                            break;
                        }
                        default:
                            throw new NotImplementedException(condition.Symbol.ToString());
                    }

                    continue;
                }

                if (prevStart <= prevEnd)
                    prevRanges.Add(new Range<long>(prevStart, prevEnd));
            }

            ranges = Compact(prevRanges);
        }

        return ranges.Sum(r => r.Count).ToString();
    }

    private static List<Range<long>> Compact(List<Range<long>> ranges)
    {
        ranges = ranges.OrderBy(r => r.Start).Distinct().ToList();
        var result = new List<Range<long>>();
        var range = ranges[0];
        for (var i = 1; i < ranges.Count; i++)
        {
            if (ranges[i].Start <= range.End + 1)
                range = new Range<long>(range.Start, ranges[i].End);
            else
            {
                result.Add(range);
                range = ranges[i];
            }
        }

        result.Add(range);
        return result;
    }

    private static Operation ParseLine(string line)
    {
        var parts = line.SplitBy("if");
        var condition = parts.Length == 2
            ? parts
                .Second()
                .Extract<char, long>(@"acc ([><]) (-?\d+)")
                .Transform(x => new Condition(x.First, x.Second))
            : null;

        if (parts.First().TryExtract<long>(@"acc = acc \+ (-?\d+)", out var l))
            return new Operation('+', l, condition);

        l = parts.First().Extract<long>(@"acc = (-?\d+) - acc");
        return new Operation('-', l, condition);
    }

    private sealed record Condition(char Symbol, long Value)
    {
        public bool Apply(long acc) => Symbol switch
        {
            '>' => acc > Value,
            '<' => acc < Value,
            _ => throw new NotImplementedException()
        };
    }

    private sealed record Operation(char Symbol, long Value, Condition? Condition)
    {
        public long Apply(long acc) => (Symbol, Condition?.Apply(acc) ?? true) switch
        {
            ('+', true) => acc + Value,
            ('-', true) => Value - acc,
            (_, false) => acc,
            _ => throw new NotImplementedException()
        };
    }
}