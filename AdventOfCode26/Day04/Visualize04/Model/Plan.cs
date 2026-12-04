namespace AdventOfCode26.Day04.Visualizer;

/// <summary>
/// One instruction length tried on one barcode, played in detail: the barcode cut into <see cref="Rows"/> rows of
/// <see cref="K"/>, ANDed a few rows at a time. After step s, <see cref="Steps"/>[s] rows are ANDed, leaving
/// <see cref="Masks"/>[s] for the first <see cref="Plan.MaxCols"/> columns. <see cref="Final"/> has every column.
/// <see cref="DeadCol"/> is the first column to run out of colours, at row <see cref="DeadRow"/> (-1: none does).
/// </summary>
sealed record Attempt(
    int Barcode, int K, int Rows, int[] Steps, BarcodeValue[][] Masks, BarcodeValue[] Final,
    bool Fits, int DeadCol, int DeadRow);

/// <summary>A failed length in the part 2 sweep, and the first column that ran out of colours.</summary>
readonly record struct SweepPoint(int K, int Rows, int DeadCol, int DeadRow);

/// <summary>Everything the animation needs, computed once per part/input combination.</summary>
sealed class Plan
{
    public const double W = 1040, H = 640;
    /// <summary>The left area: tape, stack, pips and strips.</summary>
    public const double LeftX = 20, LeftW = 640;
    /// <summary>The stack shows at most this window of rows and columns.</summary>
    public const int MaxCols = 20, MaxRows = 13;
    /// <summary>Part 2 plays these first lengths in detail before sweeping.</summary>
    const int Part2Detailed = 3;
    const int SweepSteps = 60, PanSteps = 8, TapeMax = 64;

    public required Combo Combo { get; init; }
    public required IReadOnlyList<BarcodeButBetter> Models { get; init; }
    public required IReadOnlyList<string> Barcodes { get; init; }
    /// <summary>Fewest instructions per barcode: the first length whose combination is possible.</summary>
    public required int[] Answers { get; init; }
    /// <summary>Prefix[i] is the sum of the first i answers.</summary>
    public required int[] Prefix { get; init; }
    public required int SolveResult { get; init; }
    /// <summary>Part 1: barcodes played in detail before the fast-forward.</summary>
    public required int Detailed { get; init; }
    public required IReadOnlyList<Attempt> Attempts { get; init; }
    public required IReadOnlyList<SweepPoint> Sweep { get; init; }
    /// <summary>Part 2 finale: column offsets the window pans through, starting at 0.</summary>
    public required int[] Offsets { get; init; }
    public required Stage[] Stages { get; init; }
    public required int MaxAnswer { get; init; }
    /// <summary>The tallest histogram bar.</summary>
    public required int MaxCount { get; init; }

    public int N => Barcodes.Count;
    public bool Part2 => Combo.Part == Part.Two;
    public bool Small => Combo.Input is List<string>;
    public int Total => Prefix[^1];
    public int Result => Part2 ? Answers[0] : Total;
    public Frame Start => new(Stage.Cut);
    /// <summary>Part 2's whole loop gets a strip of its own when it is wider than the window.</summary>
    public bool ShowsLoop => Part2 && Answers[0] > MaxCols;
    public int TapeCount(int barcode) => Math.Min(Barcodes[barcode].Length, TapeMax);

