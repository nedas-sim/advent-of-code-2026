using AdventOfCode26.Shared;
using BenchmarkDotNet.Attributes;

namespace AdventOfCode26.Benchmarks;

[MemoryDiagnoser]
public class Day02
{
    [Benchmark]
    public void Solution1Part2()
    {
        AdventOfCode26.Day02.Solution01.Solve2(FileName.Exercise(2));
    }

    [Benchmark]
    public void Solution2Part2()
    {
        AdventOfCode26.Day02.Solution02.Solve2(FileName.Exercise(2));
    }
}
