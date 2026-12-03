namespace AdventOfCode26.Day03.Visualizer;

enum Stage { Anchor, Square, Fast, Total, Done }

/// <summary>
/// A resting point of the animation. <see cref="Anchor"/> indexes <see cref="Plan.Anchors"/> (-1: none lit),
/// <see cref="Counted"/> is the counter, and hits <see cref="First"/> .. First + <see cref="Count"/> are on screen.
/// </summary>
sealed record Frame(Stage Stage, int Anchor = -1, int Counted = 0, int First = 0, int Count = 0);

/// <summary>What is on screen: a tween from one frame to the next, T in 0..1.</summary>
sealed record View(Frame From, Frame To, double T);

/// <summary>One step of the timeline: tween to a frame over TweenMs, then hold it for HoldMs.</summary>
readonly record struct Cue(Frame To, int TweenMs, int HoldMs);

static class Timeline
{
    const int FastSteps = 60, FastMs = 80;
    /// <summary>Each ramp square plays this much faster than the one before, down to <see cref="MinPace"/>.</summary>
    const double Decay = 0.72, MinPace = 0.1;

    public static IReadOnlyList<Cue> Build(Plan plan)
    {
        var cues = new List<Cue>();
        int slow = plan.Detailed + plan.Ramp;
        int lit = -1;

        // One square at a time: light its anchor if it is a new one, fade the square in (the counter
        // ticks up), hold, fade it out.
        for (int i = 0; i < slow; i++)
        {
            double pace = i < plan.Detailed ? 1 : Math.Max(MinPace, Math.Pow(Decay, i - plan.Detailed + 1));
            int Ms(int ms) => (int)(ms * pace);
            int anchor = plan.Hits[i].Anchor;

            if (anchor != lit)
            {
                cues.Add(new(new Frame(Stage.Anchor, anchor, i), Ms(lit < 0 ? 700 : 450), Ms(350)));
                lit = anchor;
            }
            cues.Add(new(new Frame(Stage.Square, anchor, i + 1, i, 1), Ms(450), Ms(650)));
            cues.Add(new(new Frame(Stage.Anchor, anchor, i + 1), Ms(300), Ms(plan.Small ? 150 : 0)));
        }

        // Fast-forward the rest in batches: each batch flashes all its squares at once.
        int rest = plan.N - slow;
        int steps = Math.Min(FastSteps, rest);
        int done = slow;
        for (int step = 1; step <= steps; step++)
        {
            int end = slow + (int)Math.Ceiling(rest * (double)step / steps);
            cues.Add(new(new Frame(Stage.Fast, plan.Hits[end - 1].Anchor, end, done, end - done), FastMs, 0));
            done = end;
        }

        cues.Add(new(new Frame(Stage.Total, Counted: plan.N), 600, 900));
        cues.Add(new(new Frame(Stage.Done, Counted: plan.N), 300, 0));
        return cues;
    }
}
