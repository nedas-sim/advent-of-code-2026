namespace AdventOfCode26.Shared;

public abstract class Grid<TSelf, T>(Func<char, T> tileMapFunc)
    where TSelf : Grid<TSelf, T>, new()
{
    private readonly List<List<T>> _rows = [];

    public int RowCount => _rows.Count;
    public int ColumnCount => _rows[0].Count;

    public static TSelf Create(FileNameOr<string> textInputOrFileName)
    {
        TSelf grid = new();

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
        return IsWithinGrid(coordinates)
            ? this[coordinates]
            : Option<T>.None;
    }
    
    private bool IsWithinGrid(Coordinates coordinates)
    {
        return (coordinates.Row, coordinates.Column) switch
        {
            ( < 0, _) or (_, < 0) => false,
            (int row, int column) when row >= RowCount || column >= ColumnCount => false,
            _ => true,
        };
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
