using System.Numerics;

namespace CodingChallenge.Utilities.Extensions;

public static class Vector2Extensions
{
    extension(Vector2 source)
    {
        public static double Angle(Vector2 a, Vector2 b) => Math.Acos(Vector2.Dot(a, b) / (a.Length() * b.Length()));

        public static double AngleOnCircle(Vector2 pivot, Vector2 a, double shift = 0)
        {
            var angle = Math.Atan2(a.Y - pivot.Y, a.X - pivot.X) + shift;
            while (angle < 0)
                angle += Math.Tau;

            while (angle > Math.Tau)
                angle -= Math.Tau;

            return angle;
        }

        /// <summary>
        ///     Rotates a vector around a pivot on a circle by the amount defined by angle
        /// </summary>
        /// <param name="pivot">The pivot to rotate around</param>
        /// <param name="angle">The angle in radians to rotate by</param>
        /// <returns>The new rotated vector</returns>
        public Vector2 RotateAround(Vector2 pivot, double angle)
        {
            var sin = Math.Sin(angle);
            var cos = Math.Cos(angle);
            var (dx, dy) = source - pivot;

            var x = pivot.X + (int)Math.Round(cos * dx - sin * dy);
            var y = pivot.Y + (int)Math.Round(sin * dx + cos * dy);
            return new Vector2(x, y);
        }

        public void Deconstruct(out double x, out double y) => (x, y) = (source.X, source.Y);
    }
}
