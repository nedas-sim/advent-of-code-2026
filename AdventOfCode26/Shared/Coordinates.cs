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
    
    public IEnumerable<Coordinates> GetCoordinatesAtManhattanDistance(int distance)
    {
        for (int dx = distance; dx >= -distance; dx--)
        {
            int dy = distance - Math.Abs(dx);
            
            yield return new Coordinates(Row + dx, Column + dy);

            if (dy is not 0)
            {
                yield return new Coordinates(Row + dx, Column - dy);
            }
        }
    }
}
