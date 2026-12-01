namespace AdventOfCode26.Day01.Visualizer;

/// <summary>A part/input pair the user can pick on the start screen.</summary>
sealed record Combo(string Title, string Blurb, PartOfDay Part, DataSet Data)
{
    public static readonly Combo[] All =
    [
        new("Part 1 · Test", "Most frequent IDs, sample input", PartOfDay.One, DataSet.Test),
        new("Part 1 · Exercise", "Most frequent IDs, full input", PartOfDay.One, DataSet.Exercise),
        new("Part 2 · Test", "Least frequent IDs, sample input", PartOfDay.Two, DataSet.Test),
        new("Part 2 · Exercise", "Least frequent IDs, full input", PartOfDay.Two, DataSet.Exercise),
    ];
}
