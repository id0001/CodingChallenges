using CodingChallenge.Utilities;
using CodingChallenge.Utilities.Attributes;
using CodingChallenge.Utilities.Collections;
using CodingChallenge.Utilities.Extensions;

namespace AdventOfCode2020.Challenges;

[Challenge(20)]
public class Challenge20
{
    [Part(1, "13224049461431")]
    public string Part1(string input)
    {
        var images = ParseInput(input).ToArray();
        var stiched = Stitch(images);

        var bounds = stiched.Bounds;
        return (stiched[new Point2(bounds.Left, bounds.Top)].Id *
                stiched[new Point2(bounds.Right - 1, bounds.Top)].Id *
                stiched[new Point2(bounds.Left, bounds.Bottom - 1)].Id *
                stiched[new Point2(bounds.Right - 1, bounds.Bottom - 1)].Id).ToString();
    }

    // [Part(2, "2231")]
    // public string Part2(string input)
    // {
    // }

    private static SpatialMap2<Image> Stitch(Image[] images)
    {
        var map = new SpatialMap2<Image>();
        map[Point2.Zero] = images[0];

        var stack = new Stack<Point2>([Point2.Zero]);
        var openSet = new HashSet<Image>(images[1..]);
        var closedSet = new HashSet<Image>
        {
            images[0]
        };

        while (stack.Count > 0)
        {
            var coord = stack.Pop();

        neighbor: foreach (var neighbor in coord.GetNeighbors())
            {
                if (map.ContainsKey(neighbor))
                    continue;

                var direction = neighbor - coord;

                foreach (var image in openSet.Except(closedSet))
                {
                    foreach (var orientation in Image.Orientations)
                    {
                        var orientedImage = new Image(image.Id, image.Original, orientation);

                        switch (direction)
                        {
                            case (0, -1): // Top
                                if (map[coord].BorderTop.SequenceEqual(orientedImage.BorderBottom))
                                {
                                    map[neighbor] = orientedImage;
                                    stack.Push(neighbor);
                                    closedSet.Add(image);
                                    continue neighbor;
                                }
                                break;
                            case (1, 0): // Right
                                if (map[coord].BorderRight.SequenceEqual(orientedImage.BorderLeft))
                                {
                                    map[neighbor] = orientedImage;
                                    stack.Push(neighbor);
                                    closedSet.Add(image);
                                    continue neighbor;
                                }
                                break;
                            case (0, 1): // Left
                                if (map[coord].BorderLeft.SequenceEqual(orientedImage.BorderRight))
                                {
                                    map[neighbor] = orientedImage;
                                    stack.Push(neighbor);
                                    closedSet.Add(image);
                                    continue neighbor;
                                }
                                break;
                            case (-1, 0): // Bottom
                                if (map[coord].BorderBottom.SequenceEqual(orientedImage.BorderTop))
                                {
                                    map[neighbor] = orientedImage;
                                    stack.Push(neighbor);
                                    closedSet.Add(image);
                                    continue neighbor;
                                }
                                break;
                        }
                    }
                }
            }
        }

        return map;
    }

    private static IEnumerable<Image> ParseInput(string input)
    {
        foreach (var block in input.Paragraphs())
        {
            var lines = block.Lines().ToArray();
            var id = lines[0].Extract<int>(@"Tile (\d+):");
            var grid = string.Join(Environment.NewLine, lines[1..]).ToGrid();
            yield return new Image(id, grid, new Orientation(0, false));
        }
    }

    private record Image(int Id, Grid2<char> Original, Orientation CurrentOrientation)
    {
        public static Orientation[] Orientations =
            [
            new Orientation(0, false),
            new Orientation(1, false),
            new Orientation(2, false),
            new Orientation(3, false),
            new Orientation(0, true),
            new Orientation(1, true),
            new Orientation(2, true),
            new Orientation(3, true),
            ];

        public char this[int y, int x]
        {
            get
            {
                var p = Translate(new Point2(x, y), CurrentOrientation);
                return Original[p];
            }

            set
            {
                var p = Translate(new Point2(x, y), CurrentOrientation);
                Original[p] = value;
            }
        }

        public int Width => CurrentOrientation.Turn % 2 == 0 ? Original.ColumnCount : Original.RowCount;

        public int Height => CurrentOrientation.Turn % 2 == 0 ? Original.RowCount : Original.ColumnCount;

        public IEnumerable<char> BorderTop => Enumerable.Range(0, Width).Select(x => this[0, x]);

        public IEnumerable<char> BorderRight => Enumerable.Range(0, Height).Select(y => this[y, Width - 1]);

        public IEnumerable<char> BorderBottom => Enumerable.Range(0, Width).Select(x => this[Height - 1, x]);

        public IEnumerable<char> BorderLeft => Enumerable.Range(0, Height).Select(y => this[y, 0]);

        private Point2 Translate(Point2 point, Orientation orientation)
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
    }

    private readonly record struct Orientation(int Turn, bool Flipped);
}
