using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Extensions;
using System.Collections;

namespace AdventOfCode2020.Challenges;

[Challenge(14)]
public class Challenge14
{
    const ulong RealMask = 0x0000_000F_FFFF_FFFF;

    [Part(1, "11501064782628")]
    public string Part1(string input)
    {
        var memory = new Dictionary<ulong, ulong>();
        string? mask = null;
        foreach(var line in input.Lines())
        {
            if (line.TryExtract<string>(@"mask = (.+)", out var m))
            {
                mask = m;
                continue;
            }

            var (addr, value) = line.Extract<ulong, ulong>(@"^mem\[(\d+)\] = (\d+)$");
            memory.TryAdd(addr, 0);
            memory[addr] = ApplyMask(value, mask!);
        }

        return memory.Values.Aggregate(0ul, (a, b) => a + b).ToString();
    }

    [Part(2, "5142195937660")]
    public string Part2(string input)
    {
        var memory = new Dictionary<ulong, ulong>();
        string? mask = null;
        foreach (var line in input.Lines())
        {
            if (line.TryExtract<string>(@"mask = (.+)", out var m))
            {
                mask = m;
                continue;
            }

            var (addr, value) = line.Extract<ulong, ulong>(@"^mem\[(\d+)\] = (\d+)$");

            foreach(var realAddr in EnumerateAddresses(addr, mask!))
            {
                memory.TryAdd(realAddr, 0);
                memory[realAddr] = value;
            }
        }

        return memory.Values.Aggregate(0ul, (a, b) => a + b).ToString();
    }

    private static IEnumerable<ulong> EnumerateAddresses(ulong value, string mask)
    {
        var floatingIndices = new List<int>();
        for (var i = 0; i < mask.Length; i++)
            switch (mask[i])
            {
                case '1':
                    value = (value & MaskFor(i)) + (1ul << (35 - i));
                    break;
                case 'X':
                    value &= MaskFor(i);
                    floatingIndices.Add(i);
                    break;
            }

        var count = (int)Math.Pow(2, floatingIndices.Count);
        for (var i = 0; i < count; i++)
        {
            var bits = new BitArray([i]);
            yield return AddBitVal(bits, floatingIndices, value, 0);
        }
    }

    private static ulong AddBitVal(BitArray bits, IList<int> indices, ulong value, int i) => i >= bits.Count
        ? value
        : AddBitVal(bits, indices, value + (bits[i] ? 1ul << (35 - indices[i]) : 0ul), i + 1);

    private static ulong ApplyMask(ulong value, string mask)
    {
        for(var i = 0; i < mask.Length; i++)
        {
            value = mask[i] switch
            {
                '0' => value & MaskFor(i),
                '1' => (value & MaskFor(i)) + (1ul << (35 - i)),
                _ => value
            };
        }

        return value;
    }

    private static ulong MaskFor(int index) => RealMask - (1ul << (35 - index));
}
