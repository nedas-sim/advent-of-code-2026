using AdventOfCode26.Day03.Models;
using AdventOfCode26.Shared;

namespace AdventOfCode26.Day03;

public class Solution01
{
    /// <summary>Four trees on the corners of a square, clockwise from the anchor.</summary>
    public readonly record struct Square(
        Coordinates TopLeft, Coordinates TopRight, Coordinates BottomRight, Coordinates BottomLeft);

    public static int Solve(TextInputOrFileName textInputOrFileName, PartOfDay partOfDay)
    {
        Forest forest = ReadForest(textInputOrFileName);

        return Anchors(forest)
            .Sum(anchor => SquaresAt(forest, anchor, partOfDay).Count);
    }

    public static Forest ReadForest(TextInputOrFileName textInputOrFileName) =>
        Forest.Create<Forest>(textInputOrFileName);

    /// <summary>Trees that can be a square's top-left corner, in reading order.</summary>
    public static IEnumerable<Coordinates> Anchors(Forest forest)
    {
        for (int row = 0; row < forest.RowCount - 1; row++)
        {
            for (int col = 0; col < forest.ColumnCount - 1; col++)
            {
                Coordinates topLeft = new(row, col);

                if (forest[topLeft] is ForestTile.Tree)
                {
                    yield return topLeft;
                }
            }
        }
    }

    /// <summary>The squares anchored at <paramref name="topLeft"/>, in the order they are found.</summary>
    public static IReadOnlyList<Square> SquaresAt(Forest forest, Coordinates topLeft, PartOfDay partOfDay) =>
        partOfDay switch
        {
            PartOfDay.Part1 => NonRotatedSquares(forest, topLeft),
            PartOfDay.Part2 => RotatedSquares(forest, topLeft),
        };

    private static IReadOnlyList<Square> NonRotatedSquares(Forest forest, Coordinates topLeft)
    {
        List<Square> squares = [];
        (int row, int col) = topLeft;

        IEnumerable<int> possibleSquareSidelengths = forest
            .GetSameRowTreesToRight(row, col)
            .Select(x => x.Column - col);

        foreach (int squareSidelength in possibleSquareSidelengths)
        {
            Coordinates topRight = new(row, col + squareSidelength);
            Coordinates bottomLeft = new(row + squareSidelength, col);
            Coordinates bottomRight = new(row + squareSidelength, col + squareSidelength);

            if (forest.GetTileAt(bottomLeft) is ForestTile.Tree &&
                forest.GetTileAt(bottomRight) is ForestTile.Tree)
            {
                squares.Add(new Square(topLeft, topRight, bottomRight, bottomLeft));
            }
        }

        return squares;
    }

    private static IReadOnlyList<Square> RotatedSquares(Forest forest, Coordinates topLeft)
    {
        List<Square> squares = [];

        IEnumerable<Coordinates> possibleTopRights = forest.GetTreesToRight(topLeft.Row, topLeft.Column);

        foreach (Coordinates topRight in possibleTopRights)
        {
            (Coordinates bottomLeft, Coordinates bottomRight) = GetPossibleBottomCorners(topLeft, topRight);

            if (forest.GetTileAt(bottomLeft) is ForestTile.Tree &&
                forest.GetTileAt(bottomRight) is ForestTile.Tree)
            {
                squares.Add(new Square(topLeft, topRight, bottomRight, bottomLeft));
            }
        }

        return squares;
    }

    private static (Coordinates BottomLeft, Coordinates BottomRight) GetPossibleBottomCorners(
        Coordinates topLeft, Coordinates topRight)
    {
        int dx = topRight.Column - topLeft.Column;
        int dy = topRight.Row - topLeft.Row;

        Coordinates bottomRight = new(topRight.Row + dx, topRight.Column - dy);
        Coordinates bottomLeft = new(topLeft.Row + dx, topLeft.Column - dy);

        return (bottomLeft, bottomRight);
    }
}
