#!/usr/bin/env dotnet
#:package Microsoft.UI.Reactor@0.1.0-preview.18
#:project ../AdventOfCode26.csproj
#:property OutputType=WinExe
#:property TargetFramework=net11.0-windows10.0.22621.0
#:property UseWinUI=true
#:include Visualize04/**/*.cs

// Animated walkthrough of Day 04: the fewest printer instructions that reproduce a damaged barcode.
//   For each length k, the barcode is cut into rows of k and the rows are ANDed column by column: each column
//   keeps only the colours every row allows ('?' allows all six). A column left with none rules k out; the
//   first k where every column keeps a colour is the answer. Part 1 plays the first barcodes in full, then
//   fast-forwards through the rest, filling a histogram. Part 2 plays the first lengths of the one long barcode,
//   sweeps through the failing ones, then pans across the winning loop.
// Run from the repo root (or use Visualize04.cmd):
//   dotnet run AdventOfCode26/Day04/Visualize04.cs -a x64 -p:WindowsAppSDKSelfContained=true
//
// The app lives in Visualize04/:
//   Model/       what to show: the input combos, the precomputed Plan, the Stage/Frame/View timeline types
//   Engine/      how it moves: Item and its tween, Camera, the Director that plays the timeline
//   Scene/       what is drawn on each frame, one file per layer (tape and stack, strips, side panel)
//   Components/  the Reactor UI: App (root, owns state) and the components it renders
//
// Motion is tweened in code, frame by frame, instead of with Reactor's animation modifiers:
// in 0.1.0-preview.18, .Animate() throws on elements that also use .Translation(), and WinUI's
// TranslationTransition breaks Reactor's element pool on unmount. Both are fixed upstream but not on NuGet yet.

// The input files are copied next to the build output; Solution02 reads them by bare name.
Directory.SetCurrentDirectory(AppContext.BaseDirectory);

ReactorApp.Run<App>("Day 04 · visualizer", width: 1110, height: 880);
