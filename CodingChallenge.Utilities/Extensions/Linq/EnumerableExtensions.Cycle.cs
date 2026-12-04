namespace CodingChallenge.Utilities.Extensions
{
    public static partial class EnumerableExtensions
    {
        extension<TSource>(IEnumerable<TSource> source)
        {
            public IEnumerable<TSource> Cycle()
            {
                ArgumentNullException.ThrowIfNull(source);

                var sourceList = source.ToList();
                if(sourceList.Count == 0)
                    throw new InvalidOperationException("Cannot cycle an empty sequence.");

                IEnumerator<TSource>? enumerator = null;

                try
                {
                    enumerator = sourceList.GetEnumerator();

                    while (true)
                    {
                        if (!enumerator.MoveNext())
                        {
                            enumerator.Dispose();
                            enumerator = sourceList.GetEnumerator();
                            continue;
                        }

                        yield return enumerator.Current;
                    }
                }
                finally
                {
                    enumerator?.Dispose();
                }
            }
        }
    }
}