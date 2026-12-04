namespace AdventOfCode26.Day04.Visualizer;

static partial class Scene
{
    const double SideX = 700, SideW = 320, BarsBase = 556, BarsH = 160;

    /// <summary>
    /// The right-hand panel: which barcode, the length being tried, what the last step found, the running total
    /// and, in part 1, how many barcodes needed each length.
    /// </summary>
    static void Panel(Plan plan, Frame frame, Shown? shown, List<Item> items)
    {
        bool total = frame.Stage is Stage.Total or Stage.Done;

        string who = plan.Part2 ? $"One barcode of {plan.Barcodes[0].Length:N0} colours"
            : shown is { } b ? $"Barcode {b.Barcode + 1:N0} of {plan.N:N0}"
            : $"{plan.N:N0} barcodes";
        items.Add(Text("who", SideX, 20, SideW, who, Palette.Dim, 16));

        int? k = frame.Sweep >= 0 ? plan.Sweep[frame.Sweep].K : shown?.K;
        if (k is { } length)
        {
            (string status, string color) = Status(plan, frame, shown);
            items.Add(Text("k-label", SideX, 54, SideW, "Instructions in the loop", Palette.Dim, 14));
            items.Add(new Item("k", SideX, 76, SideW, 60, Palette.Clear, Number: length, FontSize: 46, Bold: true,
                TextColor: color, Centered: false));
            items.Add(Text("status", SideX, 142, SideW, status, color, 15));
        }

        if (!plan.Part2)
        {
            items.Add(Text("counted-label", SideX, 196, SideW,
                total ? "Instructions for every barcode" : "Instructions so far", Palette.Dim, 16));
            items.Add(new Item("counted", SideX, 220, SideW, 70, Palette.Clear, Number: frame.Counted, FontSize: 54,
                Bold: true, TextColor: total ? Palette.Picked : Palette.Text, Centered: false));
            Histogram(plan, frame, items);
        }
        else if (total)
        {
            items.Add(Text("counted-label", SideX, 196, SideW, "Fewest instructions", Palette.Dim, 16));
            items.Add(new Item("counted", SideX, 220, SideW, 70, Palette.Clear, Number: plan.Answers[0],
                FontSize: 54, Bold: true, TextColor: Palette.Picked, Centered: false));
        }

        items.Add(Text("rule", SideX, 592, SideW,
            plan.Part2 ? "Part 2: all lines are one barcode" : "Part 1: each line is its own barcode",
            Palette.Dim, 13));

        if (plan.SolveResult != plan.Result)
            items.Add(Text("mismatch", SideX, 614, SideW, $"Mismatch: Solution02 returns {plan.SolveResult:N0}",
                Palette.Error, 13));
    }

    static (string Text, string Color) Status(Plan plan, Frame frame, Shown? shown)
    {
        if (frame.Sweep >= 0)
        {
            SweepPoint p = plan.Sweep[frame.Sweep];
            return ($"✕ column {p.DeadCol + 1:N0} empties at row {p.DeadRow + 1:N0}", Palette.Error);
        }

        Shown s = shown!;
        string rows = s.Rows == 1 ? "1 row" : $"{s.Rows:N0} rows";
        if (s.Verdict && s.Fits)
            return ("✓ every column keeps a colour", Palette.Fit);
        if (s.Verdict)
            return ($"✕ column {s.DeadCol + 1:N0} empties at row {s.DeadRow + 1:N0}", Palette.Error);
        if (s.OnTape)
            return (plan.Part2 ? "Cut it into rows next" : s.Text, Palette.Picked);
        if (frame.Stage == Stage.And)
            return ($"ANDed {s.Applied:N0} of {rows}", Palette.Picked);
        return ($"Cut into {rows} of {s.K:N0}", Palette.Picked);
    }

    /// <summary>One bar per answer length: how many of the finished barcodes needed that many instructions.</summary>
    static void Histogram(Plan plan, Frame frame, List<Item> items)
    {
        var counts = new int[plan.MaxAnswer + 1];
        for (int i = 0; i < frame.Finished; i++)
            counts[plan.Answers[i]]++;

        items.Add(Text("bars-label", SideX, BarsBase - BarsH - 50, SideW, "Barcodes by fewest instructions",
            Palette.Dim, 14));

        double bw = SideW / plan.MaxAnswer;
        for (int k = 1; k <= plan.MaxAnswer; k++)
        {
            double h = BarsH * counts[k] / plan.MaxCount;
            double x = SideX + (k - 1) * bw;
            items.Add(new Item($"bar{k}", x + 3, BarsBase - h, bw - 6, Math.Max(h, 1), Palette.Picked, Radius: 3));
            items.Add(new Item($"bar-n{k}", x, BarsBase - h - 22, bw, 20, Palette.Clear, Number: counts[k],
                FontSize: 12, TextColor: Palette.Text));
            items.Add(new Item($"bar-k{k}", x, BarsBase + 2, bw, 20, Palette.Clear, Text: k.ToString(),
                FontSize: 13, TextColor: Palette.Dim));
        }
    }
}
