using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2026.Challenges;

[Challenge(5)]
public class Challenge05
{
    private delegate int Operation(int number);

    [Part(1, "19096")]
    public string Part1(string input)
    {
        var operations = ParseInput(input).ToArray();

        var set = new HashSet<int>();
        foreach (var op1 in operations)
        foreach (var op2 in operations)
        foreach (var op3 in operations)
            set.Add(op3(op2(op1(0))));

        return set.Sum().ToString();
    }

    [Part(2, "40829482")]
    public string Part2(string input)
    {
        var operations = ParseInput(input).ToArray();
        
        var queue = new Queue<(int, Operation)>(operations.Select(op => (0, op)));
        var visited = new HashSet<int>();
        while (queue.Count > 0)
        {
            var (current, op) = queue.Dequeue();
            var next = op(current);
            
            // Don't follow paths that produce numbers already visited or numbers greater than 9999, as they are not valid.
            if (next > 9999 || !visited.Add(next))
                continue;

            foreach (var nextOp in operations)
                queue.Enqueue((next, nextOp));
        }

        return visited.Sum().ToString();
    }

    private static IEnumerable<Operation> ParseInput(string input)
    {
        foreach (var value in input.SplitBy(" "))
        {
            if (value.TryExtract<int>(@"\[(\d+)\]", out var a))
            {
                yield return number => Push(number, a);
                continue;
            }

            if (value.TryExtract(@"\[\*(\d+)\]", out a))
            {
                yield return number => Multiply(number, a);
                continue;
            }

            if (value.TryExtract(@"\[/(\d+)\]", out a))
            {
                yield return number => Divide(number, a);
                continue;
            }

            if (value.TryExtract(@"\[(\d+)->(\d+)\]", out char ca, out char cb))
            {
                yield return number => Replace(number, ca, cb);
                continue;
            }

            if (value == "[oct]")
            {
                yield return ToOctal;
                continue;
            }

            if (value == "[bksp]")
            {
                yield return Pop;
            }
        }
    }

    private static int Push(int value, int a) => value * 10 + a;
    private static int Multiply(int value, int a) => value * a;
    private static int Divide(int value, int a) => value / a;
    private static int Replace(int value, char a, char b) => value.ToString().Replace(a, b).As<int>();
    private static int ToOctal(int value) => Convert.ToInt32(Convert.ToString(value, 8));
    private static int Pop(int value) => value / 10;
}