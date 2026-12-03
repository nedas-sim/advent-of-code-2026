namespace AdventOfCode26.Day03.Visualizer;

/// <summary>Root component. Owns all state; children get it as props and report back through callbacks.</summary>
sealed class App : Component
{
    public override Element Render()
    {
        var (selected, setSelected) = UseState(-1);
        var (runId, setRunId) = UseState(0);
        var (view, setView) = UseState<View?>(null);
        var (paused, setPaused) = UseState(false);
        var (speed, setSpeed) = UseState(1.0);
        var pausedRef = UseRef(false);
        var speedRef = UseRef(1.0);
        var skipRef = UseRef(false);
        Plan? plan = UseMemo<Plan?, int>(() => selected < 0 ? null : Plan.Build(Combo.All[selected]), selected);

        UseEffect(() =>
        {
            if (plan is null)
                return () => { };

            var cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;
            IReadOnlyList<Cue> timeline = Timeline.Build(plan);
            _ = Task.Run(() => Director.RunAsync(plan.Start, timeline, setView, pausedRef, speedRef, skipRef, token));
            return () => cts.Cancel();
        }, selected, runId);

        void Restart()
        {
            pausedRef.Current = false;
            skipRef.Current = false;
            setPaused(false);
            setView(null);
            setRunId(runId + 1);
        }

        if (plan is null)
        {
            return Component<StartScreen, StartScreenProps>(new(Combo.All, OnStart: i =>
            {
                setSelected(i);
                Restart();
            }));
        }

        View shown = view ?? new View(plan.Start, plan.Start, 1);

        return VStack(10,
            Component<Header, HeaderProps>(new(plan, shown.To, paused, speed,
                OnBack: () => setSelected(-1),
                OnPause: () =>
                {
                    pausedRef.Current = !paused;
                    setPaused(!paused);
                },
                OnReplay: Restart,
                OnSkip: () => skipRef.Current = true,
                OnSpeed: value =>
                {
                    speedRef.Current = value;
                    setSpeed(value);
                })),
            Component<StageCaption, StageCaptionProps>(new(plan, shown.To)),
            Component<SceneCanvas, SceneCanvasProps>(new(plan, shown))
        ).Padding(20);
    }
}
