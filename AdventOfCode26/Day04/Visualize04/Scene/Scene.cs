namespace AdventOfCode26.Day04.Visualizer;

/// <summary>
/// Builds the moving part of the scene for one frame. Pure: the same plan and frame always give the same items.
/// Each layer lives in its own file and appends its items in drawing order. Part 2's whole-loop strip is up to
/// 1,597 slivers that never move, so <see cref="Loop"/> draws it once, outside the per-frame tween.
/// </summary>
static partial class Scene
{
    public static List<Item> Compose(Plan plan, Frame frame)
    {
        var items = new List<Item>();
        Shown? shown = Resolve(plan, frame);
        Tape(plan, frame, shown, items);
        Stack(plan, frame, shown, items);
        SweepBar(plan, frame, items);
        Ticks(plan, frame, shown, items);
        Lens(plan, frame, items);
        Panel(plan, frame, shown, items);
        return items;
    }

    /// <summary>
    /// The stack on screen: barcode <see cref="Barcode"/> cut into <see cref="Rows"/> rows of <see cref="K"/>,
    /// the window starting at column <see cref="Offset"/>. <see cref="Masks"/> are the window's possible colours;
    /// rows <see cref="Prev"/>..<see cref="Applied"/> were ANDed by the current step.
    /// </summary>
    sealed record Shown(
        int Barcode, string Text, int K, int Rows, int Offset, bool OnTape, int Applied, int Prev,
        BarcodeValue[] Masks, bool Verdict, bool Fits, int DeadCol, int DeadRow)
    {
        public int Cols => Math.Min(K, Plan.MaxCols);
        public int VisibleRows => Math.Min(Rows, Plan.MaxRows);
    }

    static Shown? Resolve(Plan plan, Frame frame)
    {
        if (frame.Attempt >= 0)
        {
            Attempt a = plan.Attempts[frame.Attempt];
            int cols = Math.Min(a.K, Plan.MaxCols);
            BarcodeValue[] masks =
                frame.Offset > 0 ? a.Final.Skip(frame.Offset).Take(cols).ToArray()
                : frame.Step >= 0 ? a.Masks[frame.Step]
                : Enumerable.Repeat(BarcodeValue.MaxValue, cols).ToArray();
            int applied = frame.Step >= 0 ? a.Steps[frame.Step] : 0;
            int prev = frame.Step > 0 ? a.Steps[frame.Step - 1] : 0;
            return new Shown(a.Barcode, plan.Barcodes[a.Barcode], a.K, a.Rows, frame.Offset, frame.Step == -2,
                applied, prev, masks, frame.Verdict, a.Fits, a.DeadCol, a.DeadRow);
        }

        if (frame.Stage == Stage.Fast && frame.Barcode >= 0)
        {
            int b = frame.Barcode;
            int k = plan.Answers[b];
            BarcodeValue[] masks = Solution02.TryLength(plan.Models[b], k).PossibleValues
                .Take(Math.Min(k, Plan.MaxCols)).ToArray();
            int rows = (plan.Barcodes[b].Length + k - 1) / k;
            return new Shown(b, plan.Barcodes[b], k, rows, 0, false, rows, rows, masks, true, true, -1, -1);
        }

        return null;
    }

    /// <summary>The colour an instruction takes for a position: the first one left, or -1 when any will do.</summary>
    static int Pick(BarcodeValue mask) =>
        mask == BarcodeValue.MaxValue || mask == 0 ? -1 : System.Numerics.BitOperations.TrailingZeroCount((int)mask);

    static Item Text(string key, double x, double y, double w, string text, string color, double size,
        bool bold = false) =>
        new(key, x, y, w, size * 1.6, Palette.Clear, Text: text, FontSize: size, TextColor: color, Bold: bold,
            Centered: false);
}
