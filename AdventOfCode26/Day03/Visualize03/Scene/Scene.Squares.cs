namespace AdventOfCode26.Day03.Visualizer;

static partial class Scene
{
    /// <summary>The squares on screen: four edges and four corner trees each. Keyed by hit, so each fades in and out.</summary>
    static void Squares(Plan plan, Frame frame, List<Item> items)
    {
        // Fast-forward batches are drawn light; the busiest tree's squares together keep their corners.
        bool batch = frame.Count > 1 && !frame.Busiest;
        double thickness = plan.Small ? 5 : batch ? 1.5 : 2.5;
        double corner = Math.Max(7, plan.Cell * 0.5);

        for (int i = frame.First; i < frame.First + frame.Count; i++)
        {
            Square square = plan.Hits[i].Square;
            Coordinates[] corners = [square.TopLeft, square.TopRight, square.BottomRight, square.BottomLeft];
            var points = corners.Select(plan.Centre).ToArray();

            for (int k = 0; k < 4; k++)
            {
                var (x1, y1) = points[k];
                var (x2, y2) = points[(k + 1) % 4];
                items.Add(Item.Line($"sq-{i}-edge-{k}", x1, y1, x2, y2, thickness, Palette.Edge,
                    opacity: batch ? 0.75 : 1));
            }

            if (batch)
                continue;

            for (int k = 0; k < 4; k++)
            {
                var (x, y) = points[k];
                items.Add(new Item($"sq-{i}-corner-{k}", x - corner / 2, y - corner / 2, corner, corner, Palette.Edge,
                    Radius: corner / 2));
            }
        }
    }
}
