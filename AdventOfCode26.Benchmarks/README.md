# Benchmarks

BenchmarkDotNet benchmarks for comparing alternative solutions.

Run from the repository root:

```sh
dotnet run -c Release --project AdventOfCode26.Benchmarks
```

Results go to `bin/Release/net11.0/BenchmarkDotNet.Artifacts/`. The tables below are copied from those artifacts, because `bin/` is not committed.

## Day 02, part 2

Run on 2026-12-02:

```
BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26200.9974/25H2/2025Update/HudsonValley2)
AMD Ryzen 9 9955HX 2.50GHz, 1 CPU, 32 logical and 16 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  DefaultJob : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
```

| Method         | Mean     | Error    | StdDev   | Gen0   | Allocated |
|--------------- |---------:|---------:|---------:|-------:|----------:|
| Solution1Part2 | 36.07 μs | 0.516 μs | 1.266 μs | 1.4648 |  28.95 KB |
| Solution2Part2 | 31.20 μs | 0.607 μs | 0.831 μs | 1.4038 |  23.03 KB |

Input: `exercise02.txt`, 1029 bytes.

### What the solutions do

Both solutions start the same way. They read the file, count each colour with `GroupBy` + `ToDictionary`, and order the colours present in the input as `r v b g y o`.

- **`Solution01`** builds the sorted route as a string: a `StringBuilder` with each colour repeated by its count, about 1 KB of chars. It then passes that string to `Solve1`, which walks every character and does two dictionary lookups per step.
- **`Solution02`** computes the total from the counts directly. Repeating a colour always costs a full lap (6), so a colour seen `n` times costs `(n - 1) * 6`, plus the step from the previous colour. This loops over at most 6 distinct colours instead of every character.

### Findings

- **Solution02 is about 13.5% faster:** 4.87 μs saved per call. The 99.9% confidence intervals (35.55–36.59 μs and 30.59–31.81 μs) do not overlap, so the gap is real.
- **Solution02 allocates about 20% less:** 5.92 KB saved per call. That memory was the `StringBuilder` buffer growth plus the final route string in Solution01.
- **Solution02 is also more stable.** Its StdDev is 0.83 μs against 1.27 μs. Solution01 also had 22 outliers removed (50–223 μs), compared with 2 for Solution02.
- **The shared setup costs more than either algorithm.** Solution02 replaced an O(n) walk over the input with an O(6) loop, yet it only saved ~5 of ~36 μs. Most of the remaining ~31 μs and ~23 KB comes from work both solutions do:
  - `File.ReadAllText`: file I/O plus a ~2 KB string.
  - `GroupBy`, which stores every input character in its groupings before `ToDictionary` counts them.

  To make either solution meaningfully faster, change that shared part. For example, count into an `int[6]` with a single loop over the input, or read the file once outside the benchmark and pass the string in.
- BenchmarkDotNet warned that the minimum iteration time (70.6 ms) is below the recommended 100 ms. The results are still usable, but this partly explains the outliers.
