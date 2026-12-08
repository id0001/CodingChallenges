using System.Diagnostics.CodeAnalysis;

namespace CodingChallenge.Utilities;

public sealed record ProjectedGrid2<T>
{
    [SetsRequiredMembers]
    public ProjectedGrid2(Grid2<T> grid)
    {
        Grid = grid;
    }

    [SetsRequiredMembers]
    public ProjectedGrid2(Grid2<T> grid, GridOrientation orientation)
    {
        Grid = grid;
        Orientation = orientation;
    }

    public required Grid2<T> Grid
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            field = value;
        }
    }

    public GridOrientation Orientation
    {
        get;
        init
        {
            if (value.Rotation is not (Rotation.Degree0 or Rotation.Degree90 or Rotation.Degree180 or Rotation.Degree270))
                throw new ArgumentOutOfRangeException(nameof(value), value, "Invalid grid rotation.");

            field = value;
        }
    } = GridOrientation.None;

    public int RowCount => IsWidthHeightFlipped ? Grid.ColumnCount : Grid.RowCount;

    public int ColumnCount => IsWidthHeightFlipped ? Grid.RowCount : Grid.ColumnCount;

    public T this[int row, int col]
    {
        get => Grid[GetGridCoordinates(row, col)];
        set => Grid[GetGridCoordinates(row, col)] = value;
    }

    public T this[Point2 coords]
    {
        get => this[coords.Y, coords.X];
        set => this[coords.Y, coords.X] = value;
    }

    private bool IsWidthHeightFlipped => Orientation.Rotation is Rotation.Degree90 or Rotation.Degree270;

    private Point2 GetGridCoordinates(int row, int col)
    {
        if ((uint)row >= (uint)RowCount || (uint)col >= (uint)ColumnCount)
            throw new IndexOutOfRangeException();

        var rows = Grid.RowCount;
        var columns = Grid.ColumnCount;
        var (gridRow, gridColumn) = Orientation.Rotation switch
        {
            Rotation.Degree0 => (row, col),
            Rotation.Degree90 => (rows - 1 - col, row),
            Rotation.Degree180 => (rows - 1 - row, columns - 1 - col),
            Rotation.Degree270 => (col, columns - 1 - row),
            _ => throw new InvalidOperationException("Invalid grid rotation.")
        };

        if (Orientation.Flipped)
            gridColumn = columns - 1 - gridColumn;

        return new Point2(gridColumn, gridRow);
    }
}
