using System.Text;
using AdventOfCode26.Day02.Models;

namespace AdventOfCode26.Day02;

public class Solution01
{
    private const string Waypoints = "roygbv";
    
    private static readonly Dictionary<char, int> WaypointPositions = 
        Waypoints.Index().ToDictionary(x => x.Item, x => x.Index);
    
    public static int Solve1(TextInputOrFileName solutionInput)
    {
        string input = solutionInput switch
        {
            string rawInput => rawInput,
            FileName fileName => File.ReadAllText(fileName.Value),
        };
        
        char current = Waypoints[0];
        int total = 0;

        foreach (char c in input)
        {
            total += GetDiff(current, c);
            current = c;
        }

        return total;
    }

    public static int Solve2(TextInputOrFileName solutionInput)
    {
        string input = solutionInput switch
        {
            string rawInput => rawInput,
            FileName fileName => File.ReadAllText(fileName.Value),
        };
        
        Dictionary<char, int> inputFrequencies = input
            .GroupBy(x => x)
            .ToDictionary(x => x.Key, x => x.Count());

        IEnumerable<char> waypointsInInput = GetPrioritizedWaypoints()
            .Where(inputFrequencies.ContainsKey);
        
        StringBuilder sb = new();

        foreach (char inputEntry in waypointsInInput)
        {
            sb.Append(inputEntry, inputFrequencies[inputEntry]);
        }
        
        return Solve1(sb.ToString());
    }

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
