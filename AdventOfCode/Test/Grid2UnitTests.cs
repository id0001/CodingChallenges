using CodingChallenge.Utilities;
using CodingChallenge.Utilities.Collections;

namespace AdventOfCode.Test;

public class Grid2UnitTests
{
    private static Grid2<int> CreateBaseGrid() => new(new[,] {
        { 11, 12, 13, 14, 15 },
        { 21, 22, 23, 24, 25 },
        { 31, 32, 33, 34, 35 },
        { 41, 42, 43, 44, 45 } });

    public static IEnumerable<object[]> OrientationCases => GridOrientation.All.Select(orientation => new object[]
    {
        orientation,
        orientation switch
        {
            { Rotation: Rotation.Degree0, Flipped: false } => new[,]
            {
                { 11, 12, 13, 14, 15 },
                { 21, 22, 23, 24, 25 },
                { 31, 32, 33, 34, 35 },
                { 41, 42, 43, 44, 45 }
            },
            { Rotation: Rotation.Degree90, Flipped: false } => new[,]
            {
                { 41, 31, 21, 11 },
                { 42, 32, 22, 12 },
                { 43, 33, 23, 13 },
                { 44, 34, 24, 14 },
                { 45, 35, 25, 15 }
            },
            { Rotation: Rotation.Degree180, Flipped: false } => new[,]
            {
                { 45, 44, 43, 42, 41 },
                { 35, 34, 33, 32, 31 },
                { 25, 24, 23, 22, 21 },
                { 15, 14, 13, 12, 11 }
            },
            { Rotation: Rotation.Degree270, Flipped: false } => new[,]
            {
                { 15, 25, 35, 45 },
                { 14, 24, 34, 44 },
                { 13, 23, 33, 43 },
                { 12, 22, 32, 42 },
                { 11, 21, 31, 41 }
            },
            { Rotation: Rotation.Degree0, Flipped: true } => new[,]
            {
                { 15, 14, 13, 12, 11 },
                { 25, 24, 23, 22, 21 },
                { 35, 34, 33, 32, 31 },
                { 45, 44, 43, 42, 41 }
            },
            { Rotation: Rotation.Degree90, Flipped: true } => new[,]
            {
                { 45, 35, 25, 15 },
                { 44, 34, 24, 14 },
                { 43, 33, 23, 13 },
                { 42, 32, 22, 12 },
                { 41, 31, 21, 11 }
            },
            { Rotation: Rotation.Degree180, Flipped: true } => new[,]
            {
                { 41, 42, 43, 44, 45 },
                { 31, 32, 33, 34, 35 },
                { 21, 22, 23, 24, 25 },
                { 11, 12, 13, 14, 15 }
            },
            { Rotation: Rotation.Degree270, Flipped: true } => new[,]
            {
                { 11, 21, 31, 41 },
                { 12, 22, 32, 42 },
                { 13, 23, 33, 43 },
                { 14, 24, 34, 44 },
                { 15, 25, 35, 45 }
            },
            _ => throw new ArgumentOutOfRangeException(nameof(orientation), orientation, null)
        }
    });

    [Theory]
    [MemberData(nameof(OrientationCases))]
    public void Test_Orientation(GridOrientation orientation, int[,] expected)
    {
        var grid = new ProjectedGrid2<int>(CreateBaseGrid()) { Orientation = orientation };

        Assert.Equal(expected.GetLength(0), grid.RowCount);
        Assert.Equal(expected.GetLength(1), grid.ColumnCount);
        for (var row = 0; row < grid.RowCount; row++)
        {
            for (var column = 0; column < grid.ColumnCount; column++)
            {
                Assert.Equal(expected[row, column], grid[row, column]);
                Assert.Equal(expected[row, column], grid[new Point2(column, row)]);
            }
        }
    }

    [Theory]
    [MemberData(nameof(OrientationCases))]
    public void Projection_WritesThroughToUnderlyingGrid(GridOrientation orientation, int[,] expected)
    {
        var source = CreateBaseGrid();
        var projection = new ProjectedGrid2<int>(source) { Orientation = orientation };
        var otherView = new ProjectedGrid2<int>(source);

        for (var row = 0; row < projection.RowCount; row++)
        {
            for (var column = 0; column < projection.ColumnCount; column++)
            {
                var original = expected[row, column];
                var sourceRow = original / 10 - 1;
                var sourceColumn = original % 10 - 1;

                projection[row, column] = -1;
                Assert.Equal(-1, source[sourceRow, sourceColumn]);
                Assert.Equal(-1, otherView[sourceRow, sourceColumn]);
                Assert.Equal(-1, projection[new Point2(column, row)]);

                projection[new Point2(column, row)] = -2;
                Assert.Equal(-2, source[sourceRow, sourceColumn]);
                Assert.Equal(-2, projection[row, column]);

                source[sourceRow, sourceColumn] = original;
                Assert.Equal(original, projection[row, column]);
            }
        }

        Assert.Equal(4, source.Height);
        Assert.Equal(5, source.Width);
        Assert.Equal(GridOrientation.None, otherView.Orientation);
        Assert.Equal(orientation, projection.Orientation);
    }

    [Fact]
    public void Projection_ViewsHaveIndependentOrientations()
    {
        var source = CreateBaseGrid();
        var first = new ProjectedGrid2<int>(source, new GridOrientation(Rotation.Degree90, false));
        var second = new ProjectedGrid2<int>(source, new GridOrientation(Rotation.Degree180, true));

        Assert.Equal(41, first[0, 0]);
        Assert.Equal(41, second[0, 0]);
        first[0, 0] = 100;
        Assert.Equal(100, source[3, 0]);
        Assert.Equal(100, second[0, 0]);

        var unrotated = first with { Orientation = GridOrientation.None };
        Assert.Equal(11, unrotated[0, 0]);
        Assert.Equal(100, first[0, 0]);
        Assert.Equal(100, second[0, 0]);
        Assert.Equal(4, unrotated.RowCount);
        Assert.Equal(5, unrotated.ColumnCount);
    }

    [Theory]
    [MemberData(nameof(OrientationCases))]
    public void Projection_RejectsOutOfBoundsCoordinates(GridOrientation orientation, int[,] expected)
    {
        var projection = new ProjectedGrid2<int>(CreateBaseGrid()) { Orientation = orientation };
        var rows = expected.GetLength(0);
        var columns = expected.GetLength(1);

        Assert.Throws<IndexOutOfRangeException>(() => projection[-1, 0]);
        Assert.Throws<IndexOutOfRangeException>(() => projection[0, -1]);
        Assert.Throws<IndexOutOfRangeException>(() => projection[rows, 0]);
        Assert.Throws<IndexOutOfRangeException>(() => projection[0, columns]);
        Assert.Throws<IndexOutOfRangeException>(() => projection[new Point2(columns, 0)] = 0);
        Assert.Throws<IndexOutOfRangeException>(() => projection[rows, 0] = 0);
    }

    [Fact]
    public void Projection_RejectsNullGrid()
    {
        Assert.Throws<ArgumentNullException>(() => new ProjectedGrid2<int>(null!));
    }

    [Fact]
    public void Projection_RejectsInvalidOrientation()
    {
        var orientation = new GridOrientation(Rotation.Degree90, true);
        var projection = new ProjectedGrid2<int>(CreateBaseGrid()) { Orientation = orientation };

        Assert.Throws<ArgumentOutOfRangeException>(() => projection with { Orientation = new GridOrientation((Rotation)(-1), false) });
        Assert.Equal(orientation, projection.Orientation);
        Assert.Equal(45, projection[0, 0]);
    }
}
