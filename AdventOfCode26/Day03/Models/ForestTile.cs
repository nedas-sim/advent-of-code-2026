namespace AdventOfCode26.Day03.Models;

public enum ForestTile
{
    Ground = 1,
    Tree,
}

public static class ForestTileExtensions
{
    extension(ForestTile)
    {
        public static Dictionary<char, ForestTile> Map => new()
        {
            {
                '.', ForestTile.Ground
            },
            {
                '#', ForestTile.Tree
            },
        };
    }
}
