namespace AdventOfCode26.Day03.Visualizer;

enum Stage { Anchor, Square, Fast, Total, Done }

/// <summary>
/// A resting point of the animation. <see cref="Anchor"/> indexes <see cref="Plan.Anchors"/> (-1: none lit),
/// <see cref="Counted"/> is the counter, and hits <see cref="First"/> .. First + <see cref="Count"/> are on screen.
/// <see cref="Busiest"/> marks the frames that dwell on the anchor with the most squares.
/// </summary>
sealed record Frame(Stage Stage, int Anchor = -1, int Counted = 0, int First = 0, int Count = 0, bool Busiest = false);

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
        int lit = -1;
        int intro = plan.Detailed + plan.Ramp;

        // The busiest anchor gets its own slow pass, unless the intro already plays it slowly.
        int busyFirst = plan.BusiestFirst, busyEnd = plan.BusiestFirst + plan.BusiestCount;
        bool dwell = plan.Busiest >= 0 && busyFirst >= intro;
        int fastTotal = plan.N - intro - (dwell ? plan.BusiestCount : 0);

        OneByOne(0, intro, i => i < plan.Detailed ? 1 : Math.Max(MinPace, Math.Pow(Decay, i - plan.Detailed + 1)));
        if (dwell)
        {
            FastForward(intro, busyFirst);
            OneByOne(busyFirst, busyEnd, _ => 1);

            // All of its squares at once, then back to the anchor alone.
            cues.Add(new(new Frame(Stage.Square, plan.Busiest, busyEnd, busyFirst, plan.BusiestCount, Busiest: true),
                600, 1800));
            cues.Add(new(new Frame(Stage.Anchor, plan.Busiest, busyEnd, Busiest: true), 400, 200));
            FastForward(busyEnd, plan.N);
        }
        else
        {
            FastForward(intro, plan.N);
        }

        cues.Add(new(new Frame(Stage.Total, Counted: plan.N), 600, 900));
        cues.Add(new(new Frame(Stage.Done, Counted: plan.N), 300, 0));
        return cues;

        // One square at a time: light its anchor if it is a new one, fade the square in (the counter
        // ticks up), hold, fade it out.
        void OneByOne(int from, int to, Func<int, double> paceOf)
        {
            for (int i = from; i < to; i++)
            {
                double pace = paceOf(i);
                int Ms(int ms) => (int)(ms * pace);
                int anchor = plan.Hits[i].Anchor;
                bool busiest = dwell && anchor == plan.Busiest;

                if (anchor != lit)
                {
                    int hold = busiest ? 1600 : 350;
                    cues.Add(new(new Frame(Stage.Anchor, anchor, i, Busiest: busiest), Ms(lit < 0 || busiest ? 700 : 450),
                        Ms(hold)));
                    lit = anchor;
                }
                cues.Add(new(new Frame(Stage.Square, anchor, i + 1, i, 1, busiest), Ms(450), Ms(650)));
                cues.Add(new(new Frame(Stage.Anchor, anchor, i + 1, Busiest: busiest), Ms(300),
                    Ms(plan.Small ? 150 : 0)));
            }
        }

        // Fast-forward in batches, each flashing all its squares at once. The batches are shared out
        // between the fast stretches by length.
        void FastForward(int from, int to)
        {
            int rest = to - from;
            if (rest <= 0)
                return;
            int steps = Math.Clamp((int)Math.Round(FastSteps * (double)rest / fastTotal), 1, rest);
            int done = from;
            for (int step = 1; step <= steps; step++)
            {
                int end = from + (int)Math.Ceiling(rest * (double)step / steps);
                cues.Add(new(new Frame(Stage.Fast, plan.Hits[end - 1].Anchor, end, done, end - done), FastMs, 0));
                done = end;
            }
            lit = plan.Hits[to - 1].Anchor;
        }
    }
}
