namespace AdventOfCode26.Day03.Visualizer;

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
        string kind = plan.Part2 ? "squares at any rotation" : "grid-aligned squares";
        return frame.Stage switch
        {
            Stage.Anchor when frame.Anchor < 0 =>
                $"{plan.Trees.Count:N0} trees. Each square is counted once, from its top-left tree.",
            Stage.Anchor when plan.Anchors[frame.Anchor] is var a =>
                $"The tree at row {a.Row}, column {a.Column} is the top-left corner of the next square",
            Stage.Square =>
                $"All four corners are trees: square {frame.Counted:N0} / {plan.N:N0}",
            Stage.Fast => $"Fast-forwarding: {frame.Counted:N0} / {plan.N:N0} squares",
            Stage.Total => $"Every tree checked: {plan.N:N0} {kind}",
            _ => $"{plan.Trees.Count:N0} trees · {kind} = {plan.N:N0}",
        };
    }
}
