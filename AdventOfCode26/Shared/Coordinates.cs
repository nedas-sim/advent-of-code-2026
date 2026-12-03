namespace AdventOfCode26.Shared;

public readonly record struct Coordinates(int Row, int Column)
{
    public bool IsWithinGrid<T>(Grid<T> grid)
    {
        return (Row, Column) switch
        {
            ( < 0, _) or (_, < 0) => false,
            (int row, int column) when row >= grid.RowCount || column >= grid.ColumnCount => false,
            _ => true,
        };
    }
}
