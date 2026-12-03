namespace AdventOfCode26.Day03.Visualizer;

static partial class Scene
{
    /// <summary>The lit top-left tree: a gold dot in a soft halo, sliding from one anchor to the next.</summary>
    static void Anchor(Plan plan, Frame frame, List<Item> items)
    {
        if (frame.Anchor < 0)
            return;

        var (x, y) = plan.Centre(plan.Anchors[frame.Anchor]);
        double halo = Math.Max(22, plan.Cell * 1.3);
        double core = Math.Max(8, plan.Cell * 0.55);

        items.Add(new Item("anchor-halo", x - halo / 2, y - halo / 2, halo, halo, Palette.Picked,
            Opacity: 0.25, Radius: halo / 2));
        items.Add(new Item("anchor-core", x - core / 2, y - core / 2, core, core, Palette.Picked,
            Radius: core / 2));
    }
}
