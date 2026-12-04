namespace AdventOfCode26.Day04.Visualizer;

sealed record StartScreenProps(IReadOnlyList<Combo> Combos, Action<int> OnStart);

/// <summary>Title and a two-column grid of combo cards.</summary>
sealed class StartScreen : Component<StartScreenProps>
{
    public override Element Render()
    {
        var (combos, onStart) = Props;

        Element[] rows = combos
            .Chunk(2)
            .Select((pair, row) => (Element)HStack(16, pair
                    .Select((combo, col) => (Element)Component<ComboCard, ComboCardProps>(
                            new(combo, OnClick: () => onStart(row * 2 + col)))
                        .WithKey(combo.Title))
                    .ToArray())
                .WithKey($"row-{row}"))
            .ToArray();

        return VStack(16, [
            Title("Day 04 · visualizer"),
            TextBlock("Pick a part and an input to watch barcodes get cut into rows and ANDed down to the shortest loop.")
                .Foreground(Palette.Dim),
            .. rows,
        ]).Padding(32);
    }
}
