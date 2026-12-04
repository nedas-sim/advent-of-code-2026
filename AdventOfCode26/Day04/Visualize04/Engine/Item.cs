namespace AdventOfCode26.Day04.Visualizer;

/// <summary>
/// One drawable thing in the scene, in screen pixels. Items with the same key in two frames
/// are tweened; an item in only one of them fades in or out.
/// A box spans X, Y, W, H. A line (<see cref="X2"/> and <see cref="Y2"/> set) runs from X, Y to X2, Y2,
/// <see cref="W"/> pixels thick.
/// </summary>
sealed record Item(
    string Key,
    double X, double Y, double W, double H,
    string Color,
    double Opacity = 1,
    double Radius = 0,
    string? Text = null,
    double? Number = null,
    double FontSize = 14,
    bool Bold = false,
    string TextColor = Palette.Text,
    bool Centered = true,
    double? X2 = null,
    double? Y2 = null)
{
    public bool IsLine => X2 is not null && Y2 is not null;

    public static Item Line(string key, double x1, double y1, double x2, double y2, double thickness, string color,
        double opacity = 1) =>
        new(key, x1, y1, thickness, 0, color, opacity, X2: x2, Y2: y2);

    public static Item Lerp(Item? a, Item? b, double t)
    {
        if (a is null) return b! with { Opacity = b.Opacity * t };
        if (b is null) return a with { Opacity = a.Opacity * (1 - t) };

        Item late = t < 0.5 ? a : b;
        return late with
        {
            X = Mix(a.X, b.X, t),
            Y = Mix(a.Y, b.Y, t),
            W = Mix(a.W, b.W, t),
            H = Mix(a.H, b.H, t),
            X2 = a.X2 is { } ax && b.X2 is { } bx ? Mix(ax, bx, t) : b.X2,
            Y2 = a.Y2 is { } ay && b.Y2 is { } by ? Mix(ay, by, t) : b.Y2,
            Opacity = Mix(a.Opacity, b.Opacity, t),
            Number = a.Number is { } from && b.Number is { } to ? Mix(from, to, t) : b.Number,
        };
    }

    /// <summary>Tweens a whole scene, matching items by key, with ease-in-out.</summary>
    public static List<Item> Tween(List<Item> from, List<Item> to, double t)
    {
        double eased = t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;
        Dictionary<string, Item> before = from.ToDictionary(i => i.Key);
        var result = new List<Item>(to.Count + 16);
        foreach (Item b in to)
        {
            before.Remove(b.Key, out Item? a);
            result.Add(Lerp(a, b, eased));
        }
        foreach (Item a in before.Values)
            result.Add(Lerp(a, null, eased));
        return result;
    }

    static double Mix(double a, double b, double t) => a + (b - a) * t;
}
