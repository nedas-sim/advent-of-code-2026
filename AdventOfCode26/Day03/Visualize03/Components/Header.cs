namespace AdventOfCode26.Day03.Visualizer;

sealed record HeaderProps(
    Plan Plan, Frame Frame, bool Paused, double Speed,
    Action OnBack, Action OnPause, Action OnReplay, Action OnSkip, Action<double> OnSpeed);

/// <summary>Back, title and stage progress on top; playback controls and speed below.</summary>
sealed class Header : Component<HeaderProps>
{
    public override Element Render()
    {
        var (plan, frame, paused, speed, onBack, onPause, onReplay, onSkip, onSpeed) = Props;
        bool done = frame.Stage == Stage.Done;

        return VStack(8,
            HStack(12,
                Button("← Back", onBack),
                SubHeading(plan.Combo.Title).VAlign(VerticalAlignment.Center),
                Component<StagePills, StagePillsProps>(new(plan.Stages, frame.Stage)).VAlign(VerticalAlignment.Center)
            ),
            HStack(12,
                // tools/Probe-Visualizer.ps1 detects the end of a run by this button turning disabled.
                Button(paused ? "Resume" : "Pause", onPause).IsEnabled(!done),
                Button("Replay", onReplay),
                Button("Skip to end", onSkip).IsEnabled(!done),
                TextBlock($"Speed {speed:0.##}×").Foreground(Palette.Dim).VAlign(VerticalAlignment.Center),
                Slider(speed, 0.25, 4, onSpeed)
                    .StepFrequency(0.25)
                    .Set(s => s.Width = 180)
                    .VAlign(VerticalAlignment.Center)
            )
        );
    }
}
