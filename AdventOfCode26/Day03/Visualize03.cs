#!/usr/bin/env dotnet
#:package Microsoft.UI.Reactor@0.1.0-preview.18
#:project ../AdventOfCode26.csproj
#:property OutputType=WinExe
#:property TargetFramework=net11.0-windows10.0.22621.0
#:property UseWinUI=true
#:include Visualize03/**/*.cs

// Animated walkthrough of Day 03: counting squares whose four corners are trees.
//   For every tree that anchors a square (its top-left corner), light it up, then fade each of its
//   squares in and out, one at a time, adding one to the counter. Part 1 squares are grid-aligned;
//   part 2 squares may be rotated. The exercise shows the first squares slowly, then speeds up, and slows
//   down again for the tree that anchors the most squares.
// Run from the repo root (or use Visualize03.cmd):
//   dotnet run AdventOfCode26/Day03/Visualize03.cs -a x64 -p:WindowsAppSDKSelfContained=true
//
// The app lives in Visualize03/:
//   Model/       what to show: the input combos, the precomputed Plan, the Stage/Frame/View timeline types
//   Engine/      how it moves: Item and its tween, Camera, the Director that plays the timeline
//   Scene/       what is drawn on each frame, one file per layer (forest, squares, counter)
//   Components/  the Reactor UI: App (root, owns state) and the components it renders
//
// Motion is tweened in code, frame by frame, instead of with Reactor's animation modifiers:
// in 0.1.0-preview.18, .Animate() throws on elements that also use .Translation(), and WinUI's
// TranslationTransition breaks Reactor's element pool on unmount. Both are fixed upstream but not on NuGet yet.

// The input files are copied next to the build output; Solution01 reads them by bare name.
Directory.SetCurrentDirectory(AppContext.BaseDirectory);

ReactorApp.Run<App>("Day 03 · visualizer", width: 1110, height: 880);
