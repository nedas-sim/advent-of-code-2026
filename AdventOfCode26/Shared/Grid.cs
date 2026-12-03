namespace AdventOfCode26.Shared;

public abstract class Grid<T>(Func<char, T> tileMapFunc)
{
    private readonly List<List<T>> _rows = [];

    public int RowCount => _rows.Count;
    public int ColumnCount => _rows[0].Count;

    public static TGrid Create<TGrid>(TextInputOrFileName textInputOrFileName) 
        where TGrid : Grid<T>, new()
    {
        TGrid grid = new();

        IEnumerable<string> rows = textInputOrFileName switch
        {
            string textInput => textInput.Split(Environment.NewLine),
            FileName fileName => File.ReadAllLines(fileName.Value),
        };

        foreach (string row in rows)
        {
            grid.AddRow(row);
        }

        return grid;
    }

    public Option<T> GetTileAt(Coordinates coordinates)
    {
        return coordinates.IsWithinGrid(this)
            ? this[coordinates]
            : Option<T>.None;
    }

    private void AddRow(string row)
    {
        List<T> tiles = [ ..row.Select(tileMapFunc) ];
        _rows.Add(tiles);
    }

    public T this[Coordinates coordinates]
    {
        get => _rows[coordinates.Row][coordinates.Column];
        set => _rows[coordinates.Row][coordinates.Column] = value;
    }
}
