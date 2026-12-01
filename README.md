# Advent of Code 2026

Solutions in C# on .NET 11.

```
dotnet test advent-of-code-2026.slnx
```

## Branches

- **`main`**: the solutions, one `DayNN/SolutionNN.cs` per puzzle, with tests in `AdventOfCode26.Tests`.
- **`visualization`**: animated visualizers on top of `main`. Each `DayNN/VisualizeNN.cs` is a file-based
  [Reactor](https://github.com/microsoft/microsoft-ui-reactor) (WinUI 3) app that shows how that day's answer comes
  together; it `#:include`s its model, engine, scene and components from `DayNN/VisualizeNN/`.
  Run one with `AdventOfCode26/DayNN/VisualizeNN.cmd` (Windows only).

`visualization` is rebased onto `main` after every solved puzzle, so its history is rewritten and force-pushed.
Reset rather than pull to update a local copy: `git fetch && git reset --hard origin/visualization`.
