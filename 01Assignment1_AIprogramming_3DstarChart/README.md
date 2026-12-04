# Assignment 1 — 3D Star Chart

## Overview

This folder contains the Feature 1 and Feature 2 implementation for the 2026
Advanced Software Engineering 3D Star Chart assignment. Feature 1 is the data
layer: it reads the tutor-supplied real-star CSV, stores each record in a typed
model, and generates readable catalogue names for stars that have no proper name.
Feature 2 adds a WPF visualiser that draws those stars in 3D.

The implementation is a .NET 10 console application, a .NET 10 WPF application,
and an MSTest test project. The catalogue and its tests stay free of UI code;
WPF and HelixToolkit are referenced only by the visualiser project.

## Feature 1 requirements and where they are met

| Requirement | Implementation |
| --- | --- |
| Read real local star data (at least 2,000 stars) into a suitable class (`Star.cs`). | `ASEStarChart2026/Models/StarCollection.cs` loads `ASEStarChart2026/Data/bigstarchart.csv`. The tutor file has 2,000 data rows, and each valid row becomes an immutable-style `ASEStarChart2026/Models/Star.cs` object. |
| Generate catalogue names for stars without proper names. | `ASEStarChart2026/Services/StarNameBuilder.cs` builds a catalogue name for every star using the precedence Bayer → Flamsteed → Gliese → HD → HIP → BF → `HYG <id>`. It expands Bayer Greek abbreviations and translates all 88 three-letter constellation codes to Latin genitives. |
| Create `StarCollection.cs` to read and hold all stars. | `ASEStarChart2026/Models/StarCollection.cs` reads the header by column name, parses quoted CSV fields, stores the stars, counts skipped rows, and provides `FindById`, `Search`, and named/unnamed filters. |
| Several documented commits, a full AI log, an explanation, and a PR. | The source and tests are organised for review. Git history, the AI interaction log, the written explanation, and the pull request are project evidence handled outside this README; this document does not claim that those artefacts already exist. |

## How to run and test

Run these commands from the repository root. .NET 10 is required.

```powershell
# Build both the console application and the test project.
dotnet build .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release

# Run the MSTest suite.
dotnet test .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release

# Run the console application.
dotnet run --project .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026\ASEStarChart2026.csproj --configuration Release

# Run the WPF visualiser (Windows only).
dotnet run --project .\01Assignment1_AIprogramming_3DstarChart\ASEStarChartVisualiser\ASEStarChartVisualiser.csproj --configuration Release
```

The console app loads `Data/bigstarchart.csv` from its output directory, prints
the loaded/skipped/named counts, and shows example rows for Sol, Proxima
Centauri, and 61 Cygni. A missing, unreadable, or malformed catalogue produces a
clear error message and a non-zero exit code. The WPF app is described in the
Feature 2 section below.

## Class structure

| File | Responsibility |
| --- | --- |
| `ASEStarChart2026/Models/Star.cs` | One star: HYG id, proper and catalogue names, spectral class, constellation code, XYZ position and distance in light-years, and apparent magnitude. `DisplayName` prefers the proper name and falls back to the catalogue name. |
| `ASEStarChart2026/Models/StarCollection.cs` | Loads the CSV by header name, handles quoted fields and a UTF-8 BOM, converts parsecs to light-years, skips malformed rows, and exposes collection lookup/search operations. |
| `ASEStarChart2026/Services/StarNameBuilder.cs` | Pure naming rules: Bayer/Flamsteed/Gliese/HD/HIP/BF/HYG fallback, Greek-letter expansion, and the 88-entry constellation genitive map. Kept separate from parsing so it is easy to unit test. |
| `ASEStarChart2026/Services/StarLoader.cs` | Thin application entry point that delegates to `StarCollection.LoadFromCsv`. |
| `ASEStarChart2026/Program.cs` | Console demonstration: load the tutor CSV, print counts, and show the three requested example stars. |
| `ASEStarChart2026.Tests/StarCollectionTests.cs` | Tests for the real tutor data, header-based parsing, quoted fields, unit conversion, distance fallback, required/duplicate headers, search, and malformed rows. |
| `ASEStarChart2026.Tests/StarNameBuilderTests.cs` | Tests for Bayer, Flamsteed, Gliese, HD/HIP, precedence, constellation genitives, and the `HYG <id>` fallback. |

## Data source and licence

