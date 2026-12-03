using static System.Net.Mime.MediaTypeNames;

namespace CodingChallenge.Utilities
{
    public readonly record struct Rectangle(int X, int Y, int Width, int Height)
    {
        public static readonly Rectangle Empty = new();

        public Rectangle(Point2 position, Point2 size) : this(position.X, position.Y, size.X, size.Y)
        {
        }

        public int Left => X;

        public int Top => Y;

        public int Right => X + Width; // Exclusive

        public int Bottom => Y + Height; // Exclusive

        public int Area => Math.Abs(Width * Height);

        public long LongArea => Math.Abs((long)Width * Height);
        
        public IEnumerable<Point2> Vertices
        {
            get
            {
                yield return new Point2(X, Y);
                yield return new Point2(X + Width - 1, Y);
                yield return new Point2(X + Width - 1, Y + Height - 1);
                yield return new Point2(X, Y + Height - 1);
            }
        }

        public IEnumerable<Point2> Points
        {
            get
            {
                for (var y = Top; y < Bottom; y++)
                    for (var x = Left; x < Right; x++)
                        yield return new Point2(x, y);
            }
        }

        public IEnumerable<Point2> Border
        {
            get
            {
                for (var x = Left; x < Right; x++)
                    yield return new Point2(x, Top);

                for (var y = Top; y < Bottom; y++)
                    yield return new Point2(Right - 1, y);

                for (var x = Right - 1; x >= Left; x--)
                    yield return new Point2(x, Bottom - 1);

                for (var y = Bottom - 1; y >= Top; y--)
                    yield return new Point2(Left, y);
            }
        }


        public override string ToString() => $"[X: {X}, Y: {Y}, Width: {Width}, Height: {Height}]";

        public bool Contains(Point2 p)
            => p.X >= Left && p.X < Right && p.Y >= Top && p.Y < Bottom;

        public bool IntersectsWith(Rectangle target) => Intersects(this, target);

        public Rectangle Intersect(Rectangle target) => Intersect(this, target);

        public Rectangle Inflate(int amount)
            => new(X - amount, Y - amount, Width + (amount * 2), Height + (amount * 2));

        public IEnumerable<Rectangle> Subdivide(int divisor)
        {
            if (Width % divisor != 0 || Height % divisor != 0)
                throw new ArgumentException($"Cannot subdivide rectangle {this} into {divisor} parts.");

            for (var y = Top; y < Bottom; y += Height / divisor)
                for (var x = Left; x < Right; x += Width / divisor)
                    yield return new Rectangle(x, y, Width / divisor, Height / divisor);
        }

        public static bool Intersects(Rectangle a, Rectangle b) =>
            b.Left < a.Right && a.Left < b.Right && b.Top < a.Bottom && a.Top < b.Bottom;

        public static Rectangle Intersect(Rectangle a, Rectangle b)
        {
            if (!a.IntersectsWith(b))
                return Empty;

            var rightSide = Math.Min(a.Right, b.Right);
            var leftSide = Math.Max(a.Left, b.Left);
            var bottomSide = Math.Min(a.Bottom, b.Bottom);
            var topSide = Math.Max(a.Top, b.Top);

            return new Rectangle(leftSide, topSide, rightSide - leftSide, bottomSide - topSide);
        }
    }
}
