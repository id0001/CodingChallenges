using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace CodingChallenge.Utilities;

public readonly record struct Range<TNumber> where TNumber : IBinaryInteger<TNumber>
{
    [SetsRequiredMembers]
    public Range(TNumber start, TNumber end)
    {
        if(start > end)
            throw new ArgumentException($"Start ({start}) must be less than or equal to End ({end})");
        
        Start = start;
        End = end;
    }
    
    public required TNumber Start { get; init; }
    public required TNumber End { get; init; }
    
    public TNumber Count => End - Start + TNumber.One;
    
    public bool Contains(TNumber value) => Start <= value && value <= End;
    public bool Overlaps(Range<TNumber> other) => Start <= other.End && other.Start <= End;
}