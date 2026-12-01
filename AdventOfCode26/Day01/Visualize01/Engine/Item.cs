namespace AdventOfCode26.Day01.Visualizer;

/// <summary>
/// One drawable thing in the scene, in screen pixels. Items with the same key in two frames
/// are tweened; an item in only one of them fades in or out.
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
    bool Centered = true)
{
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
