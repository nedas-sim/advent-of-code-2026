using AdventOfCode26.Day02.Models;

namespace AdventOfCode26.Tests;

public class Day02
{
    [Theory]
    [MemberData(nameof(PartOneTestData))]
    public void Part1TestPasses(TextInputOrFileName textInputOrFileName, int expected)
    {
        int actual = AdventOfCode26.Day02.Solution01.Solve1(textInputOrFileName);
        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [MemberData(nameof(PartTwoTestData))]
    public void Part2TestPasses(TextInputOrFileName textInputOrFileName, int expected)
    {
        int actual = AdventOfCode26.Day02.Solution01.Solve2(textInputOrFileName);
        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [MemberData(nameof(PartTwoTestData))]
    public void Solution2Part2TestPasses(TextInputOrFileName textInputOrFileName, int expected)
    {
        int actual = AdventOfCode26.Day02.Solution02.Solve2(textInputOrFileName);
        Assert.Equal(expected, actual);
    }

    public static TheoryData<TextInputOrFileName, int> PartOneTestData() => new()
    {
        {
            "obbvb", 16
        },
        {
            "roygbv", 11
        },
        {
            "vbgyor", 30
        },
        {
            "vvvvvv", 35
        },
        {
            FileName.Exercise, 3773
        },
    };

    public static TheoryData<TextInputOrFileName, int> PartTwoTestData() => new()
    {
        {
            "rybryb", 32
        },
        {
            "vrvbvg", 33
        },
        {
            "groovyyoyo", 55
        },
        {
            "roygbvroygbvroygbv", 103
        },
        {
            FileName.Exercise, 6151
        },
    };
}
