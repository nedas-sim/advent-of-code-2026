namespace AdventOfCode26.Day03.Visualizer;

sealed record SceneCanvasProps(Plan Plan, View View);

/// <summary>
/// The animated scene: the forest, drawn once per plan, under the moving items, which are composed at
/// both ends of the current tween and blended.
/// </summary>
sealed class SceneCanvas : Component<SceneCanvasProps>
{
    public override Element Render()
    {
        var (plan, view) = Props;
        List<Item> items = Item.Tween(Scene.Compose(plan, view.From), Scene.Compose(plan, view.To), view.T);

        Element forest = Memo(plan, () => Canvas(Scene.Forest(plan)).Size(Plan.W, Plan.H)).WithKey("forest");

        return Canvas([forest, .. items.Select(SceneItem.Render)])
            .Size(Plan.W, Plan.H)
            .Background(Palette.Scene)
            .Set(c => c.Clip = new RectangleGeometry { Rect = new Windows.Foundation.Rect(0, 0, Plan.W, Plan.H) });
    }
}
