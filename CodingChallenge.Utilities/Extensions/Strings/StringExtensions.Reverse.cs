namespace CodingChallenge.Utilities.Extensions
{
    public static partial class StringExtensions
    {
        extension(string source)
        {
            public string Reverse()
            {
                ArgumentNullException.ThrowIfNull(source);

                return new string([.. source.ToCharArray().Reverse().ToArray()]);
            }
        }
    }
}
