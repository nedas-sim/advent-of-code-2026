#:package Microsoft.UI.Reactor@0.1.0-preview.18
#:project ../AdventOfCode26.csproj
#:property OutputType=WinExe
#:property TargetFramework=net11.0-windows10.0.22621.0
#:property UseWinUI=true

// Animated walkthrough of Day 01: group -> chart -> sort -> pick 3 -> multiply.
// Run from the repo root (or use Visualize01.cmd):
//   dotnet run AdventOfCode26/Day01/Visualize01.cs -a x64 -p:WindowsAppSDKSelfContained=true
//
// Motion is tweened here, frame by frame, instead of with Reactor's animation modifiers:
// in 0.1.0-preview.18, .Animate() throws on elements that also use .Translation(), and WinUI's
// TranslationTransition breaks Reactor's element pool on unmount. Both are fixed upstream but not on NuGet yet.

using System.Diagnostics;
using AdventOfCode26.Day01;
using AdventOfCode26.Shared;
using Microsoft.UI.Reactor;
using Microsoft.UI.Reactor.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using static Microsoft.UI.Reactor.Factories;
using IdCount = AdventOfCode26.Day01.Solution01.IdCount;

// The input files are copied next to the build output; Solution01 reads them by bare name.
Directory.SetCurrentDirectory(AppContext.BaseDirectory);

ReactorApp.Run<Day01Visualizer>("Day 01 · visualizer", width: 1110, height: 880);

enum Stage { Group, Chart, Sort, Pick, Multiply, Done }

/// <summary>A resting point of the animation. Step counts group batches; Sub splits a stage in two.</summary>
sealed record Frame(Stage Stage, int Step = 0, int Sub = 0)
{
    public static readonly Frame Start = new(Stage.Group);
}

/// <summary>What is on screen: a tween from one frame to the next, T in 0..1.</summary>
sealed record View(Frame From, Frame To, double T)
{
    public static readonly View Start = new(Frame.Start, Frame.Start, 1);
}

sealed record Combo(string Title, string Blurb, PartOfDay Part, DataSet Data);

readonly record struct Camera(double Sx, double Sy, double Tx, double Ty)
{
    public static readonly Camera Identity = new(1, 1, 0, 0);
    public double X(double x) => x * Sx + Tx;
    public double Y(double y) => y * Sy + Ty;
}

static class Palette
{
    public const string Scene = "#141821";
    public const string Bar = "#4C8BF5";
    public const string Token = "#5B95F7";
    public const string Dot = "#A9C4FA";
    public const string Picked = "#F2B705";
    public const string Tie = "#E8590C";
    public const string Text = "#E6E9EF";
    public const string Dim = "#8A93A6";
    public const string Error = "#FF5C5C";
    public const string Ink = "#10131A";
    public const string PillIdle = "#262C38";
    public const string Clear = "#00000000";
}

/// <summary>
/// One drawable thing in the scene, in screen pixels. Items with the same key in two frames
/// are tweened; an item in only one of them fades in or out.
/// </summary>
sealed record Item(
    string Key,
    double X, double Y, double W, double H,
    string Color,
    double Opacity = 1,
    double Radius = 0,
    string? Text = null,
    double? Number = null,
    double FontSize = 14,
    bool Bold = false,
    string TextColor = Palette.Text,
    bool Centered = true)
{
    public static Item Lerp(Item? a, Item? b, double t)
    {
        if (a is null) return b! with { Opacity = b.Opacity * t };
        if (b is null) return a with { Opacity = a.Opacity * (1 - t) };

        Item late = t < 0.5 ? a : b;
        return late with
        {
            X = Mix(a.X, b.X, t),
            Y = Mix(a.Y, b.Y, t),
            W = Mix(a.W, b.W, t),
            H = Mix(a.H, b.H, t),
            Opacity = Mix(a.Opacity, b.Opacity, t),
            Number = a.Number is { } from && b.Number is { } to ? Mix(from, to, t) : b.Number,
        };
    }

    static double Mix(double a, double b, double t) => a + (b - a) * t;
}

