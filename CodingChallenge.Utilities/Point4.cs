namespace CodingChallenge.Utilities
{
    public readonly record struct Point4(int X, int Y, int Z, int W)
    {
        public static readonly Point4 Zero = new();

        public Point4 Left => new(X - 1, Y, Z, W);

        public Point4 Right => new(X + 1, Y, Z, W);

        public Point4 Up => new(X, Y - 1, Z, W);

        public Point4 Down => new(X, Y + 1, Z, W);

        public Point4 Backward => new(X, Y, Z - 1, W);

        public Point4 Forward => new(X, Y, Z + 1, W);

        public Point4 Ana => new(X, Y, Z, W - 1);

        public Point4 Kata => new(X, Y, Z, W + 1);

        public override int GetHashCode() => HashCode.Combine(X, Y, Z, W);

        public override string ToString() => $"{X},{Y},{Z},{W}";

        public void Deconstruct(out int x, out int y, out int z, out int w) => (x, y, z, w) = (X, Y, Z, W);

        public IEnumerable<Point4> GetNeighbors(bool includeDiagonal)
        {
            for (var w = -1; w <= 1; w++)
            {
                for (var z = -1; z <= 1; z++)
                {
                    for (var y = -1; y <= 1; y++)
                    {
                        for (var x = -1; x <= 1; x++)
                        {
                            if (x == 0 && y == 0 && z == 0 && w == 0)
                                continue;

                            if (!includeDiagonal && (x != 0 ? 1 : 0) + (y != 0 ? 1 : 0) + (z != 0 ? 1 : 0) + (w != 0 ? 1 : 0) != 1)
                                continue;

                            yield return new Point4(X + x, Y + y, Z + z, W + w);
                        }
                    }
                }
            }
        }

        public static int ManhattanDistance(Point4 a, Point4 b)
            => Math.Abs(b.X - a.X) + Math.Abs(b.Y - a.Y) + Math.Abs(b.Z - a.Z) + Math.Abs(b.W - a.W);

        public static long DistanceSquared(Point4 a, Point4 b)
        {
            long dx = (long)b.X - a.X;
            long dy = (long)b.Y - a.Y;
            long dz = (long)b.Z - a.Z;
            long dw = (long)b.W - a.W;

            return dx * dx + dy * dy + dz * dz + dw * dw;
        }

        #region Operators

        public static Point4 operator +(Point4 left, Point4 right) =>
            new(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);

        public static Point4 operator -(Point4 left, Point4 right) =>
            new(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);

        public static Point4 operator *(Point4 left, int right) =>
            new(left.X * right, left.Y * right, left.Z * right, left.W * right);

        public static Point4 operator *(int left, Point4 right) =>
            new(left * right.X, left * right.Y, left * right.Z, left * right.W);

        #endregion
    }
}
