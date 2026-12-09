using CodingChallenge.Utilities.Collections;

namespace CodingChallenge.Utilities.Extensions
{
    public static partial class Array2dExtensions
    {
        extension<T>(Grid2<T> source)
        {
            public Grid2<T> FlipVertical()
            {
                ArgumentNullException.ThrowIfNull(source);

                var updated = new Grid2<T>(source.Height, source.Width);
                for (var y = 0; y < source.Height; y++)
                    for (var x = 0; x < source.Width; x++)
                        updated[updated.Height - 1 - y, x] = source[y, x];

                return updated;
            }

            public Grid2<T> FlipHorizontal()
            {
                ArgumentNullException.ThrowIfNull(source);

                var updated = new Grid2<T>(source.Height, source.Width);
                for (var y = 0; y < source.Height; y++)
                    for (var x = 0; x < source.Width; x++)
                        updated[y, updated.Width - 1 - x] = source[y, x];

                return updated;
            }
        }
    }
}