The CSV in `ASEStarChart2026/Data/bigstarchart.csv` is the unchanged
tutor-supplied copy of the HYG star catalogue.

- Source: HYG Database v4.1 by David Nash (astronexus),
  <https://github.com/astronexus/HYG-Database>
- Licence: Creative Commons Attribution-ShareAlike 4.0 International
  (CC BY-SA 4.0), <https://creativecommons.org/licenses/by-sa/4.0/>

The source columns are:
`id,hip,hd,hr,gl,bf,proper,ra,dec,dist,pmra,pmdec,rv,mag,absmag,spect,ci,x,y,z,vx,vy,vz,rarad,decrad,pmrarad,pmdecrad,bayer,flam,con,comp,comp_primary,base,lum,var,var_min,var_max`.

## Implementation notes

- **Runtime minimum.** `StarCollection.LoadFromCsv` and
  `StarLoader.LoadStars` accept an optional `minimumStarCount`. Zero disables
  the check for small fixtures; the console app passes `MinimumStars = 2_000`
  and fails with a clear message if fewer stars are loaded.
- **Header-based reading.** Required columns are `id`, `x`, `y`, and `z`.
  Optional columns may be reordered, missing, or blank; missing optional values
  become empty strings or safe numeric defaults.
- **Units.** The HYG `dist`, `x`, `y`, and `z` fields are parsecs. The model
  multiplies them by `StarCollection.LightYearsPerParsec` (3.26156) so all
  positions and distances are in light-years.
- **Distance fallback.** A missing, negative, or `100000`-parsec distance is
  replaced by `sqrt(x² + y² + z²)` calculated from the converted Cartesian
  position.
- **Naming.** Bayer values such as `Alp-Cen` become `Alpha Centauri`, `Alp-2`
  becomes `Alpha 2 Centauri`, and Flamsteed value `61` with `Cyg` becomes
  `61 Cygni`. Gliese values are already readable and are kept as supplied.
- **Robustness.** Quoted fields, doubled quotes, blank lines, and a UTF-8 BOM
  are supported. Invalid data rows are skipped and counted; a header problem or
  a file with no valid stars throws `FormatException`.

## Known limitations

- The CSV reader processes one physical line at a time, so a quoted field that
  contains an embedded line break is not supported. The supplied HYG file does
  not use embedded line breaks.
- Only the HYG fields needed by Feature 1 are modelled. Proper-motion,
  radial-velocity, luminosity, and multiplicity data are not exposed yet.
- `Star.Constellation` keeps the source three-letter code (for example `Cyg`);
  the Latin genitive is applied only when building a display name.
- If a star has a Bayer or Flamsteed value but no constellation, the builder
  degrades gracefully to the designation alone (for example `Alpha`).
- Names are limited to what the HYG columns provide. There is no cross-match
  against SIMBAD or other name databases.
- This feature is catalogue-only. It does not render or navigate a 3D scene.

## Feature 2 — 3D visualisation

### Overview

`ASEStarChartVisualiser` is a WPF application that draws the stars loaded by
Feature 1 as a navigable 3D star field. It also provides a catalogue list and a
read-only selected-star details panel. It is a separate project so the
catalogue, naming rules, and their tests stay free of WPF references. The
viewport, star-shaped billboards, camera, and labels come from HelixToolkit.Wpf.

### Feature 2 requirements and where they are met

