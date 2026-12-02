namespace AdventOfCode26.Day02.Visualizer;

static partial class Scene
{
    const double CompareY = 500, CompareBarX = 730, CompareMaxW = 190, CompareH = 28;

    /// <summary>
    /// Part 2: the part 1 distance (program as written) against the rearranged one, as two bars.
    /// Also the mismatch warning when the animation's answer differs from Solution01.
    /// </summary>
    static void Compare(Plan plan, Frame frame, List<Item> items)
    {
        if (plan.Part2 && frame.Stage >= Stage.Total)
        {
            bool shown = frame.Stage >= Stage.Compare;
            double max = Math.Max(plan.Total, plan.InputOrderTotal);
            (string Label, int Value, string Color)[] rows =
            [
                ("As written", plan.InputOrderTotal, Palette.Bar),
                ("Rearranged", plan.Total, Palette.Picked),
            ];

            for (int r = 0; r < rows.Length; r++)
            {
                var (label, value, color) = rows[r];
                double y = CompareY + r * (CompareH + 14);
                double w = shown ? value / max * CompareMaxW : 0;
                items.Add(new Item($"cmp-label-{r}", BarsX, y, 125, CompareH, Palette.Clear,
                    Text: label, TextColor: Palette.Dim, Centered: false, Opacity: shown ? 1 : 0));
                items.Add(new Item($"cmp-bar-{r}", CompareBarX, y, w, CompareH, color, Radius: 4, Opacity: shown ? 1 : 0));
                items.Add(new Item($"cmp-value-{r}", CompareBarX + w + 8, y, 100, CompareH, Palette.Clear,
                    Number: shown ? value : 0, Bold: true, TextColor: color, Centered: false, Opacity: shown ? 1 : 0));
            }

            int gain = plan.Total - plan.InputOrderTotal;
            items.Add(new Item("cmp-gain", BarsX, CompareY + 2 * (CompareH + 14), 420, 24, Palette.Clear,
                Text: $"{gain:+#,0;-#,0;0} by always taking the furthest move",
                TextColor: Palette.Picked, Centered: false, Opacity: shown ? 1 : 0));
        }

        if (frame.Stage == Stage.Done && plan.Total != plan.SolveResult)
        {
            items.Add(new Item("mismatch", 24, Plan.H - 30, Plan.W - 48, 22, Palette.Clear,
                Text: $"Mismatch: Solution01.Solve{(plan.Part2 ? 2 : 1)} returns {plan.SolveResult:N0}",
                TextColor: Palette.Error, Centered: false));
        }
    }
}
