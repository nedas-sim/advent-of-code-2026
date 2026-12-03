namespace AdventOfCode26.Day03.Visualizer;

/// <summary>
/// Draws one scene item. A plain render function rather than a Component: it runs for every item on
/// every animation frame, and Canvas positioning has to sit on the element the Canvas receives.
/// </summary>
static class SceneItem
{
    public static Element Render(Item item)
    {
        double opacity = Math.Clamp(item.Opacity, 0, 1);

        if (item.IsLine)
        {
            return Line(item.X, item.Y, item.X2!.Value, item.Y2!.Value)
                .Stroke(Palette.BrushOf(item.Color))
                .StrokeThickness(Math.Max(item.W, 0))
                .Set(l =>
                {
                    l.StrokeStartLineCap = PenLineCap.Round;
                    l.StrokeEndLineCap = PenLineCap.Round;
                })
                .Opacity(opacity)
                .IsHitTestVisible(false)
                .WithKey(item.Key);
        }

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
            .Opacity(opacity)
            .IsHitTestVisible(false)
            .Canvas(item.X, item.Y)
            .WithKey(item.Key);
    }
}
