using CodingChallenge.Utilities.Collections;
using CodingChallenge.Utilities.Collections.Immutable;

namespace CodingChallenge.Utilities.Extensions;

public static class Grid2Extensions
{
    extension<TSource>(Grid2<TSource> source)
    {
        public IEnumerable<TSource> Row(int row)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentOutOfRangeException.ThrowIfNegative(row);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(row, source.Bounds.Height);

            for (var i = 0; i < source.Bounds.Width; i++)
                yield return source[row, i];
        }

        public IEnumerable<IEnumerable<TSource>> Rows()
        {
            ArgumentNullException.ThrowIfNull(source);

            return Enumerable.Range(0, source.Bounds.Height).Select(r => Row(source, r));
        }

        public IEnumerable<TSource> Column(int column)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentOutOfRangeException.ThrowIfNegative(column);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(column, source.Bounds.Width);

            for (var i = 0; i < source.Bounds.Height; i++)
                yield return source[i, column];
        }

        public IEnumerable<IEnumerable<TSource>> Columns()
        {
            ArgumentNullException.ThrowIfNull(source);

            return Enumerable.Range(0, source.Bounds.Width).Select(c => Column(source, c));
        }

        public ImmutableGrid2<TSource> ToImmutableGrid()
        {
            ArgumentNullException.ThrowIfNull(source);
            return ImmutableGrid2.Create(source);
        }
    }
}
