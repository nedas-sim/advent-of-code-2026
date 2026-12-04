namespace AdventOfCode26.Day04.Visualizer;

static partial class Scene
{
    const double LoopY = 505, LoopH = 24, TicksY = 596, TicksH = 18, MaxTicks = 100;

    /// <summary>Part 2 sweep: a bar as wide as the length tried, red where its first column runs dry.</summary>
    static void SweepBar(Plan plan, Frame frame, List<Item> items)
    {
        if (frame.Sweep < 0)
            return;

        SweepPoint p = plan.Sweep[frame.Sweep];
        double w = Plan.LeftW * p.K / plan.Answers[0];
        double col = Math.Max(3, w / p.K);
        double x = Plan.LeftX + w * p.DeadCol / p.K;

        items.Add(Text("sw-label", Plan.LeftX, 140, Plan.LeftW, $"{p.K:N0} instructions: {p.Rows:N0} rows of {p.K:N0}",
            Palette.Text, 16));
        items.Add(new Item("sw-bar", Plan.LeftX, 180, w, 40, Palette.PillIdle, Radius: 4));
        items.Add(new Item("sw-dead", x - col / 2 + w / p.K / 2, 170, col, 60, Palette.Error, Radius: 2));
        items.Add(Text("sw-note", Plan.LeftX, 240, Plan.LeftW,
            $"Column {p.DeadCol + 1:N0} is the first to run out of colours, at row {p.DeadRow + 1:N0}",
            Palette.Error, 14));
    }

    /// <summary>Part 2: every length from 1 to the answer, in bins; red once ruled out, green when it fits.</summary>
    static void Ticks(Plan plan, Frame frame, Shown? shown, List<Item> items)
    {
        if (!plan.Part2 || (frame.Attempt < 0 && frame.Sweep < 0))
            return;

        int answer = plan.Answers[0];
        bool fitShown = shown is { Verdict: true, Fits: true };
        int failed = frame.Sweep >= 0 ? plan.Sweep[frame.Sweep].K
            : shown is { } s ? (s.Verdict && !s.Fits ? s.K : s.K - 1)
            : 0;

        int bins = (int)Math.Min(answer, MaxTicks);
        double bw = Plan.LeftW / bins;
        items.Add(Text("tick-label", Plan.LeftX, TicksY - 24, Plan.LeftW,
            $"Lengths 1 to {answer:N0}: red is ruled out, green prints the barcode", Palette.Dim, 13));

        for (int i = 0; i < bins; i++)
        {
            int lo = i * answer / bins + 1, hi = (i + 1) * answer / bins;
            (string color, double opacity) =
                hi == answer && fitShown ? (Palette.Fit, 1.0)
                : hi <= failed ? (Palette.Error, 0.85)
                : lo <= failed ? (Palette.Error, 0.4)
                : (Palette.PillIdle, 1.0);
            items.Add(new Item($"tick{i}", Plan.LeftX + i * bw, TicksY, Math.Max(1, bw - 1.5), TicksH, color,
                opacity, Radius: Math.Min(3, bw / 3)));
        }
    }

    /// <summary>Whether the whole-loop strip is on screen: from the finale's first pan to the end.</summary>
    public static bool LoopShown(Plan plan, Frame frame) =>
        plan.ShowsLoop && frame.Stage is Stage.Fit or Stage.Total or Stage.Done;

    /// <summary>The window's place on the whole-loop strip.</summary>
    static void Lens(Plan plan, Frame frame, List<Item> items)
    {
        if (!LoopShown(plan, frame))
            return;

        double per = Plan.LeftW / plan.Answers[0];
        items.Add(new Item("lens", Plan.LeftX + frame.Offset * per - 2, LoopY - 5,
            Math.Max(6, Plan.MaxCols * per) + 4, LoopH + 10, Palette.Text, Opacity: 0.45, Radius: 3));
    }

    /// <summary>
    /// Part 2's winning loop, every instruction a sliver in its colour (grey: any colour will do), with runs of one
    /// colour merged. Static, so <see cref="SceneCanvas"/> draws it once.
    /// </summary>
    public static Element[] Loop(Plan plan)
    {
        BarcodeValue[] final = plan.Attempts[^1].Final;
        double per = Plan.LeftW / final.Length;
        var items = new List<Item>
        {
            new("loop-bg", Plan.LeftX - 4, LoopY - 4, Plan.LeftW + 8, LoopH + 8, Palette.Panel, Radius: 4),
            Text("loop-label", Plan.LeftX, LoopY + LoopH + 6, Plan.LeftW,
                $"The whole loop: {final.Length:N0} instructions. The box marks the columns above.", Palette.Dim, 13),
        };

        int start = 0;
        for (int c = 1; c <= final.Length; c++)
        {
            if (c < final.Length && Pick(final[c]) == Pick(final[start]))
                continue;
            int pick = Pick(final[start]);
            items.Add(new Item($"run{start}", Plan.LeftX + start * per, LoopY, (c - start) * per, LoopH,
                pick < 0 ? Palette.Unknown : Palette.Colours[pick]));
            start = c;
        }

        return items.Select(SceneItem.Render).ToArray();
    }
}
