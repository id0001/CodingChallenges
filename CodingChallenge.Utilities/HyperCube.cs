namespace CodingChallenge.Utilities;

public readonly record struct HyperCube(int X, int Y, int Z, int W, int Width, int Height, int Depth, int WSize)
{
    public static readonly HyperCube Empty = new();

    public HyperCube(Point4 position, Point4 size) : this(position.X, position.Y, position.Z, position.W, size.X, size.Y, size.Z, size.W)
    {
    }

    public int Left => X;
    public int Top => Y;
    public int Front => Z;
    public int Ana => W;
    public int Right => X + Width; // Exclusive
    public int Bottom => Y + Height; // Exclusive
    public int Back => Z + Depth; // Exclusive
    public int Kata => W + WSize; // Exclusive

    public IEnumerable<Point4> Vertices
    {
        get
        {
            foreach (var w in new[] { Ana, Kata })
                foreach (var z in new[] { Front, Back })
                    foreach (var y in new[] { Top, Bottom })
                        foreach (var x in new[] { Left, Right })
                            yield return new Point4(x, y, z, w);
        }
    }

    public IEnumerable<Point4> Points
    {
        get
        {
            for (var w = Ana; w < Kata; w++)
                for (var z = Front; z < Back; z++)
                    for (var y = Top; y < Bottom; y++)
                        for (var x = Left; x < Right; x++)
                            yield return new Point4(x, y, z, w);
        }
    }

    public HyperCube Inflate(int amount)
           => new(X - amount, Y - amount, Z - amount, W - amount, Width + (amount * 2), Height + (amount * 2), Depth + (amount * 2), WSize + (amount * 2));
}
