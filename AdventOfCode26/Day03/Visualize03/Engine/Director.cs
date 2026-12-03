namespace AdventOfCode26.Day03.Visualizer;

/// <summary>
/// Plays a timeline: tween to each frame, then hold. Pausing freezes the clock mid-tween,
/// <c>speed</c> scales the clock, and <c>skip</c> jumps straight to the last frame.
/// </summary>
static class Director
{
    const int FrameMs = 15;

    public static async Task RunAsync(
        Frame start, IReadOnlyList<Cue> timeline, Action<View> show,
        Ref<bool> paused, Ref<double> speed, Ref<bool> skip, CancellationToken ct)
    {
        try
        {
            var clock = Stopwatch.StartNew();
            Frame from = start;
            show(new View(start, start, 1));

            foreach (var (to, tweenMs, holdMs) in timeline)
            {
                if (!await Play(tweenMs, t => show(new View(from, to, t))))
                    break;
                from = to;
                if (!await Play(holdMs, null))
                    break;
            }

            if (skip.Current && timeline.Count > 0)
            {
                Frame last = timeline[^1].To;
                show(new View(last, last, 1));
            }

            // False when the user asked to skip to the end.
            async Task<bool> Play(int ms, Action<double>? onFrame)
            {
                double elapsed = 0;
                long last = clock.ElapsedMilliseconds;
                while (elapsed < ms)
                {
                    if (skip.Current)
                        return false;
                    await Task.Delay(FrameMs, ct);
                    long now = clock.ElapsedMilliseconds;
                    if (!paused.Current)
                    {
                        elapsed += (now - last) * speed.Current;
                        onFrame?.Invoke(Math.Min(1, elapsed / ms));
                    }
                    last = now;
                }
                return true;
            }
        }
        catch (OperationCanceledException)
        {
            // Back, Replay or window close.
        }
    }
}
