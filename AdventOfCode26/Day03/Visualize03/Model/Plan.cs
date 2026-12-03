namespace AdventOfCode26.Day03.Visualizer;

/// <summary>A found square and the index of its anchor in <see cref="Plan.Anchors"/>.</summary>
readonly record struct Hit(Square Square, int Anchor);

/// <summary>Everything the animation needs, computed once per part/input combination.</summary>
sealed class Plan
{
    public const double W = 1040, H = 640;
    /// <summary>The forest panel: a square on the left of the scene.</summary>
    public const double PanelX = 20, PanelY = 20, PanelSize = 600;
    /// <summary>Small maps get big cells, up to this many pixels.</summary>
    const double MaxCell = 96;

    public required Combo Combo { get; init; }
    public required int Rows { get; init; }
    public required int Cols { get; init; }
    public required IReadOnlyList<Coordinates> Trees { get; init; }
    /// <summary>Trees that anchor at least one square, in reading order.</summary>
    public required IReadOnlyList<Coordinates> Anchors { get; init; }
    /// <summary>Every square, in the order the solution finds them.</summary>
    public required IReadOnlyList<Hit> Hits { get; init; }
    public required int SolveResult { get; init; }
    /// <summary>Hits played one by one at full length; the next <see cref="Ramp"/> speed up; the rest fast-forward.</summary>
    public required int Detailed { get; init; }
    public required int Ramp { get; init; }
    public required Stage[] Stages { get; init; }
    /// <summary>The anchor with the most squares (the first one, on a tie), or -1 when there are no squares.</summary>
    public required int Busiest { get; init; }
    /// <summary>The busiest anchor's hits are <see cref="BusiestFirst"/> .. BusiestFirst + <see cref="BusiestCount"/>.</summary>
    public required int BusiestFirst { get; init; }
    public required int BusiestCount { get; init; }

    public int N => Hits.Count;
    public bool Part2 => Combo.Part == Part.Two;
    public bool Small => Combo.Input is string;
    public Frame Start => new(Stage.Anchor);

    public double Cell => Math.Min(MaxCell, PanelSize / Math.Max(Rows, Cols));
    double OriginX => PanelX + (PanelSize - Cols * Cell) / 2;
    double OriginY => PanelY + (PanelSize - Rows * Cell) / 2;

    /// <summary>The centre of a grid position, in scene pixels.</summary>
    public (double X, double Y) Centre(Coordinates c) =>
        (OriginX + (c.Column + 0.5) * Cell, OriginY + (c.Row + 0.5) * Cell);

    public static Plan Build(Combo combo)
    {
        Forest forest = Solution01.ReadForest(combo.Input);
        PartOfDay part = combo.PartOfDay;

        var trees = new List<Coordinates>();
        for (int row = 0; row < forest.RowCount; row++)
            for (int col = 0; col < forest.ColumnCount; col++)
                if (forest[new Coordinates(row, col)] is ForestTile.Tree)
                    trees.Add(new Coordinates(row, col));

        var anchors = new List<Coordinates>();
        var hits = new List<Hit>();
        foreach (Coordinates anchor in Solution01.Anchors(forest))
        {
            IReadOnlyList<Square> squares = Solution01.SquaresAt(forest, anchor, part);
            if (squares.Count == 0)
                continue;
            anchors.Add(anchor);
            hits.AddRange(squares.Select(s => new Hit(s, anchors.Count - 1)));
        }

        bool small = combo.Input is string;
        int detailed = small ? hits.Count : Math.Min(4, hits.Count);
        int ramp = small ? 0 : Math.Min(20, hits.Count - detailed);

        int busiest = hits.Count == 0 ? -1
            : hits.CountBy(h => h.Anchor).MaxBy(g => g.Value).Key;
        int busiestFirst = hits.FindIndex(h => h.Anchor == busiest);

        return new Plan
        {
            Combo = combo,
            Rows = forest.RowCount,
            Cols = forest.ColumnCount,
            Trees = trees,
            Anchors = anchors,
            Hits = hits,
            SolveResult = Solution01.Solve(combo.Input, part),
            Detailed = detailed,
            Ramp = ramp,
            Stages = detailed + ramp < hits.Count
                ? [Stage.Anchor, Stage.Square, Stage.Fast, Stage.Total]
                : [Stage.Anchor, Stage.Square, Stage.Total],
            Busiest = busiest,
            BusiestFirst = Math.Max(0, busiestFirst),
            BusiestCount = hits.Count(h => h.Anchor == busiest),
        };
    }
}
