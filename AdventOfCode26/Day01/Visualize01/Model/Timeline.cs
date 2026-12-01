namespace AdventOfCode26.Day01.Visualizer;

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

/// <summary>One step of the timeline: tween to a frame over TweenMs, then hold it for HoldMs.</summary>
readonly record struct Cue(Frame To, int TweenMs, int HoldMs);

static class Timeline
{
    const int GroupMs = 7000;

    public static IReadOnlyList<Cue> Build(Plan plan)
    {
        var cues = new List<Cue>();
        int tick = GroupMs / (plan.GroupSteps + 1);
        for (int step = 1; step <= plan.GroupSteps + 1; step++)
            cues.Add(new(new Frame(Stage.Group, step), tick, 0));
        cues.Add(new(new Frame(Stage.Chart), 900, 900));
        cues.Add(new(new Frame(Stage.Sort), 1300, 900));
        cues.Add(new(new Frame(Stage.Pick), 1500, 150));          // camera zooms in
        cues.Add(new(new Frame(Stage.Pick, Sub: 1), 500, 1800));  // labels, highlight, tie markers
        cues.Add(new(new Frame(Stage.Multiply), 900, 250));       // chips fly into the equation
        cues.Add(new(new Frame(Stage.Multiply, Sub: 1), 1500, 0)); // result counts up
        cues.Add(new(new Frame(Stage.Done, Sub: 1), 300, 0));
        return cues;
    }
}
