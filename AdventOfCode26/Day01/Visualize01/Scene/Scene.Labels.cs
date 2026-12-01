namespace AdventOfCode26.Day01.Visualizer;

static partial class Scene
{
    /// <summary>ID and count labels, kept at a readable size whatever the zoom.</summary>
    static void Labels(Plan plan, Frame frame, Camera camera, List<Item> items)
    {
        if (frame.Stage == Stage.Group)
            return;
        // Big inputs: labels only make sense once zoomed in, so wait for the zoom to land.
        if (!plan.Detailed && (frame.Stage < Stage.Pick || frame is { Stage: Stage.Pick, Sub: 0 }))
            return;

        bool highlight = Highlighted(frame);
        const double labelW = 90, labelH = 22;

        for (int p = 0; p < plan.K; p++)
        {
            int rank = plan.RankOf[p];
            double cx = camera.X(plan.SlotCenter(Slot(plan, frame, p)));
            if (plan.SlotW * camera.Sx < 28 || cx < -labelW || cx > Plan.W + labelW)
                continue;

            IdCount pile = plan.Piles[p];
            bool picked = highlight && rank < plan.Picked.Count;
            bool tie = highlight && plan.IsTie(rank);
            double top = camera.Y(Plan.Baseline) - pile.Count * plan.Unit * camera.Sy;

            items.Add(new Item($"count-{pile.Id}", cx - labelW / 2, top - labelH - 4, labelW, labelH, Palette.Clear,
                Text: $"×{pile.Count}", FontSize: 14,
                TextColor: picked ? Palette.Picked : tie ? Palette.Tie : Palette.Dim));

            if (picked)
                continue; // the picked IDs become chips, see Scene.Equation

            items.Add(new Item($"id-{pile.Id}", cx - labelW / 2, Plan.Baseline + 8, labelW, labelH, Palette.Clear,
                Text: tie ? $"{pile.Id} (tie)" : pile.Id, FontSize: 16, Bold: true,
                TextColor: tie ? Palette.Tie : Palette.Text));
        }
    }
}
