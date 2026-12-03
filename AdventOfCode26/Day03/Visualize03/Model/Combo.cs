namespace AdventOfCode26.Day03.Visualizer;

enum Part { One, Two }

/// <summary>A part/input pair the user can pick on the start screen.</summary>
sealed record Combo(string Title, string Blurb, Part Part, TextInputOrFileName Input)
{
    /// <summary>Five trees a row on every other row: four small squares and one big one.</summary>
    static readonly string Lattice = Map("#.#.#", ".....", "#.#.#", ".....", "#.#.#");

    /// <summary>One grid-aligned square, and four more once rotation is allowed.</summary>
    static readonly string Scatter = Map("#.###", ".##.#", "##.##", ".#.#.", ".##.#");

    public static readonly Combo[] All =
    [
        new("Part 1 · Test", "Grid-aligned squares in a 5×5 lattice", Part.One, Lattice),
        new("Part 1 · Exercise", "Grid-aligned squares in the whole forest", Part.One, FileName.Exercise(3)),
        new("Part 2 · Test", "Squares at any rotation in a 5×5 map", Part.Two, Scatter),
        new("Part 2 · Exercise", "Squares at any rotation in the whole forest", Part.Two, FileName.Exercise(3)),
    ];

    public PartOfDay PartOfDay => Part == Part.One ? PartOfDay.One : PartOfDay.Two;

    /// <summary>Grid.Create splits text input on Environment.NewLine.</summary>
    static string Map(params string[] rows) => string.Join(Environment.NewLine, rows);
}
