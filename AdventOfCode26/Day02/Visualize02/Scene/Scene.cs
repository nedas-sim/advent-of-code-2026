namespace AdventOfCode26.Day02.Visualizer;

/// <summary>
/// Builds the scene for one frame. Pure: the same plan and frame always give the same items.
/// Each layer lives in its own file and appends its items in drawing order.
/// </summary>
static partial class Scene
{
    public static List<Item> Compose(Plan plan, Frame frame)
    {
        var items = new List<Item>();
        Ring(plan, frame, items);
        Strip(plan, frame, items);
        Bars(plan, frame, items);
        Compare(plan, frame, items);
        return items;
    }

    /// <summary>Choosing frames that show the options for the next move.</summary>
    static bool Choosing(Frame frame) => frame is { Stage: Stage.Choose, Sub: 1 };
}
