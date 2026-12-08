namespace AdventOfCode26.Tests;

public class Day08
{
    [Theory]
    [InlineData("abcde", 60, 8, "dceacbed")]
    [InlineData("tgvndjps", 1404, 16, "gvdnvpjdntspjdgd")]
    [InlineData("abcde", 100_000_000_000_060, 8, "edebcaac")]
    [InlineData("tgvndjps", 100_000_000_001_404, 16, "pjndgvtsppvntspj")]
    public void SolutionPasses(string seed, long start, int length, string expected)
    {
        string actual = AdventOfCode26.Day08.Solution01.Solve(seed, start, length);
        Assert.Equal(expected, actual);
    }
}
