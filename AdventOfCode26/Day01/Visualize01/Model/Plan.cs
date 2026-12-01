namespace AdventOfCode26.Day01.Visualizer;

/// <summary>Everything the animation needs, computed once per part/input combination.</summary>
sealed class Plan
{
    public const double W = 1040, H = 640, Pad = 20;
    public const double Baseline = 500, ChartH = 400;
    public const double ReadX = W / 2, ReadY = 24;

    public required Combo Combo { get; init; }
    public required string[] Ids { get; init; }
    /// <summary>Distinct IDs in order of first appearance (the order the piles form in).</summary>
    public required IReadOnlyList<IdCount> Piles { get; init; }
    public required int[] PileOf { get; init; }
    public required int[] Occurrence { get; init; }
    public required IReadOnlyList<IdCount> Ordered { get; init; }
    public required int[] RankOf { get; init; }
    public required IReadOnlyList<IdCount> Picked { get; init; }
    public required uint Result { get; init; }
    public required uint SolveResult { get; init; }
    public required int TiedOutside { get; init; }
    public required int MaxCount { get; init; }
    public required int BatchSize { get; init; }
    public required int GroupSteps { get; init; }
    public required Camera Zoom { get; init; }

    public int N => Ids.Length;
    public int K => Piles.Count;
    /// <summary>Small inputs drop one labelled token at a time; big ones drop batches of dots.</summary>
    public bool Detailed => BatchSize == 1;
    public double SlotW => (W - 2 * Pad) / K;
    public double BarW => Detailed ? SlotW * 0.6 : Math.Max(SlotW * 0.8, 1);
    public double Unit => ChartH / MaxCount;
    public double SlotX(int slot) => Pad + slot * SlotW;
    public double BarLeft(int slot) => SlotX(slot) + (SlotW - BarW) / 2;
    public double SlotCenter(int slot) => SlotX(slot) + SlotW / 2;
    public int CutoffCount => Picked[^1].Count;
    public bool IsTie(int rank) => rank >= Picked.Count && Ordered[rank].Count == CutoffCount;

    public static Plan Build(Combo combo)
    {
        string[] ids = Solution01.ReadIds(combo.Data);
        IReadOnlyList<IdCount> piles = Solution01.CountIds(ids);
        IReadOnlyList<IdCount> ordered = Solution01.OrderByPart(piles, combo.Part);
        IReadOnlyList<IdCount> picked = Solution01.PickTop3(ordered);

        Dictionary<string, int> pileIndex = piles.Select((p, i) => (p.Id, i)).ToDictionary(x => x.Id, x => x.i);
        Dictionary<string, int> rankIndex = ordered.Select((p, i) => (p.Id, i)).ToDictionary(x => x.Id, x => x.i);

        var seen = new int[piles.Count];
        var pileOf = new int[ids.Length];
        var occurrence = new int[ids.Length];
        for (int i = 0; i < ids.Length; i++)
        {
            pileOf[i] = pileIndex[ids[i]];
            occurrence[i] = seen[pileOf[i]]++;
        }

        int batch = ids.Length <= 60 ? 1 : (int)Math.Ceiling(ids.Length / 40.0);
        int cutoff = picked[^1].Count;
        int tiedOutside = ordered.Skip(picked.Count).Count(p => p.Count == cutoff);
        int maxCount = piles.Max(p => p.Count);

        // Zoom onto the picked bars plus a few of the ones they beat on a tie.
        int k = piles.Count;
        int zoomEnd = Math.Clamp(picked.Count + Math.Min(tiedOutside, 3) + 1, Math.Min(4, k), Math.Min(k, 12));
        double slotW = (W - 2 * Pad) / k;
        double x0 = Pad - slotW * 0.2, x1 = Pad + zoomEnd * slotW + slotW * 0.2;
        double sx = W * 0.9 / (x1 - x0);
        double sy = Math.Max(1, 0.85 * maxCount / ordered.Take(zoomEnd).Max(p => p.Count));
        var zoom = new Camera(sx, sy, W * 0.05 - x0 * sx, Baseline * (1 - sy));

        return new Plan
        {
            Combo = combo,
            Ids = ids,
            Piles = piles,
            PileOf = pileOf,
            Occurrence = occurrence,
            Ordered = ordered,
            RankOf = piles.Select(p => rankIndex[p.Id]).ToArray(),
            Picked = picked,
            Result = Solution01.Multiply(picked),
            SolveResult = Solution01.Solve(combo.Part, combo.Data),
            TiedOutside = tiedOutside,
            MaxCount = maxCount,
            BatchSize = batch,
            GroupSteps = (ids.Length + batch - 1) / batch,
            Zoom = zoom,
        };
    }
}
