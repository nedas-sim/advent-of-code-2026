namespace AdventOfCode26.Day01.Visualizer;

static partial class Scene
{
    /// <summary>One bar per distinct ID, growing up from the baseline.</summary>
    static void Bars(Plan plan, Frame frame, Camera camera, List<Item> items)
    {
        int[] counts = frame.Stage == Stage.Group
            ? LandedCounts(plan, frame.Step)
            : plan.Piles.Select(p => p.Count).ToArray();
        bool highlight = Highlighted(frame);
        bool hidden = plan.Detailed && frame.Stage == Stage.Group; // test input shows tokens instead

        for (int p = 0; p < plan.K; p++)
        {
            int rank = plan.RankOf[p];
            string color = !highlight ? Palette.Bar
                : rank < plan.Picked.Count ? Palette.Picked
                : plan.IsTie(rank) ? Palette.Tie
                : Palette.Bar;
            double h = counts[p] * plan.Unit * camera.Sy;

            items.Add(new Item(
                $"bar-{plan.Piles[p].Id}",
                X: camera.X(plan.BarLeft(Slot(plan, frame, p))),
                Y: camera.Y(Plan.Baseline) - h,
                W: plan.BarW * camera.Sx,
                H: h,
                Color: color,
                Opacity: hidden ? 0 : highlight && color == Palette.Bar ? 0.35 : 1,
                Radius: plan.Detailed ? 6 : 0));
        }
    }

    static int[] LandedCounts(Plan plan, int step)
    {
        var counts = new int[plan.K];
        int landed = Math.Min(step * plan.BatchSize, plan.N);
        for (int i = 0; i < landed; i++)
            counts[plan.PileOf[i]]++;
        return counts;
    }
}
