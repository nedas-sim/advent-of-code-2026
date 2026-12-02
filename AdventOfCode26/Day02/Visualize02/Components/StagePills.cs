namespace AdventOfCode26.Day02.Visualizer;

sealed record StagePillsProps(Stage[] Stages, Stage Current);

/// <summary>One pill per stage of this part: done ones dimmed, the current one highlighted.</summary>
sealed class StagePills : Component<StagePillsProps>
{
    public override Element Render()
    {
        var (stages, stage) = Props;
        int current = stage == Stage.Done ? stages.Length : Array.IndexOf(stages, stage);

        Element[] pills = stages
            .Select((s, i) =>
                (Element)Border(
                    TextBlock(s.ToString()).FontSize(13).Foreground(i <= current ? Palette.Ink : Palette.Dim)
                ).Padding(10, 4)
                 .CornerRadius(12)
                 .Background(i < current ? Palette.Dim : i == current ? Palette.Picked : Palette.PillIdle)
                 .WithKey($"pill-{s}"))
            .ToArray();

        return HStack(6, pills);
    }
}
