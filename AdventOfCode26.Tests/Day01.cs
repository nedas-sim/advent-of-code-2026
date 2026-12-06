using AdventOfCode26.Shared;

namespace AdventOfCode26.Tests;

public class Day01
{
    [Theory]
    [MemberData(nameof(TestData))]
    public void Part1TestPasses(PartOfDay partOfDay, FileName fileName, uint expected)
    {
        uint actual = AdventOfCode26.Day01.Solution01.Solve(partOfDay, fileName);
        Assert.Equal(expected, actual);
    }

    public static TheoryData<PartOfDay, FileName, uint> TestData() => new()
    {
        {
            PartOfDay.One, FileName.Test(1), 186276
        },
        {
            PartOfDay.One, FileName.Exercise(1), 183804900
        },
        {
            PartOfDay.Two, FileName.Test(1), 193050
        },
        {
            PartOfDay.Two, FileName.Exercise(1), 205555632
        },
    };
}
