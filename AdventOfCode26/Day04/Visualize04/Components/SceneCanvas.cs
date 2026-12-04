namespace AdventOfCode26.Day04.Visualizer;

sealed record SceneCanvasProps(Plan Plan, View View);

/// <summary>
/// The animated scene: part 2's whole-loop strip, drawn once when it first shows, under the moving items,
/// which are composed at both ends of the current tween and blended.
/// </summary>
sealed class SceneCanvas : Component<SceneCanvasProps>
{
    public override Element Render()
    {
        var (plan, view) = Props;
        List<Item> items = Item.Tween(Scene.Compose(plan, view.From), Scene.Compose(plan, view.To), view.T);

        Element[] under = Scene.LoopShown(plan, view.To)
            ? [Memo(plan, () => Canvas(Scene.Loop(plan)).Size(Plan.W, Plan.H)).WithKey("loop")]
            : [];

        return Canvas([.. under, .. items.Select(SceneItem.Render)])
            .Size(Plan.W, Plan.H)
            .Background(Palette.Scene)
            .Set(c => c.Clip = new RectangleGeometry { Rect = new Windows.Foundation.Rect(0, 0, Plan.W, Plan.H) });
    }
}
