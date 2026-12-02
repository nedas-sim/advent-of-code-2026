namespace AdventOfCode26.Day02.Visualizer;

/// <summary>Everything the animation needs, computed once per part/input combination.</summary>
sealed class Plan
{
    public const double W = 1040, H = 640;
    /// <summary>The waypoint ring: centre, radius, station diameter.</summary>
    public const double Cx = 290, Cy = 330, R = 220, StationD = 64;
    /// <summary>The waypoint pattern, clockwise from the top of the ring.</summary>
    public const string Ring = "roygbv";

    /// <summary>Test inputs animate every move; big inputs animate this many, then fast-forward.</summary>
    const int DetailedMoves = 10;

    public required Combo Combo { get; init; }
    /// <summary>The program as given.</summary>
    public required string Program { get; init; }
    /// <summary>The program the robot walks: as given for part 1, rearranged for part 2.</summary>
    public required string Route { get; init; }
    public required IReadOnlyList<Leg> Legs { get; init; }
    /// <summary>Distance travelled after the first i legs; length N + 1.</summary>
    public required int[] Cumulative { get; init; }
    /// <summary>How many of each ring colour the first i legs used; length N + 1, each of length 6.</summary>
    public required int[][] Used { get; init; }
    /// <summary>How often each ring colour appears in the program.</summary>
    public required int[] Counts { get; init; }
    public required int Total { get; init; }
    public required int SolveResult { get; init; }
    /// <summary>Part 2 only: the distance of the program walked as written (the part 1 answer).</summary>
    public required int InputOrderTotal { get; init; }
    public required int Detailed { get; init; }
    public required Stage[] Stages { get; init; }
    public required Frame Start { get; init; }

    public int N => Legs.Count;
    public bool Part2 => Combo.Part == Part.Two;

    public static int Pos(char colour) => Ring.IndexOf(colour);

    /// <summary>A point on the ring; <paramref name="station"/> may be fractional (between waypoints).</summary>
    public static (double X, double Y) OnRing(double station)
    {
        double angle = -Math.PI / 2 + station * Math.PI / 3;
        return (Cx + R * Math.Cos(angle), Cy + R * Math.Sin(angle));
    }

    /// <summary>The station the robot stands on in <paramref name="frame"/>.</summary>
    public int RobotAt(Frame frame) =>
        frame.Hop > 0 ? (Pos(Legs[frame.Leg].From) + frame.Hop) % Ring.Length
        : frame.Leg == 0 ? 0
        : Pos(Legs[frame.Leg - 1].To);

    public int DistanceAt(Frame frame) => Cumulative[frame.Leg] + frame.Hop;

    /// <summary>The leg being walked, or the one just finished; null before the first move.</summary>
    public int? ActiveLeg(Frame frame) =>
        frame.Hop > 0 || frame.Sub == 1 ? frame.Leg
        : frame.Leg > 0 ? frame.Leg - 1
        : null;

    /// <summary>Colours still left to choose from, per ring colour. A leg counts as used once it starts.</summary>
    public int[] Remaining(Frame frame)
    {
        int[] used = Used[Math.Min(frame.Leg + (frame.Hop > 0 ? 1 : 0), N)];
        return Counts.Select((c, i) => c - used[i]).ToArray();
    }

    public static Plan Build(Combo combo)
    {
        string program = Solution01.ReadProgram(combo.Input);
        bool part2 = combo.Part == Part.Two;

        string route = part2
            ? Solution01.BuildRoute(Solution01.Prioritize(Solution01.CountColours(program)))
            : program;
        IReadOnlyList<Leg> legs = Solution01.Walk(route);

        var cumulative = new int[legs.Count + 1];
        var used = new int[legs.Count + 1][];
        used[0] = new int[Ring.Length];
        for (int i = 0; i < legs.Count; i++)
        {
            cumulative[i + 1] = cumulative[i] + legs[i].Distance;
            used[i + 1] = (int[])used[i].Clone();
            used[i + 1][Pos(legs[i].To)]++;
        }

        int[] counts = Ring.Select(c => program.Count(p => p == c)).ToArray();
        bool test = combo.Input is string;

        return new Plan
        {
            Combo = combo,
            Program = program,
            Route = route,
            Legs = legs,
            Cumulative = cumulative,
            Used = used,
            Counts = counts,
            Total = Solution01.Total(legs),
            SolveResult = part2 ? Solution01.Solve2(combo.Input) : Solution01.Solve1(combo.Input),
            InputOrderTotal = part2 ? Solution01.Total(Solution01.Walk(program)) : 0,
            Detailed = test ? legs.Count : Math.Min(DetailedMoves, legs.Count),
            Stages = part2
                ? [Stage.Count, Stage.Choose, Stage.Walk, Stage.Total, Stage.Compare]
                : [Stage.Walk, Stage.Total],
            Start = part2 ? new Frame(Stage.Count) : new Frame(Stage.Walk),
        };
    }
}
