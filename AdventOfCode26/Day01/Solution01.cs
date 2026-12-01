using AdventOfCode26.Shared;

namespace AdventOfCode26.Day01;

public static class Solution01
{
    public static uint Solve(PartOfDay part, DataSet dataSet)
    {
        string inputFileName = dataSet switch
        {
            DataSet.TestInput => "test01.txt",
            DataSet.ExerciseInput => "exercise01.txt",
        };
        
        IEnumerable<IGrouping<string, string>> groupsOfIds = File.ReadAllLines(inputFileName)
            .GroupBy(x => x);

        IOrderedEnumerable<IGrouping<string, string>> orderedGroups = part switch
        {
            PartOfDay.Part1 => groupsOfIds.OrderByDescending(g => g.Count()),
            PartOfDay.Part2 => groupsOfIds.OrderBy(g => g.Count()),
        };
        
        uint solution = orderedGroups.Take(3)
            .Select(g => g.Key)
            .Select(uint.Parse)
            .Aggregate((a, b) => a * b);

        return solution;
    }
}
