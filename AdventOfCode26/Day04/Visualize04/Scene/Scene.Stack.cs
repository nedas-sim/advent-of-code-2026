namespace AdventOfCode26.Day04.Visualizer;

static partial class Scene
{
    const double TapeY = 20, StackY = 90, StackH = 330, MaxCell = 48;

    /// <summary>Cell size and left edge of the stack window.</summary>
    static (double X0, double Cell) Grid(Shown s)
    {
        double cell = Math.Min(MaxCell, Math.Min(Plan.LeftW / s.Cols, StackH / s.VisibleRows));
        return (Plan.LeftX + (Plan.LeftW - s.Cols * cell) / 2, cell);
    }

    static double TapeCell(Plan plan, int barcode) => Math.Min(44, Plan.LeftW / plan.TapeCount(barcode));

    static (double X, double Y) TapeAt(Plan plan, int barcode, int i)
    {
        double cell = TapeCell(plan, barcode);
        double x0 = Plan.LeftX + (Plan.LeftW - plan.TapeCount(barcode) * cell) / 2;
        return (x0 + i * cell, TapeY);
    }

    static double PipDot(double cell) => Math.Clamp((cell - 6) / 3 - 1, 3, 10);
    static double PipsY(Shown s, double cell) => StackY + s.VisibleRows * cell + 10;
    static double PipsH(double cell) => 2 * PipDot(cell) + 6;
    static double InstructionsY(Shown s, double cell) => PipsY(s, cell) + PipsH(cell) + 8;

    /// <summary>The barcode on its tape, dim; part 2 shows its first colours only.</summary>
    static void Tape(Plan plan, Frame frame, Shown? shown, List<Item> items)
    {
        int b = shown?.Barcode ?? (plan.Part2 && frame.Stage == Stage.Sweep ? 0 : -1);
        if (b < 0)
            return;

        double cell = TapeCell(plan, b);
        string text = plan.Barcodes[b];
        for (int i = 0; i < plan.TapeCount(b); i++)
        {
            var (x, y) = TapeAt(plan, b, i);
            items.Add(Cell($"t{b}-{i}", x, y, cell, text[i], 0.22));
        }
    }

    /// <summary>
    /// The barcode cut into rows of k (or still on its tape), the AND band, the columns that ran dry,
    /// the colours each column can still be and, once a length fits, the instructions that print it.
    /// </summary>
    static void Stack(Plan plan, Frame frame, Shown? shown, List<Item> items)
    {
        if (shown is not { } s)
            return;

        int b = s.Barcode;
        if (s.OnTape)
        {
            double tape = TapeCell(plan, b);
            for (int i = 0; i < plan.TapeCount(b); i++)
            {
                var (x, y) = TapeAt(plan, b, i);
                items.Add(Cell($"c{b}-{i}", x, y, tape, s.Text[i], 1));
            }
            return;
        }

        var (x0, cell) = Grid(s);
        double pipsY = PipsY(s, cell), pipsH = PipsH(cell);

        // The rows the current step ANDs in, when they are inside the window.
        if (frame.Stage == Stage.And && s.Prev < s.VisibleRows)
        {
            int to = Math.Min(s.Applied, s.VisibleRows);
            items.Add(new Item("band", x0 - 6, StackY + s.Prev * cell - 3, s.Cols * cell + 12,
                (to - s.Prev) * cell + 6, Palette.Picked, Opacity: 0.3, Radius: 6));
        }

        for (int c = 0; c < s.Cols; c++)
        {
            if (s.Masks[c] == 0)
                items.Add(new Item($"dead{s.Offset + c}", x0 + c * cell - 2, StackY - 6, cell + 4,
                    pipsY + pipsH - StackY + 12, Palette.Error, Opacity: 0.3, Radius: 4));
        }

        for (int r = 0; r < s.VisibleRows; r++)
        {
            for (int c = 0; c < s.Cols; c++)
            {
                int i = r * s.K + s.Offset + c;
                if (i >= s.Text.Length)
                    continue;
                items.Add(Cell($"c{b}-{i}", x0 + c * cell, StackY + r * cell, cell, s.Text[i], 1));
            }
        }

        // Six pips per column, one per colour, lit while the column can still be that colour.
        double dot = PipDot(cell);
        for (int c = 0; c < s.Cols; c++)
        {
            int col = s.Offset + c;
            BarcodeValue mask = s.Masks[c];
            double left = x0 + c * cell + (cell - (3 * dot + 4)) / 2;

            if (mask == 0)
            {
                items.Add(new Item($"x{col}", x0 + c * cell, pipsY, cell, pipsH, Palette.Clear, Text: "✕",
                    FontSize: Math.Min(18, pipsH), Bold: true, TextColor: Palette.Error));
                continue;
            }

            for (int j = 0; j < 6; j++)
            {
                bool on = ((int)mask & (1 << j)) != 0;
                items.Add(new Item($"p{col}-{j}", left + j % 3 * (dot + 2), pipsY + 2 + j / 3 * (dot + 2), dot, dot,
                    Palette.Colours[j], Opacity: on ? 1 : 0.1, Radius: dot / 2));
            }
        }

        if (!(s.Verdict && s.Fits))
            return;

        double instructionsY = InstructionsY(s, cell);
        double h = Math.Min(cell, 24) - 2;
        for (int c = 0; c < s.Cols; c++)
        {
            int pick = Pick(s.Masks[c]);
            items.Add(new Item($"in{s.Offset + c}", x0 + c * cell + 1, instructionsY, cell - 2, h,
                pick < 0 ? Palette.Unknown : Palette.Colours[pick], Radius: 3,
                Text: pick < 0 && cell >= 18 ? "*" : null, FontSize: h * 0.6, TextColor: Palette.Dim));
        }
    }

    /// <summary>One barcode colour; '?' is grey with a question mark when there is room for one.</summary>
    static Item Cell(string key, double x, double y, double cell, char ch, double opacity)
    {
        double gap = cell >= 10 ? 2 : 1;
        bool unknown = ch == '?';
        return new Item(key, x + gap / 2, y + gap / 2, cell - gap, cell - gap,
            unknown ? Palette.Unknown : Palette.Of(ch), opacity, Radius: cell * 0.15,
            Text: unknown && cell >= 18 ? "?" : null, FontSize: cell * 0.45, TextColor: Palette.Dim);
    }
}
