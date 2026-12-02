using AdventOfCode26.Day02.Models;

namespace AdventOfCode26.Day02;

public class Solution02
{
    private const string Waypoints = "roygbv";
    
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

        List<char> waypointsInInput = GetPrioritizedWaypoints()
            .Where(inputFrequencies.ContainsKey)
            .ToList();

        int total = waypointsInInput[0] == Waypoints[0]
            ? inputFrequencies[waypointsInInput[0]] * Waypoints.Length
            : Solution01.GetDiff(waypointsInInput[0], Waypoints[0]);

        foreach ((int index, char inputEntry) in waypointsInInput.Index().Skip(1))
        {
            total += (inputFrequencies[inputEntry] - 1) * Waypoints.Length;
            total += Solution01.GetDiff(waypointsInInput[index - 1], waypointsInInput[index]);
        }
        
        return total;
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
