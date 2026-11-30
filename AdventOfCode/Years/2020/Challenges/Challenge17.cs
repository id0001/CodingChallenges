using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Collections;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2020.Challenges;

[Challenge(17)]
public class Challenge17
{
    [Part(1, "298")]
    public string Part1(string input)
    {
        var state = new PointCloud3(input.ToGrid().Where(kv => kv.Value == '#').Select(kv => kv.Key.ToPoint3()));
        for (var i = 0; i < 6; i++)
        {
            var next = new PointCloud3();
            foreach (var p in state.Bounds.Inflate(1).Points)
            {
                var neighborCount = p.GetNeighbors(true).Count(state.Contains);

                if (state.Contains(p) && (neighborCount == 2 || neighborCount == 3))
                    next.Set(p);
                else if (!state.Contains(p) && neighborCount == 3)
                    next.Set(p);
            }

            state = next;
        }

        return state.Count().ToString();
    }

    [Part(2, "1792")]
    public string Part2(string input)
    {
        var state = new PointCloud4(input.ToGrid().Where(kv => kv.Value == '#').Select(kv => kv.Key.ToPoint4()));

        for (var i = 0; i < 6; i++)
        {
            var next = new PointCloud4();
            foreach (var p in state.Bounds.Inflate(1).Points)
            {
                var neighborCount = p.GetNeighbors(true).Count(state.Contains);

                if (state.Contains(p) && (neighborCount == 2 || neighborCount == 3))
                    next.Set(p);
                else if (!state.Contains(p) && neighborCount == 3)
                    next.Set(p);
            }

            state = next;
        }

        return state.Count().ToString();
    }
}
