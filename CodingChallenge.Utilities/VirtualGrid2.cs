using System.Collections;

namespace CodingChallenge.Utilities;

public readonly record struct VirtualGrid2<T>(Grid2<T> Original, GridOrientation Orientation) : IEnumerable<KeyValuePair<Point2, T>>
{
    public int ColumnCount => Bounds.Width;

    public int RowCount => Bounds.Height;

    public Rectangle Bounds
    {
        get
        {
            var width = Original.ColumnCount;
            var height = Original.RowCount;
            var normalizedRotation = ((Orientation.Turn % 4) + 4) % 4;
            var transformedWidth = normalizedRotation % 2 == 0 ? width : height;
            var transformedHeight = normalizedRotation % 2 == 0 ? height : width;
            return new Rectangle(0, 0, transformedWidth, transformedHeight);
        }
    }

    public IEnumerable<Point2> Keys => GetKeyEnumerable();

    public IEnumerable<T> Values => GetValueEnumerable();

    public T this[int row, int col]
    {
        get => Original[Translate(new Point2(col, row), Orientation)];
        set => Original[Translate(new Point2(col, row), Orientation)] = value;
    }

    public T this[Point2 coords]
    {
        get => Original[Translate(coords, Orientation)];
        set => Original[Translate(coords, Orientation)] = value;
    }

    private Point2 Translate(Point2 point, GridOrientation orientation)
    {
        var width = Original.ColumnCount;
        var height = Original.RowCount;
        var normalizedRotation = ((orientation.Turn % 4) + 4) % 4;
        var transformedWidth = normalizedRotation % 2 == 0 ? width : height;
        var transformedHeight = normalizedRotation % 2 == 0 ? height : width;

        var x = orientation.Flipped ? transformedWidth - 1 - point.X : point.X;
        var y = point.Y;

        return normalizedRotation switch
        {
            0 => new Point2(x, y),
            1 => new Point2(y, height - 1 - x),
            2 => new Point2(width - 1 - x, height - 1 - y),
            3 => new Point2(width - 1 - y, x),
            _ => throw new InvalidOperationException()
        };
    }

    public IEnumerator<KeyValuePair<Point2, T>> GetEnumerator()
    {
        for (var y = 0; y < RowCount; y++)
        {
            for (var x = 0; x < ColumnCount; x++)
            {
                yield return new KeyValuePair<Point2, T>(new Point2(x, y), this[y, x]);
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private IEnumerable<T> GetValueEnumerable()
    {
        for (var y = 0; y < RowCount; y++)
        {
            for (var x = 0; x < ColumnCount; x++)
            {
                yield return this[y, x];
            }
        }
    }

    private IEnumerable<Point2> GetKeyEnumerable()
    {
        for (var y = 0; y < RowCount; y++)
        {
            for (var x = 0; x < ColumnCount; x++)
            {
                yield return new Point2(x, y);
            }
        }
    }
}

public readonly record struct GridOrientation(int Turn, bool Flipped)
{
    public static readonly GridOrientation[] All =
    [
        new GridOrientation(0, false),
            new GridOrientation(1, false),
            new GridOrientation(2, false),
            new GridOrientation(3, false),
            new GridOrientation(0, true),
            new GridOrientation(1, true),
            new GridOrientation(2, true),
            new GridOrientation(3, true),
        ];
}