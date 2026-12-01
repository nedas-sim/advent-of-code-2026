namespace AdventOfCode26.Day01.Visualizer;

sealed record StagePillsProps(Stage Current);

/// <summary>One pill per stage: done ones dimmed, the current one highlighted.</summary>
sealed class StagePills : Component<StagePillsProps>
{
    static readonly string[] Names = ["Group", "Chart", "Sort", "Pick 3", "Multiply"];

    public override Element Render()
    {
        int current = Math.Min((int)Props.Current, Names.Length);
        Element[] pills = Names
            .Select((name, i) =>
                (Element)Border(
                    TextBlock(name).FontSize(13).Foreground(i <= current ? Palette.Ink : Palette.Dim)
                ).Padding(10, 4)
                 .CornerRadius(12)
                 .Background(i < current ? Palette.Dim : i == current ? Palette.Picked : Palette.PillIdle)
                 .WithKey($"pill-{name}"))
            .ToArray();

        return HStack(6, pills);
    }
}
