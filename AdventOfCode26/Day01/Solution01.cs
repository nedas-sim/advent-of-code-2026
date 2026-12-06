using AdventOfCode26.Shared;

namespace AdventOfCode26.Day01;

public static class Solution01
{
    public static uint Solve(PartOfDay part, FileName inputFileName)
    {
        IEnumerable<IGrouping<string, string>> groupsOfIds = File.ReadAllLines(inputFileName.Value)
            .GroupBy(x => x);

        IOrderedEnumerable<IGrouping<string, string>> orderedGroups = part switch
        {
            PartOfDay.Part1 => groupsOfIds.OrderByDescending(g => g.Count()),
            PartOfDay.Part2 => groupsOfIds.OrderBy(g => g.Count()),
        };
        
        uint solution = orderedGroups.Take(3)
            .Select(g => g.Key)
            .Select(uint.Parse)
            .Product();

        return solution;
    }
}
