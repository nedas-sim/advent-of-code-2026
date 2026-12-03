using AdventOfCode26.Shared;

namespace AdventOfCode26.Tests;

public class Day03
{
    [Theory]
    [MemberData(nameof(PartOneTestData))]
    public void Part1TestPasses(TextInputOrFileName textInputOrFileName, int expected)
    {
        int actual = AdventOfCode26.Day03.Solution01.Solve(textInputOrFileName, PartOfDay.One);
        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [MemberData(nameof(PartTwoTestData))]
    public void Part2TestPasses(TextInputOrFileName textInputOrFileName, int expected)
    {
        int actual = AdventOfCode26.Day03.Solution01.Solve(textInputOrFileName, PartOfDay.Two);
        Assert.Equal(expected, actual);
    }

    public static TheoryData<TextInputOrFileName, int> PartOneTestData() => new()
    {
        {
            FileName.Exercise(3), 294
        },

        {
            """
            #...#
            .....
            .....
            .....
            #...#
            """,
            1
        },
        {
            """
            .#..#
            .....
            .....
            .#..#
            .....
            """,
            1
        },
        {
            """
            .....
            .....
            .##..
            .##..
            .....
            """,
            1
        },
        {
            """
            #.###
            .##.#
            ##.##
            .#.#.
            .##.#
            """,
            1
        },

        {
            """
            #..#
            .##.
            .##.
            #..#
            """,
            2
        },
        {
            """
            #...#
            .....
            ..#.#
            .....
            #.#.#
            """,
            2
        },
        {
            """
            #...#..
            .......
            ..#...#
            .......
            #...#..
            .......
            ..#...#
            """,
            2
        },
        {
            """
            .##..
            .##.#
            .....
            #.##.
            ..##.
            """,
            2
        },

        {
            """
            #.#.#
            .....
            #.#.#
            .....
            #.#.#
            """,
            5
        },
        {
            """
            #####
            #####
            #####
            #####
            #####
            """,
            30
        },
    };

    public static TheoryData<TextInputOrFileName, int> PartTwoTestData() => new()
    {
        {
            FileName.Exercise(3), 1317
        },
        
        {
            """
            #...#
            .....
            .....
            .....
            #...#
            """,
            1
        },
        {
            """
            .#...
            ....#
            .....
            #....
            ...#.
            """,
            1
        },
        {
            """
            ..#..
            .....
            #...#
            .....
            ..#..
            """,
            1
        },
        {
            """
            ....#..
            .......
            #......
            .......
            ......#
            .......
            ..#....
            """,
            1
        },
        
        {
            """
            #..#..#
            .......
            .......
            #..#..#
            .......
            .......
            #..#..#
            """,
            6
        },
        {
            """
            ..#....
            ....#..
            .#....#
            ...#...
            #....#.
            ..#....
            ....#..
            """,
            6
        },
        
        {
            """
            #.###
            .##.#
            ##.##
            .#.#.
            .##.#
            """,
            5
        },
        
        {
            """
            #######
            #######
            #######
            #######
            #######
            #######
            #######
            """,
            196
        },
    };
}
