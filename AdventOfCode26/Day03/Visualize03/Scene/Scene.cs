namespace AdventOfCode26.Day03.Visualizer;

/// <summary>
/// Builds the moving part of the scene for one frame. Pure: the same plan and frame always give the same items.
/// Each layer lives in its own file and appends its items in drawing order. The forest itself never moves,
/// so <see cref="Forest"/> draws it once per run, outside the per-frame tween.
/// </summary>
static partial class Scene
{
    public static List<Item> Compose(Plan plan, Frame frame)
    {
        var items = new List<Item>();
        Anchor(plan, frame, items);
        Squares(plan, frame, items);
        Counter(plan, frame, items);
        return items;
    }
}
