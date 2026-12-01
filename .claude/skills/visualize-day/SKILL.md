---
name: visualize-day
description: Build or repair an Advent of Code day's animated visualizer (DayNN/VisualizeNN.cs plus DayNN/VisualizeNN/, a file-based Reactor/WinUI app). Use when the user asks to visualize a day, or when a visualizer breaks after rebasing onto main.
---

Visualizers live only on the `visualization` branch, rebased onto `main` after every solved puzzle. `main` is the user's: solve code there stays exactly as they wrote it.

## Steps

1. **Rebase.** With a clean tree: `git switch visualization`, then `git rebase main`. Done when the branch contains the new day's commit from `main`.

2. **Split the solution.** On `visualization`, turn `SolutionNN.Solve` into public steps that return the data the scene draws (Day 1: `ReadIds` → `CountIds` → `OrderByPart` → `PickTop3` → `Multiply`). `Solve` keeps its signature and chains the steps. Done when `dotnet test advent-of-code-2026.slnx` is green.

3. **Agree the stages.** Grill the user on what each stage shows and which controls the day needs before writing scene code; each day picks its own.

4. **Write the visualizer** by copying `Day01/Visualize01.cs` (the entry point: directives, `#:include VisualizeNN/**/*.cs`, `ReactorApp.Run<App>`) and the `Day01/Visualize01/` folder, then renaming `01` to `NN` in file names, the namespace and titles. The folder is laid out like a React app:
   - `Engine/` (`Item` and `Item.Tween`, `Camera`, `Director`) and `Components/` (`App` owns all state; `StartScreen`, `ComboCard`, `Header`, `StagePills`, `StageCaption`, `SceneCanvas` are `Component<TProps>` classes with record props; `SceneItem.Render` draws one item): keep.
   - `Model/` (`Combo.All`, `Plan.Build`, `Stage` and `Timeline.Build`) and `Scene/` (`Scene.Compose` plus one `partial` file per layer): replace. Adjust `StagePills.Names` and `StageCaption.Describe` to the new stages.

   Every new `.cs` file under `VisualizeNN/` is picked up by the `#:include` glob; the library csproj already excludes them. Name component classes so they don't clash with Reactor factories (`Caption`, `Card`, `Title` ...). Keep the conventions `tools/Probe-Visualizer.ps1` relies on:
   - start cards are buttons with `.AutomationName("Play <part> · <input>")`;
   - the Pause button turns disabled when the run finishes;
   - the finished view shows a text ending in `= <answer>`;
   - `Plan` also computes `SolutionNN.Solve(...)` and shows a `Mismatch: ...` text when it differs.

   Before using any Reactor API that Day 1's visualizer does not already use, read [reactor-preview18.md](reactor-preview18.md).

5. **Add `DayNN/VisualizeNN.cmd`**: a copy of `Day01/Visualize01.cmd` with the day number changed.

6. **Probe.** Run `powershell -NoProfile -ExecutionPolicy Bypass -File tools/Probe-Visualizer.ps1 -Day N -Controls`. Done when it prints `PASS`: every card `ok` with the right answer and every control `ok`. A clean build is not done: Day 1 built clean and crashed on the first click.

7. **Commit** on `visualization`: the solution split and the visualizer as separate commits. Push only when asked; after a rebase that needs `git push --force-with-lease`.
