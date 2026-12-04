using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Collections.Graphs;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2026.Challenges;

[Challenge(4)]
public class Challenge04
{
    [Part(1,"8052")]
    public string Part1(string input) => input
        .Lines(FindShortestPatternLength)
        .Sum()
        .ToString();

    [Part(2, "1984")]
    public string Part2(string input)
    {
        var line = input.Replace(Environment.NewLine, "");
        return FindShortestPatternLength(line).ToString();
    }
    
    private static int FindShortestPatternLength(string input)
    {
        var letters = input.Where(c => c != '?').Distinct().ToArray();
        if (letters.Length <= 1)
            return 1;
        
        // Length from 1 to the length of the input
        // Take the first n characters as the pattern
        // Fill the gaps in the pattern with the first non-? character in the input at that position
        for (var i = 1; i <= input.Length; i++)
        {
            var pattern = input[..i].ToCharArray();
            for(var j = 0; j < input.Length; j++)
            {
                if(pattern[j%pattern.Length] == '?' && input[j] != '?')
                    pattern[j%pattern.Length] = input[j];
            }
            
            if (IsMatch(pattern, input))
                return pattern.Length;
        }

        throw new InvalidOperationException("No matching pattern found.");
    }
    
    private static bool IsMatch(char[] pattern, string input)
    {
        return input
            .Zip(pattern.Cycle().Take(input.Length))
            .All(pair => pair.First == '?' || pair.First == pair.Second);
    }
}