namespace AdventOfCode26.Day02.Visualizer;

/// <summary>
/// Draws one scene item. A plain render function rather than a Component: it runs for every item on
/// every animation frame, and Canvas positioning has to sit on the element the Canvas receives.
/// </summary>
static class SceneItem
{
    public static Element Render(Item item)
    {
        Element content = Empty();
        string? text = item.Number is { } n ? Math.Round(n).ToString("N0") : item.Text;
        if (text is not null)
        {
            TextBlockElement label = TextBlock(text)
                .FontSize(item.FontSize)
                .Foreground(item.TextColor)
                .VAlign(VerticalAlignment.Center)
                .HAlign(item.Centered ? HorizontalAlignment.Center : HorizontalAlignment.Left);
            content = item.Bold ? label.Bold() : label;
        }

        return Border(content)
            .Size(Math.Max(item.W, 0), Math.Max(item.H, 0))
            .CornerRadius(item.Radius)
            .Background(item.Color)
            .Opacity(Math.Clamp(item.Opacity, 0, 1))
            .IsHitTestVisible(false)
            .Canvas(item.X, item.Y)
            .WithKey(item.Key);
    }
}
