namespace AdventOfCode26.Day03.Visualizer;

static class Palette
{
    public const string Scene = "#141821";
    public const string Panel = "#1B2A22";
    public const string Ground = "#2C3B32";
    public const string Tree = "#3FA55B";
    public const string Picked = "#F2B705";
    public const string Edge = "#FFD95A";
    public const string Text = "#E6E9EF";
    public const string Dim = "#8A93A6";
    public const string Error = "#FF5C5C";
    public const string Ink = "#10131A";
    public const string PillIdle = "#262C38";
    public const string Clear = "#00000000";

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
