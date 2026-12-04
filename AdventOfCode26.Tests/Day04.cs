using AdventOfCode26.Shared;

namespace AdventOfCode26.Tests;

public class Day04
{
    [Theory]
    [MemberData(nameof(PartOneTestData))]
    [MemberData(nameof(PartOneExerciseData))]
    public void Part1TestPasses(FileNameOr<List<string>> fileNameOrInputStrings, int expected)
    {
        int actual = AdventOfCode26.Day04.Solution01.Solve1(fileNameOrInputStrings);
        
        Assert.Equal(expected, actual);
    }
    
    // Commenting it because it runs for a long time
    /*[Theory]
    [MemberData(nameof(PartTwoTestData))]
    [MemberData(nameof(PartTwoExerciseData))]
    public void Part2TestPasses(FileNameOr<List<string>> fileNameOrInputStrings, int expected)
    {
        int actual = AdventOfCode26.Day04.Solution01.Solve2(fileNameOrInputStrings);
        
        Assert.Equal(expected, actual);
    }*/
    
    [Theory]
    [MemberData(nameof(PartOneTestData))]
    [MemberData(nameof(PartOneExerciseData))]
    public void Solution2Part1TestPasses(FileNameOr<List<string>> fileNameOrInputStrings, int expected)
    {
        int actual = AdventOfCode26.Day04.Solution02.Solve1(fileNameOrInputStrings);
        
        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [MemberData(nameof(PartTwoTestData))]
    [MemberData(nameof(PartTwoExerciseData))]
    public void Solution2Part2TestPasses(FileNameOr<List<string>> fileNameOrInputStrings, int expected)
    {
        int actual = AdventOfCode26.Day04.Solution02.Solve2(fileNameOrInputStrings);
        
        Assert.Equal(expected, actual);
    }

    public static TheoryData<FileNameOr<List<string>>, int> PartOneExerciseData() => new()
    {
        {
            FileName.Exercise(4), 8001
        },
    };

    public static TheoryData<FileNameOr<List<string>>, int> PartOneTestData()
        => FromDictionary(new Dictionary<List<string>, int>
        {
            {
                ["rgbrgbrgbr"], 3
            },
            {
                ["?rv"], 2
            },
            {
                ["o??v???y"], 5
            },
            {
                ["??bg?v??"], 4
            },
            {
                ["??b?????"], 1
            },
            {
                ["???"], 1
            },
            {
                [
                    "rgbrgbrgbr",
                    "?rv",
                    "o??v???y",
                    "??bg?v??",
                    "??b?????",
                    "???",
                ], 16
            },
        });
    
    public static TheoryData<FileNameOr<List<string>>, int> PartTwoExerciseData() => new()
    {
        {
            FileName.Exercise(4), 1597
        },
    };
    
    public static TheoryData<FileNameOr<List<string>>, int> PartTwoTestData()
        => FromDictionary(new Dictionary<List<string>, int>
        {
            {
                [
                    "rro??",
                    "?g",
                    "?g???",
                    "??r?????",
                    "??g?",
                    "??",
                    "yy?v?o",
                    "???v",
                    "b?g??",
                    "?y??v?or",
                    "????r?o",
                    "??",
                    "?????",
                    "?r??v?r",
                ], 16
            },
        });

    private static TheoryData<FileNameOr<List<string>>, int> FromDictionary(Dictionary<List<string>, int> pairs)
    {
        TheoryData<FileNameOr<List<string>>, int> data = new();

        foreach (KeyValuePair<List<string>, int> keyValuePair in pairs)
        {
            data.Add(keyValuePair.Key, keyValuePair.Value);
        }
        
        return data;
    }
}
