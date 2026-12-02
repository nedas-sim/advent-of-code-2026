namespace AdventOfCode26.Day02.Visualizer;

enum Stage { Count, Choose, Walk, Total, Compare, Done }

/// <summary>
/// A resting point of the animation. <see cref="Leg"/> counts finished legs; <see cref="Hop"/> counts the
/// waypoints passed so far on leg <see cref="Leg"/>. Sub 1 shows a choice (or the counted bars), Sub 2 walks it.
/// <see cref="Fast"/> marks fast-forward frames, which jump whole batches of legs.
/// </summary>
sealed record Frame(Stage Stage, int Leg = 0, int Hop = 0, int Sub = 0, bool Fast = false);

/// <summary>What is on screen: a tween from one frame to the next, T in 0..1.</summary>
sealed record View(Frame From, Frame To, double T);

/// <summary>One step of the timeline: tween to a frame over TweenMs, then hold it for HoldMs.</summary>
readonly record struct Cue(Frame To, int TweenMs, int HoldMs);

static class Timeline
{
    const int FastSteps = 40, FastMs = 110;

    public static IReadOnlyList<Cue> Build(Plan plan)
    {
        var cues = new List<Cue>();
        bool test = plan.Detailed == plan.N;

        if (plan.Part2)
            cues.Add(new(new Frame(Stage.Count, Sub: 1), 1200, 900));

        // Detailed moves: part 2 first shows the choice, then both parts hop waypoint by waypoint.
        Stage moving = plan.Part2 ? Stage.Choose : Stage.Walk;
        for (int leg = 0; leg < plan.Detailed; leg++)
        {
            int hopMs = test ? 170 : Math.Max(45, 130 - leg * 9);
            if (plan.Part2)
                cues.Add(new(new Frame(Stage.Choose, leg, Sub: 1), 300, test || leg < 3 ? 800 : 200));
            for (int hop = 1; hop <= plan.Legs[leg].Distance; hop++)
                cues.Add(new(new Frame(moving, leg, hop, Sub: 2), hopMs, 0));
            cues.Add(new(new Frame(moving, leg + 1), 120, test ? 150 : 40));
        }

        // Fast-forward the rest in batches.
        int rest = plan.N - plan.Detailed;
        int steps = Math.Min(FastSteps, rest);
        for (int step = 1; step <= steps; step++)
        {
            int leg = plan.Detailed + (int)Math.Ceiling(rest * (double)step / steps);
            cues.Add(new(new Frame(Stage.Walk, leg, Fast: true), FastMs, 0));
        }

        cues.Add(new(new Frame(Stage.Total, plan.N), 600, 900));
        if (plan.Part2)
            cues.Add(new(new Frame(Stage.Compare, plan.N), 1400, 1200));
        cues.Add(new(new Frame(Stage.Done, plan.N), 300, 0));
        return cues;
    }
}
