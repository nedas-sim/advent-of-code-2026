namespace AdventOfCode26.Day02.Visualizer;

static partial class Scene
{
    const int TrackDots = 5;

    /// <summary>
    /// The six waypoints on a ring, the track between them (lit along the leg being walked),
    /// the robot as a halo behind its waypoint, and the running distance in the middle.
    /// </summary>
    static void Ring(Plan plan, Frame frame, List<Item> items)
    {
        // Track: the gaps the current leg has crossed so far light up.
        var lit = new HashSet<int>();
        if (frame.Hop > 0)
        {
            int from = Plan.Pos(plan.Legs[frame.Leg].From);
            for (int k = 0; k < frame.Hop; k++)
                lit.Add((from + k) % Plan.Ring.Length);
        }

        for (int gap = 0; gap < Plan.Ring.Length; gap++)
        {
            for (int k = 1; k <= TrackDots; k++)
            {
                bool on = lit.Contains(gap);
                double size = on ? 11 : 7;
                (double x, double y) = Plan.OnRing(gap + k / (TrackDots + 1.0));
                items.Add(new Item($"track-{gap}-{k}", x - size / 2, y - size / 2, size, size,
                    on ? Palette.Picked : Palette.Track, Radius: size / 2));
            }
        }

        // Robot: a halo that the waypoint it stands on is drawn over.
        const double halo = Plan.StationD + 26;
        (double rx, double ry) = Plan.OnRing(plan.RobotAt(frame));
        items.Add(new Item("robot", rx - halo / 2, ry - halo / 2, halo, halo, Palette.Robot, Radius: halo / 2));

        for (int s = 0; s < Plan.Ring.Length; s++)
        {
            char colour = Plan.Ring[s];
            (double x, double y) = Plan.OnRing(s);
            items.Add(new Item($"station-{colour}", x - Plan.StationD / 2, y - Plan.StationD / 2,
                Plan.StationD, Plan.StationD, Palette.Of(colour), Radius: Plan.StationD / 2,
                Text: colour.ToString(), FontSize: 26, Bold: true, TextColor: Palette.Ink));
        }

        // Centre: moves made and distance so far.
        bool finished = frame.Stage >= Stage.Total;
        int moves = frame.Leg + (frame.Hop > 0 ? 1 : 0);
        items.Add(new Item("moves", Plan.Cx - 130, Plan.Cy - 74, 260, 22, Palette.Clear,
            Text: $"move {moves:N0} / {plan.N:N0}", TextColor: Palette.Dim));
        items.Add(new Item("distance", Plan.Cx - 130, Plan.Cy - 46, 260, 60, Palette.Clear,
            Number: plan.DistanceAt(frame), FontSize: finished ? 50 : 44, Bold: true,
            TextColor: finished ? Palette.Picked : Palette.Text));
        items.Add(new Item("distance-label", Plan.Cx - 130, Plan.Cy + 18, 260, 22, Palette.Clear,
            Text: "distance travelled", TextColor: Palette.Dim));
    }
}
