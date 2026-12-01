namespace AdventOfCode26.Day01.Visualizer;

static partial class Scene
{
    /// <summary>
    /// Values being read. Batch s sits at the reading spot on step s and lands on its pile on step s + 1.
    /// Test input keeps its tokens stacked until the chart takes over; dots vanish once they land.
    /// </summary>
    static void Tokens(Plan plan, Frame frame, List<Item> items)
    {
        if (frame.Stage > Stage.Chart || (!plan.Detailed && frame.Stage != Stage.Group))
            return;

        int step = frame.Stage == Stage.Group ? frame.Step : plan.GroupSteps + 1;
        int end = Math.Min((step + 1) * plan.BatchSize, plan.N);
        int start = plan.Detailed ? 0 : Math.Max(0, (step - 1) * plan.BatchSize);

        for (int i = start; i < end; i++)
        {
            bool reading = i / plan.BatchSize == step;
            int pile = plan.PileOf[i];
            double landY = Plan.Baseline - (plan.Occurrence[i] + 1) * plan.Unit;

            if (plan.Detailed)
            {
                (double x, double y) = reading
                    ? (Plan.ReadX - plan.BarW / 2, Plan.ReadY)
                    : (plan.BarLeft(pile), landY + 2);
                items.Add(new Item($"tok-{i}", x, y, plan.BarW, plan.Unit - 4, Palette.Token,
                    Opacity: frame.Stage == Stage.Chart ? 0 : 1, Radius: 6,
                    Text: plan.Ids[i], FontSize: 18, Bold: true));
            }
            else
            {
                const double size = 5;
                double jitter = (i % plan.BatchSize - plan.BatchSize / 2.0) * 4;
                (double x, double y) = reading
                    ? (Plan.ReadX + jitter, Plan.ReadY)
                    : (plan.SlotCenter(pile) - size / 2, landY - size);
                items.Add(new Item($"dot-{i}", x, y, size, size, Palette.Dot, Radius: size / 2));
            }
        }
    }
}
