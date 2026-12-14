namespace CodingChallenge.Utilities.Extensions
{
    public static partial class StringExtensions
    {
        extension(string source)
        {
            public IEnumerable<string> Paragraphs(int splitLineCount = 2)
            {
                ArgumentNullException.ThrowIfNull(source);

                return source.SplitBy(string.Concat(Enumerable.Range(0, splitLineCount).Select(_ => Environment.NewLine).ToArray()));
            }
        }
    }
}
