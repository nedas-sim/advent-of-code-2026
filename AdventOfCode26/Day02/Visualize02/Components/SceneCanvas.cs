namespace AdventOfCode26.Day02.Visualizer;

sealed record SceneCanvasProps(Plan Plan, View View);

/// <summary>The animated scene: composes both ends of the current tween, blends them, draws the items.</summary>
sealed class SceneCanvas : Component<SceneCanvasProps>
{
    public override Element Render()
    {
        var (plan, view) = Props;
        List<Item> items = Item.Tween(Scene.Compose(plan, view.From), Scene.Compose(plan, view.To), view.T);

        return Canvas(items.Select(SceneItem.Render).ToArray())
            .Size(Plan.W, Plan.H)
            .Background(Palette.Scene)
            .Set(c => c.Clip = new RectangleGeometry { Rect = new Windows.Foundation.Rect(0, 0, Plan.W, Plan.H) });
    }
}