| Requirement | Implementation |
| --- | --- |
| Render each star as a point or small shape. | `ASEStarChartVisualiser/Visualisation/StarPointCloudBuilder.cs` groups the visible stars by spectral class and creates one Helix `BillboardTextGroupVisual3D` per group. Each star is drawn as a five-point star glyph (`★`) instead of a square point. `StarTwinkleAnimator.cs` adds a gentle, optional size pulse. |
| Render stars with names. | `ASEStarChartVisualiser/MainWindow.xaml.cs` adds `BillboardTextVisual3D` labels for the stars returned by `ASEStarChart2026/Models/StarLabelSelector.cs`. All 88 proper-name stars are labelled by default; unnamed labels are optional and capped at 20. Labels always face the camera and have a dark translucent background for readability. |
| Render stars in spectral-class colour. | `ASEStarChart2026/Models/SpectralClassGroup.cs` parses the catalogue text (for example `G2V`, `M5Ve`, `DA`), and `ASEStarChartVisualiser/Visualisation/SpectralColourMapper.cs` maps the group to a colour: O blue, B blue-white, A white, F yellow-white, G yellow, K orange, M red, white dwarf light cyan, unknown white. |
| Filter stars without a proper name; the filter must be switchable. | The "Include stars without proper names" checkbox is checked when the window opens, so all 2,000 stars are visible. Clearing it re-renders only the 88 stars that have a proper name. The count text always shows visible versus total stars. |
| Zoom in/out, pan, and scan with the mouse and keyboard. | Helix gestures are configured as Ctrl + left drag to rotate, Shift + left drag to pan, and Alt + left drag or the mouse wheel to zoom. Keyboard navigation is implemented in `ASEStarChartVisualiser/Services/CameraNavigationService.cs`. |
| Several documented commits, full AI log, explanation, and PR. | The source is separated so each part can be reviewed and tested. Git history, the AI log, the written explanation, and the pull request are project evidence handled outside this README; this document does not claim that those artefacts already exist. |

Additional UI (beyond the minimum Feature 2 requirements):

- The left panel lists the visible catalogue stars with name, spectral class,
  and distance.
- The right panel shows the selected star's catalogue name, spectrum, distance,
  magnitude, position, and constellation.
- Selecting a catalogue row updates the details panel. It does not move the
  camera; fly-to/travel and the local-star navigation list belong to Feature 3.

### How to run and test

Run these commands from the repository root on Windows with the .NET 10 SDK.

```powershell
# Build the core library, the tests, and the WPF visualiser.
dotnet build .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release

# Run the MSTest suite.
dotnet test .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release

# Start the visualiser.
dotnet run --project .\01Assignment1_AIprogramming_3DstarChart\ASEStarChartVisualiser\ASEStarChartVisualiser.csproj --configuration Release
```

The visualiser copies `Data/bigstarchart.csv` into its output directory at build
time and loads it asynchronously when the window opens. A missing, unreadable,
malformed, or too-small catalogue is reported in the status line and in a message
box; the window stays open instead of crashing.

### Feature 2 files

| File | Responsibility |
| --- | --- |
| `ASEStarChart2026/Models/SpectralClassGroup.cs` | The `SpectralClassGroup` enum and the pure `SpectralClassParser.Parse` method. Trims the text, ignores case, maps O/B/A/F/G/K/M, maps a leading `D` to `WhiteDwarf`, and returns `Unknown` for blank or unrecognised input. |
| `ASEStarChart2026/Models/StarLabelSelector.cs` | Pure label policy. Returns no labels when labels are switched off, includes every named star, and includes at most `maxUnnamedLabels` unnamed stars ordered by `DistanceLy` then `Id`. Removes duplicate HYG ids and returns a deterministic list. |
| `ASEStarChartVisualiser/ASEStarChartVisualiser.csproj` | WPF project targeting `net10.0-windows`, with a project reference to the core library, a `HelixToolkit.Wpf` 3.1.2 reference, and a content link to the tutor CSV. |
| `ASEStarChartVisualiser/MainWindow.xaml` | Three-column layout: catalogue list and display options, the `HelixViewport3D`, and selected-star details/legend/navigation. |
| `ASEStarChartVisualiser/MainWindow.xaml.cs` | Loads the catalogue asynchronously, applies display filters, builds the star field, manages catalogue selection, updates the details panel, animates reset/zoom, handles keyboard events, and reports catalogue errors. |
| `ASEStarChartVisualiser/Visualisation/SpectralColourMapper.cs` | Single source of truth for spectral colours. Used by the star billboard builder and by `CreateLegendItems()` to generate the legend rows and swatch brushes; the XAML legend contains no hard-coded colours. |
| `ASEStarChartVisualiser/Visualisation/SpectralLegendItem.cs` | Immutable legend row model holding the display `Label` and the frozen `Swatch` brush bound by the legend's `DataTemplate`. |
| `ASEStarChartVisualiser/Visualisation/StarPointCloudBuilder.cs` | Converts stars into grouped `BillboardTextGroupVisual3D` star-sprite groups, one per spectral colour. |
| `ASEStarChartVisualiser/Visualisation/StarTwinkleAnimator.cs` | Applies or removes the gentle font-size pulse that makes the star groups twinkle. |
| `ASEStarChartVisualiser/Services/CameraNavigationService.cs` | Camera maths for keyboard navigation: pan, rotate, and zoom, with named constants for each step size. |

