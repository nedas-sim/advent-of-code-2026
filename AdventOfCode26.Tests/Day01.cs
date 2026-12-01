using AdventOfCode26.Shared;

namespace AdventOfCode26.Tests;

public class Day01
{
    [Theory]
    [MemberData(nameof(TestData))]
    public void Part1TestPasses(PartOfDay partOfDay, DataSet dataSet, uint expected)
    {
        uint actual = AdventOfCode26.Day01.Solution01.Solve(partOfDay, dataSet);
        Assert.Equal(expected, actual);
    }

    public static TheoryData<PartOfDay, DataSet, uint> TestData() => new()
    {
        {
            PartOfDay.One, DataSet.Test, 186276
        },
        {
            PartOfDay.One, DataSet.Exercise, 183804900
        },
        {
            PartOfDay.Two, DataSet.Test, 193050
        },
        {
            PartOfDay.Two, DataSet.Exercise, 205555632
        },
    };
}
