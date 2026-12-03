using AdventOfCode26.Day03.Models;
using AdventOfCode26.Shared;

namespace AdventOfCode26.Day03;

public class Solution01
{
    public static int Solve(TextInputOrFileName textInputOrFileName, PartOfDay partOfDay)
    {
        Forest forest = Forest.Create<Forest>(textInputOrFileName);

        int squareCount = 0;

        for (int row = 0; row < forest.RowCount - 1; row++)
        {
            for (int col = 0; col < forest.ColumnCount - 1; col++)
            {
                Coordinates topLeft = new(row, col);

                if (forest[topLeft] is not ForestTile.Tree)
                {
                    continue;
                }

                squareCount += partOfDay switch
                {
                    PartOfDay.Part1 => CountNonRotatedSquares(forest, row, col),
                    PartOfDay.Part2 => CountRotatedSquares(forest, row, col),
                };
            }
        }
        
        return squareCount;
    }
    
    private static int CountNonRotatedSquares(Forest forest, int row, int col)
    {
        int squareCount = 0;
        
        IEnumerable<int> possibleSquareSidelengths = forest
            .GetSameRowTreesToRight(row, col)
            .Select(x => x.Column - col);

        foreach (int squareSidelength in possibleSquareSidelengths)
        {
            Coordinates bottomLeft = new(row + squareSidelength, col);
            Coordinates bottomRight = new(row + squareSidelength, col + squareSidelength);

            if (forest.GetTileAt(bottomLeft) is ForestTile.Tree && 
                forest.GetTileAt(bottomRight) is ForestTile.Tree)
            {
                squareCount++;
            }
        }

        return squareCount;
    }

    private static int CountRotatedSquares(Forest forest, int row, int col)
    {
        int squareCount = 0;
        Coordinates topLeft = new(row, col);
        
        IEnumerable<Coordinates> possibleTopRights = forest.GetTreesToRight(row, col);

        foreach (Coordinates topRight in possibleTopRights)
        {
            IEnumerable<Coordinates> bottomCorners = GetPossibleBottomCorners(topLeft, topRight);

            if (bottomCorners.Select(forest.GetTileAt).All(x => x is ForestTile.Tree))
            {
                squareCount++;
            }
        }

        return squareCount;
    }

    private static IEnumerable<Coordinates> GetPossibleBottomCorners(Coordinates topLeft, Coordinates topRight)
    {
        int dx = topRight.Column - topLeft.Column;
        int dy = topRight.Row - topLeft.Row;

        Coordinates bottomRight = new(topRight.Row + dx, topRight.Column - dy);
        Coordinates bottomLeft = new(topLeft.Row + dx, topLeft.Column - dy);

        return [bottomLeft, bottomRight];
    }
}
