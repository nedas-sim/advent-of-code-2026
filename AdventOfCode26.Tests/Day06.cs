using AdventOfCode26.Shared;

namespace AdventOfCode26.Tests;

public class Day06
{
    [Theory]
    [MemberData(nameof(Part1Data))]
    public void Part1TestPasses(DataSet dataSet, string expected)
    {
        string actual = AdventOfCode26.Day06.Solution01.Solve1(dataSet);
        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [MemberData(nameof(Part2Data))]
    public void Part2TestPasses(DataSet dataSet, string expected)
    {
        string actual = AdventOfCode26.Day06.Solution01.Solve2(dataSet);
        Assert.Equal(expected, actual);
    }
    
    public static TheoryData<DataSet, string> Part1Data() => new()
    {
        {
            DataSet.Test, "6"
        },
        {
            DataSet.Exercise, "1538"
        },
    };
    
    public static TheoryData<DataSet, string> Part2Data() => new()
    {
        {
            DataSet.Test, "12,22"
        },
        {
            DataSet.Exercise, "43,38"
        },
    };
}
