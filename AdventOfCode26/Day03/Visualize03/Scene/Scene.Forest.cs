namespace AdventOfCode26.Day03.Visualizer;

static partial class Scene
{
    /// <summary>
    /// The map: a panel, a tree per '#' and, on small maps, a faint dot per '.'.
    /// Static for the whole run; up to a few thousand elements, so it is drawn once, not every frame.
    /// </summary>
    public static Element[] Forest(Plan plan)
    {
        double cell = plan.Cell;
        var items = new List<Item>
        {
            new("panel", Plan.PanelX - 8, Plan.PanelY - 8, Plan.PanelSize + 16, Plan.PanelSize + 16, Palette.Panel,
                Radius: 10),
        };

        if (plan.Small)
        {
            var trees = plan.Trees.ToHashSet();
            double dot = cell * 0.14;
            for (int row = 0; row < plan.Rows; row++)
            for (int col = 0; col < plan.Cols; col++)
            {
                var c = new Coordinates(row, col);
                if (trees.Contains(c))
                    continue;
                var (x, y) = plan.Centre(c);
                items.Add(new Item($"ground-{row}-{col}", x - dot / 2, y - dot / 2, dot, dot, Palette.Ground,
                    Radius: dot / 2));
            }
        }

        double size = Math.Max(2, cell * (plan.Small ? 0.42 : 0.7));
        foreach (Coordinates tree in plan.Trees)
        {
            var (x, y) = plan.Centre(tree);
            items.Add(new Item($"tree-{tree.Row}-{tree.Column}", x - size / 2, y - size / 2, size, size, Palette.Tree,
                Radius: size / 2));
        }

        return items.Select(SceneItem.Render).ToArray();
    }
}
