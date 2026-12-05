using AdventOfCode26.Day05.Models;
using AdventOfCode26.Shared;

namespace AdventOfCode26.Tests;

public class Day05
{
    [Theory]
    [MemberData(nameof(Part1Data))]
    public void Part1TestPasses(FileNameOr<string> fileNameOr, long expected)
    {
        long actual = AdventOfCode26.Day05.Solution01.Solve1(fileNameOr);
        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [MemberData(nameof(Part2Data))]
    public void Part2TestPasses(FileNameOr<string> fileNameOr, long expected)
    {
        long actual = AdventOfCode26.Day05.Solution01.Solve2(fileNameOr);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(2, 2)]
    [InlineData(8, 10)]
    [InlineData(123, 173)]
    public void OctalConvertsCorrectly(long input, long expectedOutput)
    {
        Octal oct = new();
        long output = oct.Transform(input);
        Assert.Equal(expectedOutput, output);
    }

    public static TheoryData<FileNameOr<string>, long> Part1Data() => new()
    {
        {
            "[9] [*9] [/2] [1->9] [oct] [bksp]", 4268
        },
        {
            FileName.Exercise(5), 24342
        },
    };

    public static TheoryData<FileNameOr<string>, long> Part2Data() => new()
    {
        {
            "[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647
        },
        {
            FileName.Exercise(5), 38080805
        },
    };
}