/// <summary>Everything the animation needs, computed once per part/input combination.</summary>
sealed class Plan
{
    public const double W = 1040, H = 640, Pad = 20;
    public const double Baseline = 500, ChartH = 400;
    public const double ReadX = W / 2, ReadY = 24;

    public required Combo Combo { get; init; }
    public required string[] Ids { get; init; }
    /// <summary>Distinct IDs in order of first appearance (the order the piles form in).</summary>
    public required IReadOnlyList<IdCount> Piles { get; init; }
    public required int[] PileOf { get; init; }
    public required int[] Occurrence { get; init; }
    public required IReadOnlyList<IdCount> Ordered { get; init; }
    public required int[] RankOf { get; init; }
    public required IReadOnlyList<IdCount> Picked { get; init; }
    public required uint Result { get; init; }
    public required uint SolveResult { get; init; }
    public required int TiedOutside { get; init; }
    public required int MaxCount { get; init; }
    public required int BatchSize { get; init; }
    public required int GroupSteps { get; init; }
    public required Camera Zoom { get; init; }

    public int N => Ids.Length;
    public int K => Piles.Count;
    /// <summary>Small inputs drop one labelled token at a time; big ones drop batches of dots.</summary>
    public bool Detailed => BatchSize == 1;
    public double SlotW => (W - 2 * Pad) / K;
    public double BarW => Detailed ? SlotW * 0.6 : Math.Max(SlotW * 0.8, 1);
    public double Unit => ChartH / MaxCount;
    public double SlotX(int slot) => Pad + slot * SlotW;
    public double BarLeft(int slot) => SlotX(slot) + (SlotW - BarW) / 2;
    public double SlotCenter(int slot) => SlotX(slot) + SlotW / 2;
    public int CutoffCount => Picked[^1].Count;
    public bool IsTie(int rank) => rank >= Picked.Count && Ordered[rank].Count == CutoffCount;

    public static Plan Build(Combo combo)
    {
        string[] ids = Solution01.ReadIds(combo.Data);
        IReadOnlyList<IdCount> piles = Solution01.CountIds(ids);
        IReadOnlyList<IdCount> ordered = Solution01.OrderByPart(piles, combo.Part);
        IReadOnlyList<IdCount> picked = Solution01.PickTop3(ordered);

        Dictionary<string, int> pileIndex = piles.Select((p, i) => (p.Id, i)).ToDictionary(x => x.Id, x => x.i);
        Dictionary<string, int> rankIndex = ordered.Select((p, i) => (p.Id, i)).ToDictionary(x => x.Id, x => x.i);

        var seen = new int[piles.Count];
        var pileOf = new int[ids.Length];
        var occurrence = new int[ids.Length];
        for (int i = 0; i < ids.Length; i++)
        {
            pileOf[i] = pileIndex[ids[i]];
            occurrence[i] = seen[pileOf[i]]++;
        }

        int batch = ids.Length <= 60 ? 1 : (int)Math.Ceiling(ids.Length / 40.0);
        int cutoff = picked[^1].Count;
        int tiedOutside = ordered.Skip(picked.Count).Count(p => p.Count == cutoff);
        int maxCount = piles.Max(p => p.Count);

        // Zoom onto the picked bars plus a few of the ones they beat on a tie.
        int k = piles.Count;
        int zoomEnd = Math.Clamp(picked.Count + Math.Min(tiedOutside, 3) + 1, Math.Min(4, k), Math.Min(k, 12));
        double slotW = (W - 2 * Pad) / k;
        double x0 = Pad - slotW * 0.2, x1 = Pad + zoomEnd * slotW + slotW * 0.2;
        double sx = W * 0.9 / (x1 - x0);
        double sy = Math.Max(1, 0.85 * maxCount / ordered.Take(zoomEnd).Max(p => p.Count));
        var zoom = new Camera(sx, sy, W * 0.05 - x0 * sx, Baseline * (1 - sy));

        return new Plan
        {
            Combo = combo,
            Ids = ids,
            Piles = piles,
            PileOf = pileOf,
            Occurrence = occurrence,
            Ordered = ordered,
            RankOf = piles.Select(p => rankIndex[p.Id]).ToArray(),
            Picked = picked,
            Result = Solution01.Multiply(picked),
            SolveResult = Solution01.Solve(combo.Part, combo.Data),
            TiedOutside = tiedOutside,
            MaxCount = maxCount,
            BatchSize = batch,
            GroupSteps = (ids.Length + batch - 1) / batch,
            Zoom = zoom,
        };
    }
}

