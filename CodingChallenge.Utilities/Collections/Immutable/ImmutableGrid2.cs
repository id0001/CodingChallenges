using CodingChallenge.Utilities.Extensions;
using System.Collections;
using System.Diagnostics;
using System.Text;

namespace CodingChallenge.Utilities.Collections.Immutable;

public sealed class ImmutableGrid2
{
    public static ImmutableGrid2<T> Create<T>() => ImmutableGrid2<T>.Empty;

    public static ImmutableGrid2<T> Create<T>(int rows, int columns) => new(new T[rows, columns]);

    public static ImmutableGrid2<T> Create<T>(T[,] grid) => new(grid);

    public static ImmutableGrid2<T> Create<T>(Grid2<T> grid) => new(grid.To2dArray());
}

[DebuggerDisplay("{DebuggerView,nq}")]
public sealed record ImmutableGrid2<T> : IGrid2<T>
{
    private readonly T[,] _grid;

    internal ImmutableGrid2(T[,] grid)
    {
        _grid = grid;
        Bounds = new(0, 0, _grid.GetLength(1), _grid.GetLength(0));
    }

    public static ImmutableGrid2<T> Empty { get; } = new(new T[0, 0]);

    public T this[Point2 p] => _grid[p.Y, p.X];

    public T this[int row, int column] => _grid[row, column];

    public Rectangle Bounds { get; }

    public int Height => _grid.GetLength(0);

    public int Width => _grid.GetLength(1);

    public IEnumerable<Point2> Keys => GetKeyEnumerable();

    public IEnumerable<T> Values => GetValueEnumerable();

    internal string DebuggerView => ToString();

    public ImmutableGrid2<T> Set(Point2 p, T value)
    {
        var newGrid = CopyGrid();
        newGrid[p.Y, p.X] = value;
        return ImmutableGrid2.Create(newGrid);
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        for (var row = 0; row < Height; row++)
        {
            for (var col = 0; col < Width; col++)
            {
                sb.Append(this[row, col]);
            }

            sb.AppendLine();
        }

        return sb.ToString();
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        for (var row = 0; row < Height; row++)
            for (var col = 0; col < Width; col++)
                hash.Add(this[row, col]);

        return hash.ToHashCode();
    }

    public string ToString(Func<Point2, T, char> resultSelector)
    {
        var sb = new StringBuilder();
        for (var row = 0; row < Height; row++)
        {
            for (var col = 0; col < Width; col++)
            {
                sb.Append(resultSelector(new Point2(col, row), this[row, col]));
            }

            sb.AppendLine();
        }

        return sb.ToString();
    }

    public IEnumerator<KeyValuePair<Point2, T>> GetEnumerator()
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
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
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                yield return this[y, x];
            }
        }
    }

    private IEnumerable<Point2> GetKeyEnumerable()
    {
        for (var y = 0; y < Height; y++)
        {
            for (var x = 0; x < Width; x++)
            {
                yield return new Point2(x, y);
            }
        }
    }

    private T[,] CopyGrid()
    {
        var newGrid = new T[Height, Width];
        for (var y = 0; y < newGrid.GetLength(0); y++)
        {
            for (var x = 0; x < newGrid.GetLength(1); x++)
            {
                newGrid[y, x] = _grid[y, x];
            }
        }

        return newGrid;
    }
}
