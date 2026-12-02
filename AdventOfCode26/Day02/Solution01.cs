using AdventOfCode26.Shared;

namespace AdventOfCode26.Day02;

public class Solution01
{
    private const string Waypoints = "roygbv";

    private static readonly Dictionary<char, int> WaypointPositions =
        Waypoints.Index().ToDictionary(x => x.Item, x => x.Index);

    /// <summary>One move of the robot: from the waypoint it stands on to the next waypoint of colour <see cref="To"/>.</summary>
    public readonly record struct Leg(char From, char To, int Distance);

    public readonly record struct ColourCount(char Colour, int Count);

    public static int Solve1(TextInputOrFileName solutionInput)
    {
        string program = ReadProgram(solutionInput);
        IReadOnlyList<Leg> legs = Walk(program);

        return Total(legs);
    }

    public static int Solve2(TextInputOrFileName solutionInput)
    {
        string program = ReadProgram(solutionInput);
        IReadOnlyList<ColourCount> counts = CountColours(program);
        IReadOnlyList<ColourCount> prioritized = Prioritize(counts);
        string route = BuildRoute(prioritized);
        IReadOnlyList<Leg> legs = Walk(route);

        return Total(legs);
    }

    public static string ReadProgram(TextInputOrFileName solutionInput) => solutionInput switch
    {
        string rawInput => rawInput,
        FileName fileName => File.ReadAllText(fileName.Value),
    };

    /// <summary>The robot starts on red and walks to the next waypoint of each colour in <paramref name="program"/>.</summary>
    public static IReadOnlyList<Leg> Walk(string program)
    {
        List<Leg> legs = new(program.Length);
        char current = Waypoints[0];

        foreach (char next in program)
        {
            legs.Add(new Leg(current, next, GetDiff(current, next)));
            current = next;
        }

        return legs;
    }

    public static int Total(IReadOnlyList<Leg> legs) => legs.Sum(l => l.Distance);

    /// <summary>Colours present in <paramref name="program"/> with how often each appears, in order of first appearance.</summary>
    public static IReadOnlyList<ColourCount> CountColours(string program) =>
        program.GroupBy(x => x)
            .Select(g => new ColourCount(g.Key, g.Count()))
            .ToList();

    /// <summary>Orders the colours red first, then the rest of the pattern reversed: r v b g y o.</summary>
    public static IReadOnlyList<ColourCount> Prioritize(IReadOnlyList<ColourCount> counts)
    {
        Dictionary<char, ColourCount> byColour = counts.ToDictionary(c => c.Colour);

        return GetPrioritizedWaypoints()
            .Where(byColour.ContainsKey)
            .Select(c => byColour[c])
            .ToList();
    }

    public static string BuildRoute(IReadOnlyList<ColourCount> prioritized) =>
        string.Concat(prioritized.Select(c => new string(c.Colour, c.Count)));

    public static int GetDiff(char current, char next)
    {
        int diff = WaypointPositions[next] - WaypointPositions[current];
        return diff <= 0 ? diff + Waypoints.Length : diff;
    }

    private static IEnumerable<char> GetPrioritizedWaypoints()
    {
        // roygbv -> rvbgyo
        // Keep `r` at first spot, then reverse the rest

        return
        [
            Waypoints[0],
            .. Waypoints[1..].Reverse(),
        ];
    }
}
