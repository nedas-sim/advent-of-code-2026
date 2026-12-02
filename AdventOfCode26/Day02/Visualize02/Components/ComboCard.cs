namespace AdventOfCode26.Day02.Visualizer;

sealed record ComboCardProps(Combo Combo, Action OnClick);

/// <summary>
/// A start-screen button for one part/input combo.
/// tools/Probe-Visualizer.ps1 finds these by their "Play ..." automation name.
/// </summary>
sealed class ComboCard : Component<ComboCardProps>
{
    public override Element Render()
    {
        var (combo, onClick) = Props;
        return Button(
            VStack(6,
                SubHeading(combo.Title),
                Caption(combo.Blurb)
            ).Padding(8),
            onClick
        ).AutomationName($"Play {combo.Title}")
         .Size(260, 110);
    }
}
