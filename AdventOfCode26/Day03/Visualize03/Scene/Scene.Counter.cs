namespace AdventOfCode26.Day03.Visualizer;

static partial class Scene
{
    const double SideX = 660, SideW = 360;

    /// <summary>The right-hand panel: the running count, the lit anchor and the square on screen.</summary>
    static void Counter(Plan plan, Frame frame, List<Item> items)
    {
        bool total = frame.Stage is Stage.Total or Stage.Done;

        items.Add(Label("counter-label", 40, "Squares found", Palette.Dim, 16));
        items.Add(new Item("counter", SideX, 66, SideW, 96, Palette.Clear,
            Number: frame.Counted, FontSize: 76, Bold: true, TextColor: total ? Palette.Picked : Palette.Text,
            Centered: false));
        items.Add(Label("counter-of", 166,
            total ? $"in {plan.Trees.Count:N0} trees on a {plan.Rows}×{plan.Cols} map" : $"of {plan.N:N0}",
            Palette.Dim, 15));

        if (frame.Anchor >= 0)
        {
            Coordinates anchor = plan.Anchors[frame.Anchor];
            int here = plan.Hits.Count(h => h.Anchor == frame.Anchor);
            items.Add(Label("anchor-label", 230, "Top-left tree", Palette.Dim, 16));
            items.Add(Label("anchor-at", 256, $"row {anchor.Row}, column {anchor.Column}", Palette.Picked, 22));
            string most = frame.Busiest ? ", the most of any tree" : "";
            items.Add(Label("anchor-count", 290, $"anchors {here} square{(here == 1 ? "" : "s")}{most}",
                frame.Busiest ? Palette.Picked : Palette.Text, 15));
        }

        if (frame is { Stage: Stage.Square, Count: 1 })
        {
            Square square = plan.Hits[frame.First].Square;
            int across = square.TopRight.Column - square.TopLeft.Column;
            int down = square.TopRight.Row - square.TopLeft.Row;
            string side = down == 0 ? $"{across} across" : $"{across} across, {down} down";
            items.Add(Label("square-label", 350, $"Square {frame.First + 1:N0}", Palette.Dim, 16));
            items.Add(Label("square-side", 376, $"Top edge: {side}", Palette.Edge, 18));
            items.Add(Label("square-corners", 406,
                string.Join("  ", new[] { square.TopRight, square.BottomRight, square.BottomLeft }
                    .Select(c => $"({c.Row}, {c.Column})")),
                Palette.Text, 14));
        }

        items.Add(Label("rule", 560,
            plan.Part2 ? "Part 2: squares at any rotation" : "Part 1: grid-aligned squares only",
            Palette.Dim, 14));

        if (plan.SolveResult != plan.N)
            items.Add(Label("mismatch", 590, $"Mismatch: Solution01.Solve returns {plan.SolveResult:N0}",
                Palette.Error, 14));
    }

    static Item Label(string key, double y, string text, string color, double size) =>
        new(key, SideX, y, SideW, size * 1.6, Palette.Clear, Text: text, FontSize: size, TextColor: color,
            Centered: false);
}
