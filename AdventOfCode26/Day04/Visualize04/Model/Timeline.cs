namespace AdventOfCode26.Day04.Visualizer;

enum Stage { Cut, And, Check, Fast, Sweep, Fit, Total, Done }

/// <summary>
/// A resting point of the animation. <see cref="Attempt"/> indexes <see cref="Plan.Attempts"/> (-1: no stack);
/// <see cref="Step"/> is -2 with the barcode still on the tape, -1 just cut, else the AND step done.
/// <see cref="Verdict"/> shows whether the length fits. <see cref="Counted"/> sums the instructions found and
/// <see cref="Finished"/> counts finished barcodes. <see cref="Barcode"/> is the one a part 1 fast-forward shows,
/// <see cref="Sweep"/> indexes <see cref="Plan.Sweep"/>, and <see cref="Offset"/> is the first column in the window.
/// </summary>
sealed record Frame(
    Stage Stage, int Barcode = -1, int Attempt = -1, int Step = -1, bool Verdict = false,
    int Counted = 0, int Finished = 0, int Sweep = -1, int Offset = 0);

/// <summary>What is on screen: a tween from one frame to the next, T in 0..1.</summary>
sealed record View(Frame From, Frame To, double T);

/// <summary>One step of the timeline: tween to a frame over TweenMs, then hold it for HoldMs.</summary>
readonly record struct Cue(Frame To, int TweenMs, int HoldMs);

static class Timeline
{
    const int FastSteps = 60, FastMs = 80;
    /// <summary>Part 1 plays its first barcode at full length and the rest this much faster.</summary>
    const double LaterPace = 0.7;

    public static IReadOnlyList<Cue> Build(Plan plan)
    {
        var cues = new List<Cue>();
        int counted = 0, finished = 0, lastBarcode = -1;
        Frame last = plan.Start;

        for (int a = 0; a < plan.Attempts.Count; a++)
        {
            Attempt attempt = plan.Attempts[a];
            bool finale = plan.Part2 && a == plan.Attempts.Count - 1;
            if (finale)
                Sweep();

            double pace = plan.Part2 || attempt.Barcode == 0 ? 1 : LaterPace;
            int Ms(int ms) => (int)(ms * pace);
            Frame At(Stage stage, int step, bool verdict = false) =>
                new(stage, attempt.Barcode, a, step, verdict, counted, finished);

            if (attempt.Barcode != lastBarcode)
            {
                Add(At(Stage.Cut, -2), Ms(450), Ms(350));
                lastBarcode = attempt.Barcode;
            }

            Add(At(Stage.Cut, -1), Ms(450), Ms(200));
            for (int s = 0; s < attempt.Steps.Length; s++)
                Add(At(Stage.And, s), Ms(200), Ms(60));

            if (attempt.Fits)
            {
                counted += attempt.K;
                finished++;
            }
            Add(At(Stage.Check, attempt.Steps.Length - 1, verdict: true), Ms(300), Ms(attempt.Fits ? 900 : 450));
        }

        if (plan.Part2)
        {
            // Pan the window across the winning loop; the total keeps the last view.
            foreach (int offset in plan.Offsets.Skip(1))
                Add(last with { Stage = Stage.Fit, Offset = offset }, 650, 300);
            Add(last with { Stage = Stage.Total }, 600, 900);
            Add(last with { Stage = Stage.Done }, 300, 0);
            return cues;
        }

        FastForward();
        Add(new Frame(Stage.Total, Counted: plan.Total, Finished: plan.N), 600, 900);
        Add(new Frame(Stage.Done, Counted: plan.Total, Finished: plan.N), 300, 0);
        return cues;

        void Add(Frame to, int tweenMs, int holdMs)
        {
            cues.Add(new Cue(to, tweenMs, holdMs));
            last = to;
        }

        // Part 2: one failed length per cue, the stack gone, the first column to fail marked.
        void Sweep()
        {
            int ms = plan.Small ? 220 : 90;
            for (int i = 0; i < plan.Sweep.Count; i++)
                Add(new Frame(Stage.Sweep, 0, Sweep: i), ms, i == plan.Sweep.Count - 1 ? 400 : 0);
        }

        // Part 1: the remaining barcodes in batches, each showing its last barcode already solved.
        void FastForward()
        {
            int rest = plan.N - plan.Detailed;
            int steps = Math.Min(FastSteps, rest);
            for (int step = 1; step <= steps; step++)
            {
                int end = plan.Detailed + (int)Math.Ceiling(rest * (double)step / steps);
                Add(new Frame(Stage.Fast, end - 1, Counted: plan.Prefix[end], Finished: end), FastMs, 0);
            }
        }
    }
}
