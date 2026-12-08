using AdventOfCode26.Day07;
using AdventOfCode26.Shared;

namespace AdventOfCode26.Tests;

public class Day07
{
    [Theory]
    [MemberData(nameof(Part1Data))]
    //[MemberData(nameof(Part2Data))]
    public void TestPasses(FileName fileName, string toFind, string expected)
    {
        string actual = Solution01.Solve(fileName, toFind);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("+17,-161", 17, -161)]
    [InlineData("-91,+60",  -91, 60)]
    [InlineData("+0,-0", 0, 0)]
    public void OffsetParsesCorrectly(string offsetRepresentation, int expectedRow, int expectedColumn)
    {
        Offset offset = Offset.Create("", "", offsetRepresentation);
        
        Assert.Equal(expectedRow, offset.Diff.Row);
        Assert.Equal(expectedColumn, offset.Diff.Column);
    }
    
    public static TheoryData<FileName, string, string> Part1Data() => new()
    {
        {
            FileName.Test(7), "SHOVEL", "10185,13797"
        },
        {
            FileName.Exercise(7), "SHOVEL", "13594,15978"
        },
    };
    
    public static TheoryData<FileName, string, string> Part2Data() => new()
    {
        {
            FileName.Exercise(7), "X", "13594,15978"
        },
        
        // not: 9285,11421
    };
}
