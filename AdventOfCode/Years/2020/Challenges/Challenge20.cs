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
                    foreach (var orientation in GridOrientation.All)
                    {
                        var orientedGrid = image with { Grid = image.Grid with { Orientation = orientation } };

                        switch (direction)
                        {
                            case (0, -1): // Top
                                if (map[coord].BorderTop.SequenceEqual(image.BorderBottom))
                                {
                                    map[neighbor] = orientedGrid;
                                    stack.Push(neighbor);
                                    closedSet.Add(image);
                                    continue neighbor;
                                }
                                break;
                            case (1, 0): // Right
                                if (map[coord].BorderRight.SequenceEqual(image.BorderLeft))
                                {
                                    map[neighbor] = orientedGrid;
                                    stack.Push(neighbor);
                                    closedSet.Add(image);
                                    continue neighbor;
                                }
                                break;
                            case (0, 1): // Left
                                if (map[coord].BorderLeft.SequenceEqual(image.BorderRight))
                                {
                                    map[neighbor] = orientedGrid;
                                    stack.Push(neighbor);
                                    closedSet.Add(image);
                                    continue neighbor;
                                }
                                break;
                            case (-1, 0): // Bottom
                                if (map[coord].BorderBottom.SequenceEqual(image.BorderTop))
                                {
                                    map[neighbor] = orientedGrid;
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
            yield return new Image(id, new ProjectedGrid2<char>(grid));
        }
    }

    private record Image(int Id, ProjectedGrid2<char> Grid)
    {
        public char this[int y, int x]
        {
            get => Grid[y, x];
            set => Grid[y, x] = value;
        }

        public int Width => Grid.ColumnCount;

        public int Height => Grid.RowCount;

        public IEnumerable<char> BorderTop => Enumerable.Range(0, Width).Select(x => this[0, x]);

        public IEnumerable<char> BorderRight => Enumerable.Range(0, Height).Select(y => this[y, Width - 1]);

        public IEnumerable<char> BorderBottom => Enumerable.Range(0, Width).Select(x => this[Height - 1, x]);

        public IEnumerable<char> BorderLeft => Enumerable.Range(0, Height).Select(y => this[y, 0]);
    }
}
