using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2020.Challenges;

[Challenge(18)]
public class Challenge18
{
    [Part(1, "6811433855019")]
    public string Part1(string input)
    {
        var lowestPrecedence = new HashSet<char>();
        return input.Lines().Sum(line => Evaluate(line, lowestPrecedence)).ToString();
    }

    [Part(2, "129770152447927")]
    public string Part2(string input)
    {
        var lowestPrecedence = new HashSet<char> { '*' };
        return input.Lines().Sum(line => Evaluate(line, lowestPrecedence)).ToString();
    }

    private static long Evaluate(string expression, IReadOnlySet<char> lowestPrecedence)
    {
        var trimmed = expression.Trim();
        var bracketCount = 0;
        var operatorIndex = -1;

        // Search the expression for an operator.
        for (var i = trimmed.Length - 1; i >= 0; i--)
        {
            var c = trimmed[i];
            switch (c)
            {
                case '(':
                    bracketCount--;
                    break;
                case ')':
                    bracketCount++;
                    break;
                case '+' when bracketCount == 0:
                    operatorIndex = i;
                    break;
                case '*' when bracketCount == 0:
                    operatorIndex = i;
                    break;
                default:
                    break;
            }

            if (operatorIndex >= 0 && (lowestPrecedence.Count == 0 || lowestPrecedence.Contains(trimmed[operatorIndex])))
                break;
        }

        if (operatorIndex >= 0)
        {
            return trimmed[operatorIndex] switch
            {
                '+' => Evaluate(trimmed[..operatorIndex], lowestPrecedence) + Evaluate(trimmed[(operatorIndex + 1)..], lowestPrecedence),
                '*' => Evaluate(trimmed[..operatorIndex], lowestPrecedence) * Evaluate(trimmed[(operatorIndex + 1)..], lowestPrecedence),
                _ => throw new InvalidOperationException($"Unexpected operator '{trimmed[operatorIndex]}'")
            };
        }

        // Evaluate expressions around operators and execute on the values.
        if (trimmed.StartsWith("(") && trimmed.EndsWith(")"))
            return Evaluate(trimmed[1..^1], lowestPrecedence);

        return long.Parse(trimmed);
    }
}
