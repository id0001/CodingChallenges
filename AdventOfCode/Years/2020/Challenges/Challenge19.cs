using CodingChallenge.Utilities;
using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Extensions;
using System.Text.RegularExpressions;

namespace AdventOfCode2020.Challenges;

[Challenge(19)]
public class Challenge19
{
    [Part(1, "272")]
    public string Part1(string input)
    {
        var (rules, messages) = ParseInput(input);
        var buildPattern = new Memoized<Dictionary<int, string>, int, string>(BuildPattern);
        var pattern = buildPattern.Invoke(rules, 0);
        return messages.Count(m => Regex.IsMatch(m, pattern)).ToString();
    }

    [Part(2, "374")]
    public string Part2(string input)
    {
        var (rules, messages) = ParseInput(input);
        rules[8] = "42 | 42 8";
        rules[11] = "42 31 | 42 11 31";

        var buildPattern = new Memoized<Dictionary<int, string>, int, string>(BuildPattern);
        var pattern = buildPattern.Invoke(rules, 0);
        return messages.Count(m => Regex.IsMatch(m, pattern)).ToString();
    }

    private static string BuildPattern(Memoized<Dictionary<int, string>, int, string> fn, Dictionary<int, string> rules, int key)
    {
        switch (rules[key])
        {
            case "\"a\"":
                return "a";
            case "\"b\"":
                return "b";
            default:
                break;
        }

        var orGroups = rules[key].SplitBy("|");
        for (var o = 0; o < orGroups.Length; o++)
        {
            switch (key)
            {
                case 8 when orGroups[o].Contains('8'):
                    {
                        var p42 = fn.Invoke(rules, 42);
                        orGroups[o] = $"{p42}+";
                        break;
                    }
                case 11 when orGroups[o].Contains("11"):
                    {
                        var p42 = fn.Invoke(rules, 42);
                        var p31 = fn.Invoke(rules, 31);
                        orGroups[o] = $"(?:{string.Join("|", Enumerable.Range(1, 10).Select(i => $"{p42}{{{i}}}{p31}{{{i}}}"))})";
                        break;
                    }
                default:
                    {
                        var parts = orGroups[o].Trim().SplitBy(" ");
                        for (var p = 0; p < parts.Length; p++)
                        {
                            var rule = int.Parse(parts[p].Trim());
                            parts[p] = fn.Invoke(rules, rule);
                        }

                        orGroups[o] = string.Concat(parts);
                        break;
                    }

            }
        }

        return key == 0 ? $"^{string.Join("|", orGroups)}$" : $"(?:{string.Join("|", orGroups)})";
    }

    private static (Dictionary<int, string>, string[]) ParseInput(string input)
    {
        var paragraphs = input.Paragraphs().ToArray();

        var rules = paragraphs.First().Lines(line => line.Extract<int, string>(@"^(\d+): (.+)$")).ToDictionary(kv => kv.First, kv => kv.Second);
        var messages = paragraphs.Second().Lines().ToArray();
        return (rules, messages);
    }
}
