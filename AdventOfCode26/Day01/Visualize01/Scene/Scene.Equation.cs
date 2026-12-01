namespace AdventOfCode26.Day01.Visualizer;

static partial class Scene
{
    /// <summary>The picked IDs as chips: under their bars while picking, then in a × b × c = result.</summary>
    static void Equation(Plan plan, Frame frame, Camera camera, List<Item> items)
    {
        bool picking = frame is { Stage: Stage.Pick, Sub: 1 };
        if (!picking && frame.Stage < Stage.Multiply)
            return;

        const double chipW = 104, chipH = 36, opW = 40, resultW = 300, rowY = 578;
        double pitch = chipW + opW;
        double rowX = (Plan.W - (plan.Picked.Count * pitch + resultW)) / 2;

        if (picking && plan.TiedOutside > 0)
        {
            items.Add(new Item("tie-note", 24, 16, Plan.W - 48, 22, Palette.Clear,
                Text: $"{plan.TiedOutside} more ID{(plan.TiedOutside == 1 ? "" : "s")} also appear ×{plan.CutoffCount}. " +
                      "Equal counts keep input order, so the ones seen first win.",
                TextColor: Palette.Tie, Centered: false));
        }

        for (int r = 0; r < plan.Picked.Count; r++)
        {
            (double x, double y) = picking
                ? (camera.X(plan.SlotCenter(r)) - chipW / 2, Plan.Baseline + 4)
                : (rowX + r * pitch, rowY);
            items.Add(new Item($"chip-{r}", x, y, chipW, chipH, Palette.Picked, Radius: 8,
                Text: plan.Picked[r].Id, FontSize: 20, Bold: true, TextColor: Palette.Ink));
        }

        if (frame.Stage < Stage.Multiply)
            return;

        for (int r = 0; r < plan.Picked.Count; r++)
        {
            items.Add(new Item($"op-{r}", rowX + r * pitch + chipW, rowY, opW, chipH, Palette.Clear,
                Text: r == plan.Picked.Count - 1 ? "=" : "×", FontSize: 24));
        }

        bool done = frame.Stage == Stage.Done;
        items.Add(new Item("result", rowX + plan.Picked.Count * pitch + 8, rowY - 4, resultW, chipH + 8, Palette.Clear,
            Number: frame.Sub == 1 ? plan.Result : 0, FontSize: 28, Bold: true,
            TextColor: done ? Palette.Picked : Palette.Text, Centered: false));

        if (done && plan.Result != plan.SolveResult)
        {
            items.Add(new Item("mismatch", 24, Plan.H - 30, Plan.W - 48, 22, Palette.Clear,
                Text: $"Mismatch: Solution01.Solve returns {plan.SolveResult:N0}",
                TextColor: Palette.Error, Centered: false));
        }
    }
}
