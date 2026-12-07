namespace CodingChallenge.Utilities.Extensions;

public static class DictionaryExtensions
{
    extension<TKey, TValue>(Dictionary<TKey, TValue> source) where TKey : notnull
    {
        public TValue GetOrAdd(TKey key, Func<TValue> valueFactory)
        {
            if (!source.ContainsKey(key))
                source.Add(key, valueFactory());

            return source[key];
        }
    }
}