    public static Plan Build(Combo combo)
    {
        IReadOnlyList<BarcodeButBetter> models = Solution02.ReadBarcodes(combo.Input, combo.PartOfDay);
        int[] answers = models.Select(Fewest).ToArray();
        int[] prefix = new int[answers.Length + 1];
        for (int i = 0; i < answers.Length; i++)
            prefix[i + 1] = prefix[i] + answers[i];

        var attempts = new List<Attempt>();
        var sweep = new List<SweepPoint>();
        int detailed;
        int[] offsets = [0];
        Stage[] stages;

        if (combo.Part == Part.One)
        {
            // The test plays every barcode; the exercise plays up to the first that needs 4 or more.
            int firstLong = Array.FindIndex(answers, a => a >= 4);
            detailed = combo.Input is List<string> ? models.Count
                : Math.Min(6, firstLong < 0 ? models.Count : firstLong + 1);
            for (int b = 0; b < detailed; b++)
                for (int k = 1; k <= answers[b]; k++)
                    attempts.Add(Try(models[b], b, k));

            stages = detailed < models.Count
                ? [Stage.Cut, Stage.And, Stage.Check, Stage.Fast, Stage.Total]
                : [Stage.Cut, Stage.And, Stage.Check, Stage.Total];
        }
        else
        {
            BarcodeButBetter one = models[0];
            int answer = answers[0];
            detailed = 1;

            int last = Math.Min(Part2Detailed, answer - 1);
            for (int k = 1; k <= last; k++)
                attempts.Add(Try(one, 0, k));

            // Every length between the detailed ones and the answer fails; show the end of each batch.
            int rest = answer - 1 - last;
            int steps = Math.Min(SweepSteps, rest);
            for (int s = 1; s <= steps; s++)
            {
                int k = last + (int)Math.Ceiling(rest * (double)s / steps);
                var (_, deadCol, deadRow) = Trace(one, k, [], 0);
                sweep.Add(new SweepPoint(k, Rows(one, k), deadCol, deadRow));
            }

            attempts.Add(Try(one, 0, answer));

            if (answer > MaxCols)
                offsets = Enumerable.Range(0, PanSteps + 1)
                    .Select(i => (int)Math.Round((answer - MaxCols) * (double)i / PanSteps))
                    .Distinct()
                    .ToArray();

            stages = [Stage.Cut, Stage.And, Stage.Check, .. sweep.Count > 0 ? [Stage.Sweep] : Array.Empty<Stage>(),
                .. offsets.Length > 1 ? [Stage.Fit] : Array.Empty<Stage>(), Stage.Total];
        }

        int maxAnswer = answers.Max();

        return new Plan
        {
            Combo = combo,
            Models = models,
            Barcodes = models.Select(m => m.Value).ToList(),
            Answers = answers,
            Prefix = prefix,
            SolveResult = combo.Part == Part.One ? Solution02.Solve1(combo.Input) : Solution02.Solve2(combo.Input),
            Detailed = detailed,
            Attempts = attempts,
            Sweep = sweep,
            Offsets = offsets,
            Stages = stages,
            MaxAnswer = maxAnswer,
            MaxCount = answers.CountBy(a => a).Max(g => g.Value),
        };
    }

    /// <summary>The first length whose chunks, ANDed together, leave every position a colour.</summary>
    static int Fewest(BarcodeButBetter barcode)
    {
        int k = 1;
        while (k < barcode.Value.Length && !Solution02.TryLength(barcode, k).IsPossible)
            k++;
        return k;
    }

    static int Rows(BarcodeButBetter barcode, int k) => (barcode.Value.Length + k - 1) / k;

    static Attempt Try(BarcodeButBetter barcode, int index, int k)
    {
        int rows = Rows(barcode, k);
        int[] steps = StepsFor(rows);
        var (masks, deadCol, deadRow) = Trace(barcode, k, steps, Math.Min(k, MaxCols));
        BarcodeCombination final = Solution02.TryLength(barcode, k);
        return new Attempt(index, k, rows, steps, masks, final.PossibleValues.ToArray(), final.IsPossible,
            deadCol, deadRow);
    }

    /// <summary>Every row when they fit in the window; otherwise 1, 2, 3, 4, then four times as many each step.</summary>
    static int[] StepsFor(int rows)
    {
        if (rows <= MaxRows)
            return Enumerable.Range(1, rows).ToArray();

        var steps = new List<int> { 1, 2, 3, 4 };
        while (steps[^1] < rows)
            steps.Add(Math.Min(rows, steps[^1] * 4));
        return steps.ToArray();
    }

    /// <summary>
    /// Applies the chunks one by one, as <see cref="BarcodeButBetter.Combine"/> does, snapshotting the first
    /// <paramref name="cols"/> columns after each step and noting the first column to run out of colours.
    /// </summary>
    static (BarcodeValue[][] Masks, int DeadCol, int DeadRow) Trace(
        BarcodeButBetter barcode, int k, int[] steps, int cols)
    {
        var combination = new BarcodeCombination(k);
        var masks = new BarcodeValue[steps.Length][];
        int deadCol = -1, deadRow = -1, step = 0, row = 0;

        foreach (char[] chunk in barcode.Chunks(k))
        {
            combination.ApplyChunk(chunk);
            row++;

            if (deadCol < 0)
            {
                IReadOnlyList<BarcodeValue> values = combination.PossibleValues;
                for (int c = 0; c < k; c++)
                {
                    if (values[c] == 0)
                    {
                        deadCol = c;
                        deadRow = row - 1;
                        break;
                    }
                }
            }

            if (step < steps.Length && row == steps[step])
                masks[step++] = combination.PossibleValues.Take(cols).ToArray();
        }

        return (masks, deadCol, deadRow);
    }
}
