namespace AdventOfCode26.Day04.Visualizer;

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
        Attempt? a = frame.Attempt >= 0 ? plan.Attempts[frame.Attempt] : null;
        string length = plan.Barcodes[0].Length.ToString("N0");

        return frame.Stage switch
        {
            Stage.Cut when a is null =>
                plan.Part2 ? $"All the lines make one barcode of {length} colours" : $"{plan.N:N0} barcodes to reprint",
            Stage.Cut when frame.Step == -2 && plan.Part2 =>
                $"One barcode of {length} colours; '?' can be any colour. Try loops of 1, 2, 3 … instructions",
            Stage.Cut when frame.Step == -2 =>
                $"Barcode {a!.Barcode + 1:N0}: {plan.Barcodes[a.Barcode]}. Try loops of 1, 2, 3 … instructions",
            Stage.Cut =>
                $"A loop of {a!.K:N0} repeats every {a.K:N0} colours: cut the barcode into rows of {a.K:N0}, and each column must be one colour",
            Stage.And =>
                $"AND the rows: each column keeps only the colours that every row allows ({a!.Steps[frame.Step]:N0} of {a.Rows:N0} rows)",
            Stage.Check when a!.Fits =>
                $"Every column keeps a colour: {(a.K == 1 ? "1 instruction prints" : $"{a.K:N0} instructions print")} the barcode",
            Stage.Check =>
                $"Column {a.DeadCol + 1:N0} has no colour left, so {a.K:N0} instruction{(a.K == 1 ? "" : "s")} can't print it",
            Stage.Fast =>
                $"Fast-forwarding: {frame.Finished:N0} / {plan.N:N0} barcodes, {frame.Counted:N0} instructions",
            Stage.Sweep when plan.Sweep[frame.Sweep] is var p =>
                $"Ruling out {p.K:N0} instructions: column {p.DeadCol + 1:N0} has no colour left after row {p.DeadRow + 1:N0}",
            Stage.Fit =>
                $"Panning along the loop: columns {frame.Offset + 1:N0}–{frame.Offset + Plan.MaxCols:N0} of {plan.Answers[0]:N0} each keep a colour",
            Stage.Total when plan.Part2 =>
                $"The shortest loop that prints all {length} colours has {plan.Answers[0]:N0} instructions",
            Stage.Total => $"Every barcode reprinted: {plan.Total:N0} instructions in all",
            _ when plan.Part2 => $"One barcode of {length} colours · fewest instructions = {plan.Answers[0]:N0}",
            _ => $"{plan.N:N0} barcodes · fewest instructions = {plan.Total:N0}",
        };
    }
}
