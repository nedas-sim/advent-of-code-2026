namespace AdventOfCode26.Day02.Visualizer;

static partial class Scene
{
    const double StripX = 600, StripY = 56, ChipW = 26, ChipH = 32, ChipPitch = 29;
    const int Behind = 9, Ahead = 4;

    /// <summary>
    /// A window onto the program around the current move, scrolling as the robot walks, and a line
    /// describing the move. Part 2 shows the original program while counting, then the rearranged
    /// program growing one choice at a time.
    /// </summary>
    static void Strip(Plan plan, Frame frame, List<Item> items)
    {
        bool counting = frame.Stage == Stage.Count;
        bool rearranged = plan.Part2 && !counting;
        string program = counting ? plan.Program : plan.Route;
        string prefix = counting ? "orig" : "prog";

        items.Add(new Item("strip-label", StripX, StripY - 30, 420, 22, Palette.Clear,
            Text: rearranged ? "Rearranged program" : "Program", TextColor: Palette.Dim, Centered: false));

        int cursor = counting ? 0 : Math.Min(frame.Leg, plan.N);
        // Part 2 builds the rearranged program as it goes: only chosen letters are shown.
        int shown = !rearranged || frame.Stage >= Stage.Total ? program.Length
            : frame.Fast ? frame.Leg
            : frame.Leg + (frame.Hop > 0 || frame.Sub == 1 ? 1 : 0);

        for (int i = Math.Max(0, cursor - Behind); i <= Math.Min(cursor + Ahead, Math.Min(shown, program.Length) - 1); i++)
        {
            bool current = i == cursor && !counting && frame.Stage < Stage.Total;
            items.Add(new Item($"{prefix}-{i}", StripX + (i - cursor + Behind) * ChipPitch, StripY - (current ? 6 : 0),
                ChipW, ChipH, Palette.Of(program[i]),
                Opacity: counting || frame.Stage >= Stage.Total ? 0.9 : i < cursor ? 0.3 : current ? 1 : 0.7,
                Radius: 5, Text: program[i].ToString(), FontSize: 16, Bold: current, TextColor: Palette.Ink));
        }

        if (program.Length > cursor + Ahead + 1 && shown > cursor + Ahead + 1)
        {
            items.Add(new Item("strip-more", StripX + (Ahead + Behind + 1) * ChipPitch, StripY, 60, ChipH, Palette.Clear,
                Text: "…", FontSize: 18, TextColor: Palette.Dim, Centered: false));
        }

        // The move being made.
        double infoY = plan.Part2 ? 462 : 200;
        if (plan.ActiveLeg(frame) is { } leg && frame.Stage is Stage.Walk or Stage.Choose && !frame.Fast)
        {
            Leg l = plan.Legs[leg];
            items.Add(new Item("move-info", StripX, infoY, 420, 40, Palette.Clear,
                Text: $"{l.From} → {l.To}   +{l.Distance}", FontSize: 30, Bold: true, Centered: false));
            items.Add(new Item("move-note", StripX, infoY + 42, 420, 22, Palette.Clear,
                Text: l.From == l.To ? "same colour: a full lap" : $"{l.Distance} waypoint{(l.Distance == 1 ? "" : "s")} clockwise",
                TextColor: Palette.Dim, Centered: false));
        }
        else if (frame.Fast)
        {
            items.Add(new Item("move-info", StripX, infoY, 420, 40, Palette.Clear,
                Text: "fast-forward ⏩", FontSize: 30, Bold: true, TextColor: Palette.Dim, Centered: false));
        }
    }
}