/// <summary>Plays the timeline: tween to each frame, then hold. Pausing freezes the clock mid-tween.</summary>
static class Director
{
    const int GroupMs = 7000;
    const int FrameMs = 15;

    public static async Task RunAsync(Plan plan, Action<View> show, Ref<bool> paused, CancellationToken ct)
    {
        var timeline = new List<(Frame To, int TweenMs, int HoldMs)>();
        int tick = GroupMs / (plan.GroupSteps + 1);
        for (int step = 1; step <= plan.GroupSteps + 1; step++)
            timeline.Add((new Frame(Stage.Group, step), tick, 0));
        timeline.Add((new Frame(Stage.Chart), 900, 900));
        timeline.Add((new Frame(Stage.Sort), 1300, 900));
        timeline.Add((new Frame(Stage.Pick), 1500, 150));          // camera zooms in
        timeline.Add((new Frame(Stage.Pick, Sub: 1), 500, 1800));  // labels, highlight, tie markers
        timeline.Add((new Frame(Stage.Multiply), 900, 250));       // chips fly into the equation
        timeline.Add((new Frame(Stage.Multiply, Sub: 1), 1500, 0)); // result counts up
        timeline.Add((new Frame(Stage.Done, Sub: 1), 300, 0));

        try
        {
            var clock = Stopwatch.StartNew();
            Frame from = Frame.Start;
            show(View.Start);

            foreach (var (to, tweenMs, holdMs) in timeline)
            {
                await Play(tweenMs, t => show(new View(from, to, t)));
                from = to;
                await Play(holdMs, null);
            }

            async Task Play(int ms, Action<double>? onFrame)
            {
                double elapsed = 0;
                long last = clock.ElapsedMilliseconds;
                while (elapsed < ms)
                {
                    await Task.Delay(FrameMs, ct);
                    long now = clock.ElapsedMilliseconds;
                    if (!paused.Current)
                    {
                        elapsed += now - last;
                        onFrame?.Invoke(Math.Min(1, elapsed / ms));
                    }
                    last = now;
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Back, Replay or window close.
        }
    }
}

/// <summary>Builds the scene for one frame. Pure: the same plan and frame always give the same items.</summary>
static class Scene
{
    public static List<Item> Compose(Plan plan, Frame frame)
    {
        Camera camera = frame.Stage >= Stage.Pick ? plan.Zoom : Camera.Identity;
        var items = new List<Item>();
        Bars(plan, frame, camera, items);
        Tokens(plan, frame, items);
        Labels(plan, frame, camera, items);
        Equation(plan, frame, camera, items);
        return items;
    }

    public static List<Item> Tween(List<Item> from, List<Item> to, double t)
    {
        double eased = t < 0.5 ? 4 * t * t * t : 1 - Math.Pow(-2 * t + 2, 3) / 2;
        Dictionary<string, Item> before = from.ToDictionary(i => i.Key);
        var result = new List<Item>(to.Count + 16);
        foreach (Item b in to)
        {
            before.Remove(b.Key, out Item? a);
            result.Add(Item.Lerp(a, b, eased));
        }
        foreach (Item a in before.Values)
            result.Add(Item.Lerp(a, null, eased));
        return result;
    }

    static bool Highlighted(Frame frame) => frame.Stage > Stage.Pick || frame is { Stage: Stage.Pick, Sub: 1 };

    static int Slot(Plan plan, Frame frame, int pile) => frame.Stage >= Stage.Sort ? plan.RankOf[pile] : pile;

    /// <summary>One bar per distinct ID, growing up from the baseline.</summary>
    static void Bars(Plan plan, Frame frame, Camera camera, List<Item> items)
    {
        int[] counts = frame.Stage == Stage.Group
            ? LandedCounts(plan, frame.Step)
            : plan.Piles.Select(p => p.Count).ToArray();
        bool highlight = Highlighted(frame);
        bool hidden = plan.Detailed && frame.Stage == Stage.Group; // test input shows tokens instead

        for (int p = 0; p < plan.K; p++)
        {
            int rank = plan.RankOf[p];
            string color = !highlight ? Palette.Bar
                : rank < plan.Picked.Count ? Palette.Picked
                : plan.IsTie(rank) ? Palette.Tie
                : Palette.Bar;
            double h = counts[p] * plan.Unit * camera.Sy;

            items.Add(new Item(
                $"bar-{plan.Piles[p].Id}",
                X: camera.X(plan.BarLeft(Slot(plan, frame, p))),
                Y: camera.Y(Plan.Baseline) - h,
                W: plan.BarW * camera.Sx,
                H: h,
                Color: color,
                Opacity: hidden ? 0 : highlight && color == Palette.Bar ? 0.35 : 1,
                Radius: plan.Detailed ? 6 : 0));
        }
    }

    static int[] LandedCounts(Plan plan, int step)
    {
        var counts = new int[plan.K];
        int landed = Math.Min(step * plan.BatchSize, plan.N);
        for (int i = 0; i < landed; i++)
            counts[plan.PileOf[i]]++;
        return counts;
    }

    /// <summary>
    /// Values being read. Batch s sits at the reading spot on step s and lands on its pile on step s + 1.
    /// Test input keeps its tokens stacked until the chart takes over; dots vanish once they land.
    /// </summary>
    static void Tokens(Plan plan, Frame frame, List<Item> items)
    {
        if (frame.Stage > Stage.Chart || (!plan.Detailed && frame.Stage != Stage.Group))
            return;

        int step = frame.Stage == Stage.Group ? frame.Step : plan.GroupSteps + 1;
        int end = Math.Min((step + 1) * plan.BatchSize, plan.N);
        int start = plan.Detailed ? 0 : Math.Max(0, (step - 1) * plan.BatchSize);

        for (int i = start; i < end; i++)
        {
            bool reading = i / plan.BatchSize == step;
            int pile = plan.PileOf[i];
            double landY = Plan.Baseline - (plan.Occurrence[i] + 1) * plan.Unit;

            if (plan.Detailed)
            {
                (double x, double y) = reading
                    ? (Plan.ReadX - plan.BarW / 2, Plan.ReadY)
                    : (plan.BarLeft(pile), landY + 2);
                items.Add(new Item($"tok-{i}", x, y, plan.BarW, plan.Unit - 4, Palette.Token,
                    Opacity: frame.Stage == Stage.Chart ? 0 : 1, Radius: 6,
                    Text: plan.Ids[i], FontSize: 18, Bold: true));
            }
            else
            {
                const double size = 5;
                double jitter = (i % plan.BatchSize - plan.BatchSize / 2.0) * 4;
                (double x, double y) = reading
                    ? (Plan.ReadX + jitter, Plan.ReadY)
                    : (plan.SlotCenter(pile) - size / 2, landY - size);
                items.Add(new Item($"dot-{i}", x, y, size, size, Palette.Dot, Radius: size / 2));
            }
        }
    }

    /// <summary>ID and count labels, kept at a readable size whatever the zoom.</summary>
    static void Labels(Plan plan, Frame frame, Camera camera, List<Item> items)
    {
        if (frame.Stage == Stage.Group)
            return;
        // Big inputs: labels only make sense once zoomed in, so wait for the zoom to land.
        if (!plan.Detailed && (frame.Stage < Stage.Pick || frame is { Stage: Stage.Pick, Sub: 0 }))
            return;

        bool highlight = Highlighted(frame);
        const double labelW = 90, labelH = 22;

        for (int p = 0; p < plan.K; p++)
        {
            int rank = plan.RankOf[p];
            double cx = camera.X(plan.SlotCenter(Slot(plan, frame, p)));
            if (plan.SlotW * camera.Sx < 28 || cx < -labelW || cx > Plan.W + labelW)
                continue;

            IdCount pile = plan.Piles[p];
            bool picked = highlight && rank < plan.Picked.Count;
            bool tie = highlight && plan.IsTie(rank);
            double top = camera.Y(Plan.Baseline) - pile.Count * plan.Unit * camera.Sy;

            items.Add(new Item($"count-{pile.Id}", cx - labelW / 2, top - labelH - 4, labelW, labelH, Palette.Clear,
                Text: $"×{pile.Count}", FontSize: 14,
                TextColor: picked ? Palette.Picked : tie ? Palette.Tie : Palette.Dim));

            if (picked)
                continue; // the picked IDs become chips, see Equation

            items.Add(new Item($"id-{pile.Id}", cx - labelW / 2, Plan.Baseline + 8, labelW, labelH, Palette.Clear,
                Text: tie ? $"{pile.Id} (tie)" : pile.Id, FontSize: 16, Bold: true,
                TextColor: tie ? Palette.Tie : Palette.Text));
        }
    }

    /// <summary>The picked IDs as chips: under their bars while picking, then in a × b × c = result.</summary>
    static void Equation(Plan plan, Frame frame, Camera camera, List<Item> items)
    {
        bool picking = frame is { Stage: Stage.Pick, Sub: 1 };
        if (!picking && frame.Stage < Stage.Multiply)
            return;

        const double chipW = 104, chipH = 36, opW = 40, resultW = 300, rowY = 578;
        double pitch = chipW + opW;
        double rowX = (Plan.W - (plan.Picked.Count * pitch + resultW)) / 2;

        if (picking && plan.TiedOutside > 0)
        {
            items.Add(new Item("tie-note", 24, 16, Plan.W - 48, 22, Palette.Clear,
                Text: $"{plan.TiedOutside} more ID{(plan.TiedOutside == 1 ? "" : "s")} also appear ×{plan.CutoffCount}. " +
                      "Equal counts keep input order, so the ones seen first win.",
                TextColor: Palette.Tie, Centered: false));
        }

        for (int r = 0; r < plan.Picked.Count; r++)
        {
            (double x, double y) = picking
                ? (camera.X(plan.SlotCenter(r)) - chipW / 2, Plan.Baseline + 4)
                : (rowX + r * pitch, rowY);
            items.Add(new Item($"chip-{r}", x, y, chipW, chipH, Palette.Picked, Radius: 8,
                Text: plan.Picked[r].Id, FontSize: 20, Bold: true, TextColor: Palette.Ink));
        }

        if (frame.Stage < Stage.Multiply)
            return;

        for (int r = 0; r < plan.Picked.Count; r++)
        {
            items.Add(new Item($"op-{r}", rowX + r * pitch + chipW, rowY, opW, chipH, Palette.Clear,
                Text: r == plan.Picked.Count - 1 ? "=" : "×", FontSize: 24));
        }

        bool done = frame.Stage == Stage.Done;
        items.Add(new Item("result", rowX + plan.Picked.Count * pitch + 8, rowY - 4, resultW, chipH + 8, Palette.Clear,
            Number: frame.Sub == 1 ? plan.Result : 0, FontSize: 28, Bold: true,
            TextColor: done ? Palette.Picked : Palette.Text, Centered: false));

        if (done && plan.Result != plan.SolveResult)
        {
            items.Add(new Item("mismatch", 24, Plan.H - 30, Plan.W - 48, 22, Palette.Clear,
                Text: $"Mismatch: Solution01.Solve returns {plan.SolveResult:N0}",
                TextColor: Palette.Error, Centered: false));
        }
    }
}

sealed class Day01Visualizer : Component
{
    static readonly Combo[] Combos =
    [
        new("Part 1 · Test", "Most frequent IDs, sample input", PartOfDay.One, DataSet.Test),
        new("Part 1 · Exercise", "Most frequent IDs, full input", PartOfDay.One, DataSet.Exercise),
        new("Part 2 · Test", "Least frequent IDs, sample input", PartOfDay.Two, DataSet.Test),
        new("Part 2 · Exercise", "Least frequent IDs, full input", PartOfDay.Two, DataSet.Exercise),
    ];

    static readonly string[] StageNames = ["Group", "Chart", "Sort", "Pick 3", "Multiply"];

    public override Element Render()
    {
        var (selected, setSelected) = UseState(-1);
        var (runId, setRunId) = UseState(0);
        var (view, setView) = UseState(View.Start);
        var (paused, setPaused) = UseState(false);
        var pausedRef = UseRef(false);
        Plan? plan = UseMemo<Plan?, int>(() => selected < 0 ? null : Plan.Build(Combos[selected]), selected);

        UseEffect(() =>
        {
            if (plan is null)
                return () => { };

            var cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;
            _ = Task.Run(() => Director.RunAsync(plan, setView, pausedRef, token));
            return () => cts.Cancel();
        }, selected, runId);

        void Restart()
        {
            pausedRef.Current = false;
            setPaused(false);
            setView(View.Start);
            setRunId(runId + 1);
        }

        if (plan is null)
            return StartScreen(i =>
            {
                setSelected(i);
                Restart();
            });

        return VStack(10,
            Header(plan, view.To, paused,
                onBack: () => setSelected(-1),
                onPause: () =>
                {
                    pausedRef.Current = !paused;
                    setPaused(!paused);
                },
                onReplay: Restart),
            TextBlock(Describe(plan, view.To)).FontSize(15).Foreground(Palette.Dim),
            SceneCanvas(plan, view)
        ).Padding(20);
    }

    static Element StartScreen(Action<int> start) =>
        VStack(16,
            Title("Day 01 · visualizer"),
            TextBlock("Pick a part and an input to watch the answer come together.").Foreground(Palette.Dim),
            HStack(16, Card(0, start), Card(1, start)),
            HStack(16, Card(2, start), Card(3, start))
        ).Padding(32);

    static Element Card(int index, Action<int> start) =>
        Button(
            VStack(6,
                SubHeading(Combos[index].Title),
                Caption(Combos[index].Blurb)
            ).Padding(8),
            () => start(index)
        ).AutomationName($"Play {Combos[index].Title}")
         .Size(260, 110);

    static Element Header(Plan plan, Frame frame, bool paused, Action onBack, Action onPause, Action onReplay)
    {
        int current = Math.Min((int)frame.Stage, StageNames.Length);
        Element[] pills = StageNames
            .Select((name, i) =>
                (Element)Border(
                    TextBlock(name).FontSize(13).Foreground(i <= current ? Palette.Ink : Palette.Dim)
                ).Padding(10, 4)
                 .CornerRadius(12)
                 .Background(i < current ? Palette.Dim : i == current ? Palette.Picked : Palette.PillIdle)
                 .WithKey($"pill-{name}"))
            .ToArray();

        bool done = frame.Stage == Stage.Done;
        return HStack(12,
            Button("← Back", onBack),
            SubHeading(plan.Combo.Title).VAlign(VerticalAlignment.Center),
            HStack(6, pills).VAlign(VerticalAlignment.Center),
            Button(paused ? "Resume" : "Pause", onPause).IsEnabled(!done),
            Button("Replay", onReplay)
        );
    }

    static string Describe(Plan plan, Frame frame)
    {
        bool part1 = plan.Combo.Part is PartOfDay.Part1;
        return frame.Stage switch
        {
            Stage.Group => $"Reading the input: {Math.Min(frame.Step * plan.BatchSize, plan.N)} / {plan.N} values, piling up equal IDs",
            Stage.Chart => $"{plan.N} values → {plan.K} distinct IDs. Bar height is how often an ID appears.",
            Stage.Sort => part1 ? "Sorting by count, most frequent first" : "Sorting by count, least frequent first",
            Stage.Pick => "Taking the first 3",
            _ => $"{string.Join(" × ", plan.Picked.Select(p => p.Id))} = {plan.Result:N0}",
        };
    }

    static Element SceneCanvas(Plan plan, View view)
    {
        List<Item> items = Scene.Tween(Scene.Compose(plan, view.From), Scene.Compose(plan, view.To), view.T);

        return Canvas(items.Select(Draw).ToArray())
            .Size(Plan.W, Plan.H)
            .Background(Palette.Scene)
            .Set(c => c.Clip = new RectangleGeometry { Rect = new Windows.Foundation.Rect(0, 0, Plan.W, Plan.H) });
    }

    static Element Draw(Item item)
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
