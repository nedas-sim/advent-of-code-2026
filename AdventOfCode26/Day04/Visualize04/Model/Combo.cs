namespace AdventOfCode26.Day04.Visualizer;

enum Part { One, Two }

/// <summary>A part/input pair the user can pick on the start screen.</summary>
sealed record Combo(string Title, string Blurb, Part Part, FileNameOr<List<string>> Input)
{
    /// <summary>The six example barcodes from the puzzle: 3 + 2 + 5 + 4 + 1 + 1 instructions.</summary>
    static readonly List<string> Examples = ["rgbrgbrgbr", "?rv", "o??v???y", "??bg?v??", "??b?????", "???"];

    /// <summary>The part 2 example: fourteen lines that are really one 70-colour barcode.</summary>
    static readonly List<string> OneLong =
    [
        "rro??", "?g", "?g???", "??r?????", "??g?", "??", "yy?v?o",
        "???v", "b?g??", "?y??v?or", "????r?o", "??", "?????", "?r??v?r",
    ];

    public static readonly Combo[] All =
    [
        new("Part 1 · Test", "The six example barcodes, one at a time", Part.One, Examples),
        new("Part 1 · Exercise", "Every barcode in the list, one at a time", Part.One, FileName.Exercise(4)),
        new("Part 2 · Test", "The example lines joined into one barcode", Part.Two, OneLong),
        new("Part 2 · Exercise", "The whole list joined into one barcode", Part.Two, FileName.Exercise(4)),
    ];

    public PartOfDay PartOfDay => Part == Part.One ? PartOfDay.One : PartOfDay.Two;
}
