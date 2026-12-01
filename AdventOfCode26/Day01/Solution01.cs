using AdventOfCode26.Shared;

namespace AdventOfCode26.Day01;

public static class Solution01
{
    public readonly record struct IdCount(string Id, int Count);

    public static uint Solve(PartOfDay part, DataSet dataSet)
    {
        string[] ids = ReadIds(dataSet);
        IReadOnlyList<IdCount> counts = CountIds(ids);
        IReadOnlyList<IdCount> ordered = OrderByPart(counts, part);
        IReadOnlyList<IdCount> picked = PickTop3(ordered);

        return Multiply(picked);
    }

    public static string[] ReadIds(DataSet dataSet)
    {
        string inputFileName = dataSet switch
        {
            DataSet.TestInput => "test01.txt",
            DataSet.ExerciseInput => "exercise01.txt",
        };

        return File.ReadAllLines(inputFileName);
    }

    /// <summary>Distinct IDs with how often each appears, in order of first appearance.</summary>
    public static IReadOnlyList<IdCount> CountIds(IEnumerable<string> ids) =>
        ids.GroupBy(x => x)
            .Select(g => new IdCount(g.Key, g.Count()))
            .ToList();

    /// <summary>Stable sort: IDs with equal counts keep their first-appearance order.</summary>
    public static IReadOnlyList<IdCount> OrderByPart(IReadOnlyList<IdCount> counts, PartOfDay part) => part switch
    {
        PartOfDay.Part1 => counts.OrderByDescending(c => c.Count).ToList(),
        PartOfDay.Part2 => counts.OrderBy(c => c.Count).ToList(),
    };

    public static IReadOnlyList<IdCount> PickTop3(IReadOnlyList<IdCount> ordered) =>
        ordered.Take(3).ToList();

    public static uint Multiply(IReadOnlyList<IdCount> picked) =>
        picked.Select(c => uint.Parse(c.Id))
            .Product();
}
