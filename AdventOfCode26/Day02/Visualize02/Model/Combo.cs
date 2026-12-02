namespace AdventOfCode26.Day02.Visualizer;

enum Part { One, Two }

/// <summary>A part/input pair the user can pick on the start screen.</summary>
sealed record Combo(string Title, string Blurb, Part Part, TextInputOrFileName Input)
{
    public static readonly Combo[] All =
    [
        new("Part 1 · Test", "Walk obbvb as written", Part.One, "obbvb"),
        new("Part 1 · Exercise", "Walk the full program as written", Part.One, FileName.Exercise(2)),
        new("Part 2 · Test", "Rearrange rybryb to move furthest", Part.Two, "rybryb"),
        new("Part 2 · Exercise", "Rearrange the full program to move furthest", Part.Two, FileName.Exercise(2)),
    ];
}