### Controls

| Input | Action |
| --- | --- |
| Ctrl + left drag | Rotate / scan the view. |
| Shift + left drag | Pan. |
| Alt + left drag | Zoom. |
| Mouse wheel | Smoothly zoom in and out. |
| Arrow keys | Rotate / scan left, right, up, and down. |
| W / S | Move the camera forward or back along the view direction. |
| A / D | Pan left or right. |
| Q / E | Pan up or down. |
| + / − | Smoothly zoom in or out. |
| Home | Fit the whole star field in the viewport (same as "Reset view"). |
| Twinkle stars checkbox | Turn the gentle star-size pulse and sparkle overlay on or off. |
| Label unnamed stars checkbox | Show up to 20 nearest unnamed-star labels in addition to the named stars. |
| Select a catalogue row | Show that star's details. Does not move the camera. |

Keyboard shortcuts are ignored while a `TextBox` or `PasswordBox` has focus.
Feature 2 contains no text input, but this guard keeps the handler safe if a
later feature adds one.

### Feature 2 design notes

- **Testable core.** Spectral parsing and label selection live in the core
  project and have dedicated MSTest classes. The visualiser contains only WPF
  and Helix code, so `dotnet test` does not need a display.
- **Grouped rendering.** One `BillboardTextGroupVisual3D` per spectral colour
  keeps the visual tree small. With 2,000 stars there are at most nine star
  groups, and each group uses a five-point star glyph that always faces the
  camera.
- **Gentle twinkle.** `StarTwinkleAnimator` animates the font size of each base
  group between 12 and 15.5 and pulses a larger four-point sparkle overlay on
  every seventh star. This is deliberately subtle and can be switched off with
  the "Twinkle stars" checkbox.
- **Label policy.** All 88 named stars are labelled by default. Unnamed labels
  are opt-in and capped at 20, taken nearest-first, which keeps the initial view
  clean without covering the whole chart in text.
- **Deterministic filters.** Label selection sorts by distance and then by HYG
  id, so the same catalogue always produces the same labels.
- **Generated legend.** `SpectralColourMapper.CreateLegendItems()` builds the
  legend rows from the same colour constants used for the star groups, so a
  colour change updates the key and the chart together. The XAML legend has no
  hard-coded colour values.
- **Smooth camera.** The fitted home camera is captured after the first load.
  Reset View animates position, look direction, up vector, and field of view back
  to that home view over 650 ms. The mouse wheel uses Helix's native
  inertia-based zoom with the default Helix sensitivity, matching the reference
  project's smoother behaviour. Keyboard `+`/`−` zoom accumulates into a
  continuous target and eases toward it on a 16 ms timer, so rapid key zooming
  does not restart a short animation on every press.
- **Read-only star information.** The catalogue list feeds a selected-star
  details panel. It deliberately does not fly the camera or provide a nearest-star
  navigation list, because those interactions belong to Feature 3.
- **Named constants.** Star glyph size, label height and offset, keyboard step
  sizes, zoom factors, and the unnamed-label limit are named constants rather
  than numbers buried in methods.

### Feature 2 limitations

- The feature is deliberately limited to rendering, camera navigation, and
  read-only star information. There is no 3D click-picking, click-to-travel,
  initial fly-to animation, dust animation, search, tour planner, Pilot Mode,
  distance/bearing/path telemetry, or Stellar Motion Explorer; those belong to
  later features.
- Star glyph size is fixed at 13 and does not vary with magnitude, distance, or
  zoom level, so very distant stars are as easy to see as nearby ones.
- The base star groups pulse together, while the smaller sparkle overlay
  contains every seventh star. This keeps the effect cheap, but the twinkle is
  not fully independent per star.
- Labels are all light cyan and may overlap in dense regions. There is no
  collision avoidance or label fade-out.
- Positions are the catalogue's static XYZ values. Proper motion is not applied,
  so the chart is a snapshot rather than a simulation.
- The unnamed-star label limit is fixed at 20. It is not a user-facing setting.
- The app has no automated UI tests. Camera movement and rendering are described
  above as a manual checklist; the spectral parsing and label-selection rules
  are covered by unit tests because they live in the core project.
- The WPF project targets `net10.0-windows` and therefore builds and runs only
  on Windows.
