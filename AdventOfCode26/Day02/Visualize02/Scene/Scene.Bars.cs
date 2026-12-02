namespace AdventOfCode26.Day02.Visualizer;

static partial class Scene
{
    const double BarsX = 600, SlotW = 70, BarW = 44, Baseline = 380, MaxBarH = 190;

    /// <summary>
    /// Part 2: one bar per colour for how many of it are left to place. While choosing, each colour
    /// still left shows how far it would move the robot, and the furthest one is highlighted.
    /// </summary>
    static void Bars(Plan plan, Frame frame, List<Item> items)
    {
        if (!plan.Part2)
            return;

        int[] left = frame is { Stage: Stage.Count, Sub: 0 } ? new int[Plan.Ring.Length] : plan.Remaining(frame);
        double unit = MaxBarH / Math.Max(1, plan.Counts.Max());
        bool choosing = Choosing(frame);
        char here = Plan.Ring[plan.RobotAt(frame)];
        char best = choosing ? plan.Legs[frame.Leg].To : '\0';

        for (int c = 0; c < Plan.Ring.Length; c++)
        {
            char colour = Plan.Ring[c];
            double x = BarsX + c * SlotW + (SlotW - BarW) / 2;
            double h = left[c] * unit;
            bool isBest = colour == best;

            items.Add(new Item($"bar-{colour}", x, Baseline - h, BarW, h, Palette.Of(colour),
                Opacity: choosing && !isBest ? 0.35 : 1, Radius: 4));
            items.Add(new Item($"bar-count-{colour}", x - 13, Baseline - h - 24, BarW + 26, 22, Palette.Clear,
                Number: left[c], TextColor: isBest ? Palette.Picked : Palette.Dim));
            items.Add(new Item($"bar-label-{colour}", x + (BarW - 30) / 2, Baseline + 8, 30, 26, Palette.Of(colour),
                Radius: 5, Text: colour.ToString(), FontSize: 16, Bold: true, TextColor: Palette.Ink));

            if (choosing && left[c] > 0)
            {
                int distance = Solution01.GetDiff(here, colour);
                items.Add(new Item($"option-{colour}", x - 13, Baseline - h - 52, BarW + 26, 26,
                    isBest ? Palette.Picked : Palette.Clear, Radius: 6,
                    Text: $"+{distance}", FontSize: 16, Bold: isBest,
                    TextColor: isBest ? Palette.Ink : Palette.Text));
            }
        }

        items.Add(new Item("bars-label", BarsX, Baseline + 42, 420, 22, Palette.Clear,
            Text: choosing ? $"From {here}, each colour left moves the robot this far" : "Colours left to place",
            TextColor: Palette.Dim, Centered: false));
    }
}
