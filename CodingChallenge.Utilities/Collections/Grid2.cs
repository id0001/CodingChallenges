using System.Collections;
using System.Diagnostics;
using System.Text;

namespace CodingChallenge.Utilities.Collections
{
    public interface IGrid2<T> : IEnumerable<KeyValuePair<Point2, T>>
    {
        int Width { get; }
        int Height { get; }
        Rectangle Bounds { get; }
        IEnumerable<Point2> Keys { get; }
        IEnumerable<T> Values { get; }
        T this[Point2 coords] { get; }
        T this[int row, int col] { get; }
    }

    public sealed class Grid2
    {
        public static Grid2<T> Fill<T>(int rows, int columns, T value) => Fill(rows, columns, _ => value);

        public static Grid2<T> Fill<T>(int rows, int columns, Func<Point2, T> fn)
        {
            var grid = new Grid2<T>(rows, columns);
            foreach (var c in grid.Keys)
                grid[c] = fn(c);

            return grid;
        }

        public static Grid2<T> From<T>(Dictionary<Point2, T> source, Func<Point2, T> fn)
        {
            int xmin = 0;
            int xmax = 0;
            int ymin = 0;
            int ymax = 0;

            foreach (var p in source.Keys)
            {
                if (p.X < xmin)
                    xmin = p.X;

                if (p.X > xmax)
                    xmax = p.X;

                if (p.Y < ymin)
                    ymin = p.Y;

                if (p.Y > ymax)
                    ymax = p.Y;
            }

            int cols = (xmax - xmin) + 1;
            int rows = (ymax - ymin) + 1;

            var pmin = new Point2(xmin, ymin);
            return Fill(rows, cols, p => fn(p + pmin));
        }
    }

    [DebuggerDisplay("{DebuggerView,nq}")]
    public sealed class Grid2<T> : IGrid2<T>
    {
        private readonly T[,] _grid;

        public Grid2(T[,] grid)
        {
            _grid = grid;
        }

        public Grid2(int rows, int columns) : this(new T[rows, columns]) { }

        public int Width => Bounds.Width;

        public int Height => Bounds.Height;

        public Rectangle Bounds => new(0, 0, _grid.GetLength(1), _grid.GetLength(0));

        public IEnumerable<Point2> Keys => GetKeyEnumerable();

        public IEnumerable<T> Values => GetValueEnumerable();

        public T this[int row, int col]
        {
            get => _grid[row, col];
            set => _grid[row, col] = value;
        }

        public T this[Point2 coords]
        {
            get => this[coords.Y, coords.X];
            set => this[coords.Y, coords.X] = value;
        }

        internal string DebuggerView => ToString();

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
    }
}
