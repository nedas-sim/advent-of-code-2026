# Microsoft.UI.Reactor 0.1.0-preview.18

Facts verified against the package the visualizers use. When the `#:package` version changes, re-check every item here against the new tag's API index and `CHANGELOG.md`.

## API signatures

The source of truth is the API index at the package's tag:

`https://raw.githubusercontent.com/microsoft/microsoft-ui-reactor/v0.1.0-preview.18/skills/reactor.api.txt`

Download it to a temp file and grep it. It lists every factory, modifier, hook and public type, one per line.

- The package's own `Reactor.xml` docs are incomplete: `Scale`, `CenterPoint`, `Canvas` and `Border` are missing from it but exist.
- The repo's `main` branch and its docs site run ahead of the package: `TransformOrigin`, for example, is documented there but absent from preview.18.

## Namespaces

- `Component`, `Element`, `TextBlockElement`: `Microsoft.UI.Reactor.Core`.
- `ReactorApp.Run<TRoot>(title, width, height)`: `Microsoft.UI.Reactor`.
- Factories (`VStack`, `Border`, `Canvas`, `TextBlock`, ...): `using static Microsoft.UI.Reactor.Factories;`.

A class member named like a factory (`Canvas`, `Border`) hides the static import inside that class, and a method named like a type (`Stage`) hides the type. Name scene helpers distinctly: `SceneCanvas`.

## Motion: tween in code

Move things by recomputing `.Canvas(x, y)`, `.Size(w, h)` and `.Opacity(o)` every frame, as `Visualize01.cs` does. Reactor's animation modifiers crash in preview.18:

- `.Animate(curve)` on an element that also has `.Translation(...)` throws on mount: `ArgumentException ... The specified property was not found or cannot be animated. Context: Translation`. Restricting `AnimateProperty` does not help; preview.18 animates every property regardless.
- An element with WinUI's `.TranslationTransition(...)` throws when it unmounts: `UnauthorizedAccessException ... GetElementVisual ... TranslationTransition property in use` from `ElementPool.CleanElement`. Adding `.Transition(...)` to such an element throws the same on mount.
- `.LayoutAnimation()` moves offsets linearly only, and its size animation does not redraw a `Border`'s background, so bars cannot grow with it.

Both crashes are fixed on `main` (see its `CHANGELOG.md`, "Unreleased"); recheck after a package bump before reaching for these modifiers again.

## Analyzers that fail the build

`Directory.Build.props` sets `TreatWarningsAsErrors`, so these break the build:

- `REACTOR_THEME_001`: a colour string literal in a modifier. Reference `const string` fields (a `Palette` class) instead.
- `REACTOR_A11Y_001`: a `Button` whose content is an element. Add `.AutomationName("...")`.
- `CS0618` on `.Disabled(...)`: use `.IsEnabled(...)`.
- `REACTOR_DSL_001`: elements produced by `Select(...)` without `.WithKey(...)`.

## Threading

`UseState` setters marshal to the UI thread themselves, so a `Task.Run` loop can call them directly (`Director` does). `UseEffect` bodies and cleanups run on the UI thread.

## Clipping

`.Set(c => c.Clip = new RectangleGeometry { Rect = new Windows.Foundation.Rect(0, 0, w, h) })` on the scene `Canvas` keeps zoomed content inside the scene.
