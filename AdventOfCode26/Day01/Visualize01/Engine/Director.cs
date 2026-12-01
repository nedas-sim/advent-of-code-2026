namespace AdventOfCode26.Day01.Visualizer;

/// <summary>Plays a timeline: tween to each frame, then hold. Pausing freezes the clock mid-tween.</summary>
static class Director
{
    const int FrameMs = 15;

    public static async Task RunAsync(IReadOnlyList<Cue> timeline, Action<View> show, Ref<bool> paused, CancellationToken ct)
    {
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
