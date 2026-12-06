using AdventOfCode26.Shared;

namespace AdventOfCode26.Day03.Models;

public class Forest() : Grid<Forest, ForestTile>(x => ForestTile.Map[x])
{
    public IEnumerable<Coordinates> GetSameRowTreesToRight(int row, int col)
    {
        return Enumerable.Range(col + 1, ColumnCount - col - 1)
            .Select(x => new Coordinates(row, x))
            .Select(x => new
            {
                Coordinates = x,
                Tile = this[x],
            })
            .Where(x => x.Tile is ForestTile.Tree)
            .Select(x => x.Coordinates);
    }

    public IEnumerable<Coordinates> GetTreesToRight(int initialRow, int initialCol)
    {
        for (int row = initialRow; row < RowCount; row++)
        {
            for (int col = initialCol + 1; col < ColumnCount; col++)
            {
                Coordinates coordinates = (row, col);

                if (GetTileAt(coordinates) is ForestTile.Tree)
                {
                    yield return coordinates;
                }
            }
        }
    }
}
