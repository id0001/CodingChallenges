using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Extensions;
using CodingChallenge.Utilities.Mathematics;
using System.Numerics;

namespace AdventOfCode2020.Challenges;

[Challenge(16)]
public class Challenge16
{
    [Part(1, "23115")]
    public string Part1(string input)
    {
        var (rules, myTicket, nearbyTickets) = ParseInput(input);

        var invalid = 0;
        foreach(var ticket in nearbyTickets)
        {
            foreach(var n in ticket)
            {
                if(rules.Any(rule => rule.Contains(n)))
                    continue;

                invalid += n;
                break;
            }
        }

        return invalid.ToString();
    }

    [Part(2, "239727793813")]
    public string Part2(string input)
    {
        var (rules, myTicket, nearbyTickets) = ParseInput(input);

        var validTickets = GetValidTickets(nearbyTickets, rules).ToList();
        var matrix = new int[20];

        for(var y =0; y < 20; y++)
        {
            for(var x = 0; x < 20; x++)
            {
                if (rules[y].IsSupersetOf(validTickets.Select(ticket => ticket[x])))
                    matrix[y] += 1 << x;
            }
        }

        var order = new int[20];
        var found = 0;
        var mask = (1 << 20) - 1;
        while(found < 20)
        {
            for(var y = 0; y < matrix.Length; y++)
            {
                if (NumberTheory.IsPowerOfTwo(matrix[y] & mask))
                {
                    var o = InversePow(matrix[y] & mask);
                    order[y] = o;
                    found++;
                    mask -= 1 << o;
                }
            }
        }

        return Enumerable.Range(0, 6).Select(i => (long)myTicket[order[i]]).Product().ToString();
    }

    private static int InversePow(int n) => (int)(Math.Log(n) / Math.Log(2));

    private static IEnumerable<int[]> GetValidTickets(IEnumerable<int[]> ticket, Rule[] rules) => ticket.Where(t => t.All(n => rules.Any(rule => rule.Contains(n))));

    private static (Rule[] Rules, int[] MyTicket, int[][] NearbyTickets) ParseInput(string input)
    {
        var sections = input.Paragraphs().ToArray();

        // rules
        var rules = sections[0].Lines().Select(line =>
        {
            var (s1, e1, s2, e2) = line.Extract<int, int, int, int>(@".+: (\d+)-(\d+) or (\d+)-(\d+)");
            return new Rule(new Range(s1, e1), new Range(s2, e2));
        }).ToArray();

        // Ticket
        var ticket = sections[1].Lines().Second().SplitBy<int>(",").ToArray();
        
        // Nearby
        var nearby = sections[2].Lines().Skip(1).Select(line => line.SplitBy<int>(",").ToArray()).ToArray();

        return (rules, ticket, nearby);
    }

    private sealed record Rule(Range A, Range B)
    {
        public bool Contains(int value) => A.Contains(value) || B.Contains(value);

        public bool IsSupersetOf(IEnumerable<int> values) => values.All(Contains);
    }

    private sealed record Range(int Min, int Max)
    {
        public bool Contains(int value) => value >= Min && value <= Max;
    }
}
