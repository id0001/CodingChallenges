using CodingChallenge.Utilities.Extensions;

namespace CodingChallenge.Utilities
{
    public readonly record struct Pose2(Point2 Position, Face Face)
    {
        public Point2 Ahead => Position + Point2.GetDirection(Face);

        public Point2 Behind => Position - Point2.GetDirection(Face);

        public Point2 Left => Position + new Point2(Point2.GetDirection(Face).Y, -Point2.GetDirection(Face).X);

        public Point2 Right => Position + new Point2(-Point2.GetDirection(Face).Y, Point2.GetDirection(Face).X);

        public Pose2 Step(int amount = 1) => this with { Position = Position + amount * Point2.GetDirection(Face) };

        public Pose2 TurnRight() => this with { Face = (Face)((int)Face + 1).Mod(4) };

        public Pose2 TurnLeft() => this with { Face = (Face)((int)Face - 1).Mod(4) };
    }
}
