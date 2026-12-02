namespace AdventOfCode26.Day02.Visualizer;

static class Palette
{
    public const string Scene = "#141821";
    public const string Track = "#3A4252";
    public const string Robot = "#F4F6FA";
    public const string Picked = "#F2B705";
    public const string Bar = "#4C8BF5";
    public const string Text = "#E6E9EF";
    public const string Dim = "#8A93A6";
    public const string Error = "#FF5C5C";
    public const string Ink = "#10131A";
    public const string PillIdle = "#262C38";
    public const string Clear = "#00000000";

    public const string Red = "#E5484D";
    public const string Orange = "#F76B15";
    public const string Yellow = "#FFC53D";
    public const string Green = "#46A758";
    public const string Blue = "#3E63DD";
    public const string Violet = "#8E4EC6";

    /// <summary>The waypoint colour for a program letter.</summary>
    public static string Of(char colour) => colour switch
    {
        'r' => Red,
        'o' => Orange,
        'y' => Yellow,
        'g' => Green,
        'b' => Blue,
        _ => Violet,
    };
}
