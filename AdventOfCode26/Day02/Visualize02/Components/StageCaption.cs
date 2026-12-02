namespace AdventOfCode26.Day02.Visualizer;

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
        string so = $"distance so far {plan.DistanceAt(frame):N0}";
        return frame.Stage switch
        {
            Stage.Count => $"Counting the program's {plan.Program.Length:N0} letters by colour. Only their order can change.",
            Stage.Choose when plan.ActiveLeg(frame) is { } leg =>
                $"Move {leg + 1}: at {plan.Legs[leg].From}, the colour left that moves furthest is {plan.Legs[leg].To} (+{plan.Legs[leg].Distance})",
            Stage.Walk when frame.Fast => $"Fast-forwarding: {frame.Leg:N0} / {plan.N:N0} moves, {so}",
            Stage.Walk or Stage.Choose when plan.ActiveLeg(frame) is { } leg =>
                $"Move {leg + 1} / {plan.N:N0}: {plan.Legs[leg].From} → {plan.Legs[leg].To} is {plan.Legs[leg].Distance} waypoint(s), {so}",
            Stage.Walk or Stage.Choose => "The robot starts on the red waypoint",
            Stage.Total => $"{plan.N:N0} moves from red: total distance {plan.Total:N0}",
            Stage.Compare => $"Walked as written, the same letters cover {plan.InputOrderTotal:N0}. Rearranged: {plan.Total:N0}.",
            _ => plan.Part2
                ? $"Rearranged program vs {plan.InputOrderTotal:N0} as written · total distance = {plan.Total:N0}"
                : $"{plan.N:N0} moves from red · total distance = {plan.Total:N0}",
        };
    }
}
