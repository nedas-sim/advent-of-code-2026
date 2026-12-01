namespace AdventOfCode26.Day01.Visualizer;

/// <summary>
/// Builds the scene for one frame. Pure: the same plan and frame always give the same items.
/// Each layer lives in its own file and appends its items in drawing order.
/// </summary>
static partial class Scene
{
    public static List<Item> Compose(Plan plan, Frame frame)
    {
        Camera camera = frame.Stage >= Stage.Pick ? plan.Zoom : Camera.Identity;
        var items = new List<Item>();
        Bars(plan, frame, camera, items);
        Tokens(plan, frame, items);
        Labels(plan, frame, camera, items);
        Equation(plan, frame, camera, items);
        return items;
    }

    static bool Highlighted(Frame frame) => frame.Stage > Stage.Pick || frame is { Stage: Stage.Pick, Sub: 1 };

    static int Slot(Plan plan, Frame frame, int pile) => frame.Stage >= Stage.Sort ? plan.RankOf[pile] : pile;
}
