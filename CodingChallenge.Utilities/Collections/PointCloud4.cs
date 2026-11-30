using System.Collections;

namespace CodingChallenge.Utilities.Collections
{
    public class PointCloud4 : IEnumerable<Point4>
    {
        private readonly HashSet<Point4> _points = [];

        public PointCloud4()
        {
        }

        public PointCloud4(IEnumerable<Point4> points)
        {
            foreach (var p in points)
                Set(p);
        }

        public HyperCube Bounds { get; private set; } = new HyperCube();

        public void Set(Point4 p)
        {
            if (_points.Add(p))
                InflateBounds(p);
        }

        public void Unset(Point4 p)
        {
            if (_points.Remove(p))
                DeflateBounds(p);
        }

        public bool Contains(Point4 p) => _points.Contains(p);

        private void InflateBounds(Point4 added)
        {
            int minX = Math.Min(Bounds.Left, added.X);
            int minY = Math.Min(Bounds.Top, added.Y);
            int minZ = Math.Min(Bounds.Front, added.Z);
            int minW = Math.Min(Bounds.Ana, added.W);
            int maxX = Math.Max(Bounds.Right, added.X + 1);
            int maxY = Math.Max(Bounds.Bottom, added.Y + 1);
            int maxZ = Math.Max(Bounds.Back, added.Z + 1);
            int maxW = Math.Max(Bounds.Kata, added.W + 1);

            Bounds = new HyperCube(minX, minY, minZ, minW, maxX - minX, maxY - minY, maxZ - minZ, maxW - minW);
        }

        private void DeflateBounds(Point4 removed)
        {
            if (removed.X != Bounds.Left && removed.X + 1 != Bounds.Right && removed.Y != Bounds.Top && removed.Y + 1 != Bounds.Bottom && removed.W != Bounds.Ana && removed.W + 1 != Bounds.Kata)
                return;

            int minX = 0, minY = 0, minZ = 0, minW = 0, maxX = 0, maxY = 0, maxZ = 0, maxW = 0;
            foreach (var p in _points)
            {
                minX = Math.Min(minX, p.X);
                minY = Math.Min(minY, p.Y);
                minZ = Math.Min(minZ, p.Z);
                minW = Math.Min(minW, p.W);
                maxX = Math.Max(maxX, p.X + 1);
                maxY = Math.Max(maxY, p.Y + 1);
                maxZ = Math.Max(maxZ, p.Z + 1);
                maxW = Math.Max(maxW, p.W + 1);
            }

            Bounds = new HyperCube(minX, minY, minZ, minW, maxX - minX, maxY - minY, maxZ - minZ, maxW - minW);
        }

        public IEnumerator<Point4> GetEnumerator() => _points.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => _points.GetEnumerator();
    }
}