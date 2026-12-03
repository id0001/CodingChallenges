namespace CodingChallenge.Utilities
{
    public readonly record struct Cube(int X, int Y, int Z, int Width, int Height, int Depth)
    {
        public static readonly Cube Empty = new();

        public Cube(Point3 Position, Point3 Size)
            : this(Position.X, Position.Y, Position.Z, Size.X, Size.Y, Size.Z)
        {
        }

        public Cube(int width, int height, int depth)
            : this(0, 0, 0, width, height, depth)
        {
        }

        public Point3 Position => new(X, Y, Z);

        public Point3 Size => new(Width, Height, Depth);

        public int Left => X;

        public int Top => Y;

        public int Front => Z;

        public int Right => X + Width; // Exclusive

        public int Bottom => Y + Height; // Exclusive

        public int Back => Z + Depth; // Exclusive

        public int AreaFrontBack => Width * Height;

        public int AreaLeftRight => Height * Depth;

        public int AreaTopBottom => Width * Depth;

        public bool IsEmpty => Width == 0 && Height == 0 && Depth == 0;

        public int Volume => Width * Height * Depth;

        public long LongVolume => (long)Width * Height * Depth;

        public int SmallestArea => new[] { AreaFrontBack, AreaLeftRight, AreaTopBottom }.Min();

        public int SmallestPerimeter
        {
            get
            {
                var ordered = new[] { Width, Height, Depth }.OrderBy(x => x).ToArray();
                return ordered[0] + ordered[0] + ordered[1] + ordered[1];
            }
        }

        public int TotalSurfaceArea => AreaFrontBack * 2 + AreaLeftRight * 2 + AreaTopBottom * 2;

        public IEnumerable<Point3> Vertices
        {
            get
            {
                yield return new Point3(X, Y, Z);
                yield return new Point3(X + Width - 1, Y, Z);
                yield return new Point3(X + Width - 1, Y + Height - 1, Z);
                yield return new Point3(X, Y + Height - 1, Z);
                yield return new Point3(X, Y, Z + Depth - 1);
                yield return new Point3(X + Width - 1, Y, Z + Depth - 1);
                yield return new Point3(X + Width - 1, Y + Height - 1, Z + Depth - 1);
                yield return new Point3(X, Y + Height, Z + Depth);
            }
        }

        public IEnumerable<Point3> Points
        {
            get
            {
                for (var z = Front; z < Back; z++)
                for (var y = Top; y < Bottom; y++)
                for (var x = Left; x < Right; x++)
                    yield return new Point3(x, y, z);
            }
        }

        public Cube Inflate(int amount)
            => new(X - amount, Y - amount, Z - amount, Width + (amount * 2), Height + (amount * 2),
                Depth + (amount * 2));

        public bool IntersectsWith(Cube other) => Intersects(this, other);

        public bool Contains(Point3 p)
            => p.X >= Left && p.X < Right && p.Y >= Top && p.Y < Bottom && p.Z >= Front && p.Z < Back;

        public IEnumerable<Cube> Subdivide(int divisor)
        {
            if (Width % divisor != 0 || Height % divisor != 0 || Depth % divisor != 0)
                throw new ArgumentException($"Cannot subdivide cube {this} into {divisor} parts.");

            for (var z = Front; z < Back; z += Depth / divisor)
            for (var y = Top; y < Bottom; y += Height / divisor)
            for (var x = Left; x < Right; x += Width / divisor)
                yield return new Cube(x, y, z, Width / divisor, Height / divisor, Depth / divisor);
        }

        public static bool Intersects(Cube a, Cube b)
            => b.Left < a.Right
               && a.Left < b.Right
               && b.Top < a.Bottom
               && a.Top < b.Bottom
               && b.Front < a.Back
               && a.Front < b.Back;

        public static Cube Intersect(Cube a, Cube b)
        {
            if (!a.IntersectsWith(b))
                return Empty;

            var rightSide = Math.Min(a.Right, b.Right);
            var leftSide = Math.Max(a.Left, b.Left);
            var bottomSide = Math.Min(a.Bottom, b.Bottom);
            var topSide = Math.Max(a.Top, b.Top);
            var backSide = Math.Min(a.Back, b.Back);
            var frontSide = Math.Max(a.Front, b.Front);
            return new Cube(leftSide, topSide, frontSide, rightSide - leftSide, bottomSide - topSide,
                backSide - frontSide);
        }

        public override string ToString() =>
            $"[X: {X}, Y: {Y}, Z: {Z}, Width: {Width}, Height: {Height}, Depth: {Depth}";
    }
}