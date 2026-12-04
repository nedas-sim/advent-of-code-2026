namespace AdventOfCode26.Day04.Visualizer;

static class Palette
{
    public const string Scene = "#141821";
    public const string Panel = "#1C2230";
    public const string Unknown = "#353B48";
    public const string Picked = "#F2B705";
    public const string Fit = "#3DD68C";
    public const string Text = "#E6E9EF";
    public const string Dim = "#8A93A6";
    public const string Error = "#FF5C5C";
    public const string Ink = "#10131A";
    public const string PillIdle = "#262C38";
    public const string Clear = "#00000000";

    public const string Red = "#E5484D";
    public const string Orange = "#F78B2F";
    public const string Yellow = "#F5D90A";
    public const string Green = "#30A46C";
    public const string Blue = "#3E8EF7";
    public const string Violet = "#9E6CE0";

    /// <summary>The barcode colours in <see cref="BarcodeValue"/> bit order: r, o, y, g, b, v.</summary>
    public static readonly string[] Colours = [Red, Orange, Yellow, Green, Blue, Violet];

    public static string Of(char c) => Colours["roygbv".IndexOf(c)];

    static readonly Dictionary<string, SolidColorBrush> Brushes = [];

    /// <summary>
    /// A brush for a "#RRGGBB" or "#AARRGGBB" colour, for modifiers that take a Brush (Line's Stroke).
    /// Cached so every frame hands WinUI the same brush. Call on the UI thread.
    /// </summary>
    public static SolidColorBrush BrushOf(string hex)
    {
        if (Brushes.TryGetValue(hex, out SolidColorBrush? brush))
            return brush;

        uint v = Convert.ToUInt32(hex[1..], 16);
        byte a = hex.Length == 9 ? (byte)(v >> 24) : (byte)255;
        var color = Microsoft.UI.ColorHelper.FromArgb(a, (byte)(v >> 16), (byte)(v >> 8), (byte)v);
        return Brushes[hex] = new SolidColorBrush(color);
    }
}
