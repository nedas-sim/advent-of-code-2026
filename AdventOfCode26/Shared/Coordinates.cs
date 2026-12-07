namespace AdventOfCode26.Shared;

public readonly record struct Coordinates(int Row, int Column)
{
    public static implicit operator Coordinates((int, int) tuple) => new(tuple.Item1, tuple.Item2);
    
    public static Coordinates Origin => new(0, 0);
    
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

    public Coordinates Add(Coordinates other)
    {
        return (Row + other.Row, Column + other.Column);
    }

    public Coordinates Subtract(Coordinates other)
    {
        return (Row - other.Row, Column - other.Column);
    }
}
