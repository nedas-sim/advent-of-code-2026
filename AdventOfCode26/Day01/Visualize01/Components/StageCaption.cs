namespace AdventOfCode26.Day01.Visualizer;

sealed record StageCaptionProps(Plan Plan, Frame Frame);

/// <summary>
/// One line explaining the current stage.
/// tools/Probe-Visualizer.ps1 reads the finished run's "... = answer" from here.
/// </summary>
sealed class StageCaption : Component<StageCaptionProps>
{
    public override Element Render()
    {
        var (plan, frame) = Props;
        return TextBlock(Describe(plan, frame)).FontSize(15).Foreground(Palette.Dim);
    }

    static string Describe(Plan plan, Frame frame)
    {
        bool part1 = plan.Combo.Part is PartOfDay.Part1;
        return frame.Stage switch
        {
            Stage.Group => $"Reading the input: {Math.Min(frame.Step * plan.BatchSize, plan.N)} / {plan.N} values, piling up equal IDs",
            Stage.Chart => $"{plan.N} values → {plan.K} distinct IDs. Bar height is how often an ID appears.",
            Stage.Sort => part1 ? "Sorting by count, most frequent first" : "Sorting by count, least frequent first",
            Stage.Pick => "Taking the first 3",
            _ => $"{string.Join(" × ", plan.Picked.Select(p => p.Id))} = {plan.Result:N0}",
        };
    }
}
