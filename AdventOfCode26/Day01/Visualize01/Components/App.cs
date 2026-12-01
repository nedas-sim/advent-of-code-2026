namespace AdventOfCode26.Day01.Visualizer;

/// <summary>Root component. Owns all state; children get it as props and report back through callbacks.</summary>
sealed class App : Component
{
    public override Element Render()
    {
        var (selected, setSelected) = UseState(-1);
        var (runId, setRunId) = UseState(0);
        var (view, setView) = UseState(View.Start);
        var (paused, setPaused) = UseState(false);
        var pausedRef = UseRef(false);
        Plan? plan = UseMemo<Plan?, int>(() => selected < 0 ? null : Plan.Build(Combo.All[selected]), selected);

        UseEffect(() =>
        {
            if (plan is null)
                return () => { };

            var cts = new CancellationTokenSource();
            CancellationToken token = cts.Token;
            IReadOnlyList<Cue> timeline = Timeline.Build(plan);
            _ = Task.Run(() => Director.RunAsync(timeline, setView, pausedRef, token));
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
        {
            return Component<StartScreen, StartScreenProps>(new(Combo.All, OnStart: i =>
            {
                setSelected(i);
                Restart();
            }));
        }

        return VStack(10,
            Component<Header, HeaderProps>(new(plan, view.To, paused,
                OnBack: () => setSelected(-1),
                OnPause: () =>
                {
                    pausedRef.Current = !paused;
                    setPaused(!paused);
                },
                OnReplay: Restart)),
            Component<StageCaption, StageCaptionProps>(new(plan, view.To)),
            Component<SceneCanvas, SceneCanvasProps>(new(plan, view))
        ).Padding(20);
    }
}
