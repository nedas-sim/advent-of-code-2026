namespace AdventOfCode26.Day01.Visualizer;

sealed record HeaderProps(Plan Plan, Frame Frame, bool Paused, Action OnBack, Action OnPause, Action OnReplay);

/// <summary>Back, title, stage progress and playback controls.</summary>
sealed class Header : Component<HeaderProps>
{
    public override Element Render()
    {
        var (plan, frame, paused, onBack, onPause, onReplay) = Props;
        bool done = frame.Stage == Stage.Done;

        return HStack(12,
            Button("← Back", onBack),
            SubHeading(plan.Combo.Title).VAlign(VerticalAlignment.Center),
            Component<StagePills, StagePillsProps>(new(frame.Stage)).VAlign(VerticalAlignment.Center),
            // tools/Probe-Visualizer.ps1 detects the end of a run by this button turning disabled.
            Button(paused ? "Resume" : "Pause", onPause).IsEnabled(!done),
            Button("Replay", onReplay)
        );
    }
}
