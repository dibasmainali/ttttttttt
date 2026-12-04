# AI Programming Log — Component 1: Star Catalogue and 3D Visualiser

## 1. Provenance and Purpose

This log records my interactions with an AI assistant during the implementation of
Component 1 of my 3D Star Chart project.

I provided the implementation instructions and requirements to an AI assistant.
The Implementation AI then implemented the requested features, created the source
code and tests, and returned reports explaining its work.

This document records:

- The actual prompts I gave to the Implementation AI.
- The Implementation AI's responses and implementation reports.
- The files created or modified.
- The build and automated test results.
- My review of the implementation.
- Problems I identified and the additional instructions I gave to correct them.
- The final verification results and remaining limitations.

### Roles used in this log

1. **Me (Developer/Student):** I provided the task instructions, explained the
   assignment requirements, reviewed the AI-generated implementation, and
   requested corrections when necessary.
2. **Implementation AI:** The AI assistant that received my prompts, implemented
   the requested changes, ran the requested commands, and returned implementation
   reports.

The prompts and implementation reports below are reproduced from the interaction
supplied for this log. The review sections record my review of the implementation
and the results reported by the AI.

**Project:** 3D Star Chart
**Component:** Component 1 — Star Catalogue and 3D Visualiser
**Language:** C#
**Framework:** .NET 10
**Test framework:** MSTest 4.2.3

**Branches:**

- `feature1-create-star-chart`
- `feature2-visualising-star-chart`

---

# 2. Feature 1 — Star Catalogue

## Feature 1.1: Star Catalogue Implementation

**Task:** Implement Feature 1 by loading the tutor-provided star catalogue,
creating the star model, generating catalogue names, and providing automated
tests and documentation.

**Branch:** `feature1-create-star-chart`.

### 2.1 My Prompt to the Implementation AI

```text
You are the Implementation AI for a C#/.NET Feature 1 task in an assessed university project.

WORKSPACE ROOT:
C:\Users\DELL\Downloads\3DstarChart-master

CANONICAL REPOSITORY (work ONLY here):
C:\Users\DELL\Downloads\3DstarChart-master\2026aseassignment-aseportfolio-dibasmainali

The branch `feature1-create-star-chart` is already checked out.

REFERENCE MATERIAL (read these first, but do not copy blindly):
- Draft implementation: C:\Users\DELL\Downloads\3DstarChart-master\project\2026aseassignment-aseportfolio-dibasmainali\01Assignment1_AIprogramming_3DstarChart
- Tutor CSV: C:\Users\DELL\Downloads\3DstarChart-master\3DstarChart-master\3DstarChart\bigstarchart.csv
- Assignment brief: C:\Users\DELL\Downloads\3DstarChart-master\2026ASEAssignment (2).pdf (Feature 1, page 7). The Feature 1 requirements are:
  1. Read real local star data (at least 2,000 stars) into a suitable class (`Star.cs`).
  2. Generate catalogue names for stars without proper names.
  3. Create `StarCollection.cs` to read and hold all stars.
  4. Several documented commits, full AI log, explanation, PR (the developer handles Git; you only build files).
- HYG CSV columns: id,hip,hd,hr,gl,bf,proper,ra,dec,dist,pmra,pmdec,rv,mag,absmag,spect,ci,x,y,z,vx,vy,vz,rarad,decrad,pmrarad,pmdecrad,bayer,flam,con,comp,comp_primary,base,lum,var,var_min,var_max

CREATE THIS STRUCTURE under the canonical repository:
01Assignment1_AIprogramming_3DstarChart/
  ASEStarChart2026.slnx
  README.md
  ASEStarChart2026/
    ASEStarChart2026.csproj
    Program.cs
    Data/
      bigstarchart.csv        (copy the tutor file unchanged)
    Models/
      Star.cs
      StarCollection.cs
    Services/
      StarLoader.cs
      StarNameBuilder.cs
  ASEStarChart2026.Tests/
    ASEStarChart2026.Tests.csproj
    MSTestSettings.cs
    StarCollectionTests.cs
    StarNameBuilderTests.cs

IMPLEMENTATION REQUIREMENTS:

1. `Star.cs`
- Immutable-style class with `init` properties.
- Properties: int Id; string ProperName; string CatalogueName; string SpectralClass; string Constellation; double X, Y, Z (light-years); double DistanceLy; double Magnitude.
- `HasProperName` => !string.IsNullOrWhiteSpace(ProperName).
- `DisplayName` => HasProperName ? ProperName : CatalogueName.
- Public XML documentation and beginner-friendly comments explaining units and purpose.

2. `StarCollection.cs`
- `public sealed class StarCollection : IEnumerable<Star>`.
- `public static StarCollection LoadFromCsv(string filePath)`.
- `IReadOnlyList<Star> Stars`, `int Count`, `int SkippedRows`.
- `FindById(int id)`, `Search(string query)`, `GetStarsWithProperNames()`, `GetStarsWithoutProperNames()`, `GetEnumerator`.
- Read the header by name, not position. Support reordered columns.
- Support quoted CSV fields, doubled quotes, UTF-8 BOM, blank lines, invariant culture.
- Validate required columns `id`, `x`, `y`, `z`; duplicate headers must throw `FormatException`.
- Skip malformed rows and increment `SkippedRows`; if no valid stars, throw `FormatException`.
- Convert `dist`, `x`, `y`, `z` from parsecs to light-years using 3.26156.
- If `dist` is missing/negative/>=100000, fall back to Cartesian distance `sqrt(x²+y²+z²)`.
- Parse `proper`, `spect`, `con`, `mag` safely.
- Use `StarNameBuilder` to build `CatalogueName`.
- Public XML documentation and clear comments.

3. `StarNameBuilder.cs`
- Public sealed class with a method that builds a catalogue name from the CSV row fields and constellation code.
- Precedence: Bayer designation -> Flamsteed -> Gliese -> HD -> HIP -> BF -> `HYG <id>`.
- Translate 3-letter constellation codes to Latin genitives (e.g. Cyg -> Cygni, Cen -> Centauri). Include the full 88-constellation map.
- Translate Bayer Greek abbreviations (Alp, Bet, Gam, ... Ome) to full names. Handle Bayer values like `Alp-2` and `Alp-Cen`.
- Flamsteed example: `61` + `Cyg` -> `61 Cygni`.
- Gliese values are already readable (e.g. `Gl 551`); keep them.
- If no constellation is available, degrade gracefully.
- Keep the naming logic separate from file parsing so it is unit-testable.
- Public XML documentation and clear comments.

4. `StarLoader.cs`
- Simple service: `public StarCollection LoadStars(string filePath) => StarCollection.LoadFromCsv(filePath);`
- XML documentation.

5. `Program.cs`
- Console app: load `Data/bigstarchart.csv` from `AppContext.BaseDirectory`.
- Print: loaded count, skipped rows, named count.
- Print examples for `Sol`, `Proxima Centauri`, and `61 Cygni` (display name, catalogue name, distance, spectral class).
- Handle IOException/UnauthorizedAccessException/FormatException with clear error messages and non-zero exit code.
- Keep it simple and commented.

6. Project files
- `ASEStarChart2026.csproj`: net10.0, OutputType Exe, Nullable enable, ImplicitUsings enable; copy `Data\bigstarchart.csv` to output with PreserveNewest.
- `ASEStarChart2026.Tests.csproj`: net10.0, Nullable enable, ImplicitUsings enable; MSTest 4.2.3; ProjectReference to the main project; link/copy the CSV to test output; `MSTestSettings.cs` with `[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]`.
- `ASEStarChart2026.slnx`: include both projects.
- Add a `.gitignore`? The repository already has one at root; do not duplicate unless needed.

7. Tests — at least 10 meaningful MSTest tests:
- Tutor CSV loads exactly 2,000 stars; 88 named and 1,912 unnamed.
- Sol has proper name Sol and Id 0.
- Proxima Centauri distance is ~4.2 ly.
- HYG id 103879 has no proper name and catalogue name `61 Cygni`.
- Header-based parsing works with reordered columns.
- Quoted names with commas/escaped quotes parse correctly.
- Parsec-to-light-year conversion is correct.
- `dist=100000` falls back to Cartesian distance.
- Bayer designation `Alp-Cen`/`Alp-2` translates correctly.
- Flamsteed designation translates correctly.
- Missing required column throws `FormatException` with a helpful message.
- Duplicate header throws `FormatException`.
- Search matches name/id/spectral class/constellation.
- `StarNameBuilder` fallback to `HYG <id>`.
Use XML comments on test classes/methods and beginner-friendly comments on non-obvious asserts.

8. `README.md` for the assignment folder
- Overview of Feature 1.
- Exact Feature 1 requirement mapping.
- How to run and test (dotnet commands).
- Class structure table with responsibilities.
- Data source and licence (HYG v4.1, CC BY-SA 4.0).
- Known limitations.
- Do not invent AI claims or test results; the developer will add AI evidence later.

QUALITY RULES:
- Clean, modular, maintainable code.
- XML documentation on public types/members.
- Beginner-friendly comments explaining WHAT, WHY, inputs/outputs, and connections.
- No magic numbers; use named constants.
- No duplicated parsing/naming logic.
- Nullable enabled; avoid warnings.
- Do not modify the root README, AI logs, explanation, or any file outside the canonical repository.
- Do not create WPF/visualiser files; Feature 1 is catalogue only.
- Do not commit or push.

VERIFICATION (required):
Run from the canonical repository:
  dotnet build .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release
  dotnet test .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release
If a command fails, fix the code and rerun until it passes. Do not claim success without the actual command output.

FINAL REPORT (required):
Return a structured report with:
1. Files created/modified.
2. Key implementation decisions.
3. Test/build commands and exact results (pass/fail counts).
4. Any limitations or assumptions.
5. A concise final response that the developer can record in the AI log.
Do not include AI co-author text or suggest Git commands that commit/push.
```

### 2.2 Implementation AI Response

The Implementation AI created the Feature 1 project, model, loader, naming
service, console demo, README, solution, and tests.

**Key reported decisions:**

- `Star` is immutable-style with `init` properties; positions and distance are
  stored in light-years.
- `StarCollection.LoadFromCsv` reads columns by header name, so column order is
  irrelevant.
- CSV parsing supports quoted fields, doubled quotes, UTF-8 BOM, blank lines,
  invariant-culture numbers, and malformed-row counting.
- Required columns are `id`, `x`, `y`, `z`; duplicate or missing headers throw
  `FormatException`.
- Parsec-to-light-year conversion uses `StarCollection.LightYearsPerParsec =
  3.26156`.
- Missing, negative, or `>= 100000` parsec distances fall back to
  `sqrt(x² + y² + z²)`.
- `StarNameBuilder` is isolated from parsing and follows Bayer → Flamsteed →
  Gliese → HD → HIP → BF → `HYG <id>`.
- The builder contains all 88 constellation genitives, 24 Bayer Greek
  abbreviations, and supports `Alp-Cen`, `Alp-2`, and attached forms such as
  `Alp2`.
- The console app loads exactly 2,000 stars, skips 0 rows, finds 88 named stars,
  and prints Sol, Proxima Centauri, and 61 Cygni.
- The test project initially passed 26 tests with 0 warnings and 0 errors.

### 2.3 My Review and Verification

I reviewed the generated source files, tests, project configuration, README, and
the reported build/test output.

**Review findings:**

- The `Star` model uses `init` properties and correct display-name behaviour.
- `StarCollection` reads columns by header name rather than fixed positions.
- The CSV parser handles quoted fields, escaped quotes, blank lines, and BOM.
- Parsecs are converted to light-years correctly.
- `StarNameBuilder` separates catalogue naming from CSV parsing.
- Automated tests cover the catalogue and important parsing/naming cases.

**Problem identified during my review:**

The application did not enforce the “at least 2,000 stars” requirement at
runtime. Only the test suite checked the count, so the application could still
load a smaller catalogue.

### 2.4 My Correction Prompt

```text
Review found one real requirement gap in the Feature 1 implementation.

Assignment requirement: the application must read at least 2,000 real stars.
The current StarCollection.LoadFromCsv will happily load fewer than 2,000;
only the test asserts the count. Please add runtime validation.

1. Add an optional minimumStarCount parameter to StarCollection.LoadFromCsv.
2. Pass it through StarLoader.LoadStars.
3. Program.cs should pass MinimumStars = 2_000 and handle the exception.
4. Add a regression test for a one-star catalogue with a minimum of two.
5. Update the README.

Constraints: no commits, pushes, or history changes.
Verification: dotnet build and dotnet test in Release.
```

### 2.5 Implementation AI Response to the Correction

The Implementation AI added the configurable minimum-star check, the regression
test, the console exception handling, and the README note. It reported:

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)

Passed! - Failed: 0, Passed: 27, Skipped: 0, Total: 27
```

The console still loaded 2,000 stars, skipped 0 rows, found 88 named stars, and
printed Sol, Proxima Centauri, and 61 Cygni.

### 2.6 Feature 1 Final Verification

| Check | Result |
|---|---|
| Release build | Succeeded |
| Build warnings | 0 |
| Build errors | 0 |
| Automated tests | 27 passed |
| Failed tests | 0 |
| Skipped tests | 0 |
| Stars loaded | 2,000 |
| Rows skipped | 0 |
| Stars with proper names | 88 |

The tutor CSV SHA-256 matched:

```text
3CD17F94FBFED5BF0E7D48A92EBB2DD1DC41D1CEC7116518C27EBF1BDE5332F2
```

### 2.7 Feature 1 Class Structure

| File/Class | Responsibility |
|---|---|
| `Models/Star.cs` | Represents one HYG star and its display name. |
| `Models/StarCollection.cs` | Loads, stores, searches, and validates the catalogue. |
| `Services/StarLoader.cs` | Small loading entry point. |
| `Services/StarNameBuilder.cs` | Generates catalogue names from Bayer, Flamsteed, Gliese, HD, HIP, BF, or HYG id. |
| `Program.cs` | Console demonstration. |
| `ASEStarChart2026.Tests` | 27 tests for data, parsing, naming, units, and validation. |

### 2.8 Feature 1 Remaining Limitations

- CSV fields containing embedded line breaks are not supported.
- Only the fields needed for Component 1 are modelled; proper motion, radial
  velocity, luminosity, and multiplicity are not yet exposed.
- The `Constellation` property keeps the original three-letter code; Latin
  genitives are used only for generated names.
- The default minimum-star count is zero for small test fixtures; the console
  requires 2,000.

---

# 3. Feature 2 — 3D Visualisation

## Feature 2.1: WPF/Helix Visualiser

**Task:** Implement Feature 2: render the catalogue as a 3D star field with
names, spectral colours, a switchable unnamed-star filter, and mouse/keyboard
navigation.

**Branch:** `feature2-visualising-star-chart`.

### 3.1 My Prompt to the Implementation AI

```text
You are the Implementation AI for Feature 2 of a C#/.NET university project.

WORKSPACE ROOT:
C:\Users\DELL\Downloads\3DstarChart-master

CANONICAL REPOSITORY (work ONLY here):
C:\Users\DELL\Downloads\3DstarChart-master\2026aseassignment-aseportfolio-dibasmainali

The branch `feature2-visualising-star-chart` is already checked out from the
updated `main`.

STRICT RULES:
- Do NOT run git commit, push, merge, rebase, reset, or checkout main.
- Do NOT modify the main branch.
- Do NOT add AI co-author trailers or AI attribution.
- Do NOT modify AI logs; the developer handles those.

REFERENCE MATERIAL:
- Draft visualiser: C:\Users\DELL\Downloads\3DstarChart-master\project\2026aseassignment-aseportfolio-dibasmainali\01Assignment1_AIprogramming_3DstarChart\ASEStarChartVisualiser
- More complete WPF reference: C:\Users\DELL\Downloads\3DstarChart-master\dibas_project
- Existing Feature 1 core and README.

FEATURE 2 REQUIREMENTS:
1. Branch `feature2-visualising-star-chart`.
2. Render stars as a point or small shape.
3. Render stars with names.
4. Render stars in spectral-class colour, or otherwise differentiate them.
5. Filter stars without a proper name; the filter must be switchable.
6. Zoom in/out, pan and scan with mouse AND keyboard.
7. Several documented commits, full AI log, explanation, PR.
8. Demo will show the code and explain how the AI helped.

SCOPE — NO FEATURE 3/4:
- No initial fly-to animation.
- No dust animation.
- No local-star navigation list.
- No click-to-travel.
- No distance/bearing/path telemetry.
- No search, tour planner, Pilot Mode, or Stellar Motion Explorer.

CREATE:
- New WPF project `ASEStarChartVisualiser` targeting `net10.0-windows`.
- Reference the Feature 1 core project.
- HelixToolkit.Wpf 3.1.2.
- Copy `bigstarchart.csv` to output.
- Core spectral parser and label selector.
- WPF point/star rendering, labels, filter, legend, mouse and keyboard camera.
- Tests for spectral parsing and label selection.
- README section.

VERIFICATION:
  dotnet build .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release
  dotnet test .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release

No commit or push.
```

### 3.2 Implementation AI Response

The Implementation AI created:

- `ASEStarChart2026/Models/SpectralClassGroup.cs`
- `ASEStarChart2026/Models/StarLabelSelector.cs`
- `ASEStarChart2026.Tests/SpectralClassParserTests.cs`
- `ASEStarChart2026.Tests/StarLabelSelectorTests.cs`
- `ASEStarChartVisualiser/` WPF project
- `Visualisation/SpectralColourMapper.cs`
- `Visualisation/StarPointCloudBuilder.cs`
- `Services/CameraNavigationService.cs`
- `MainWindow.xaml` and `MainWindow.xaml.cs`
- README Feature 2 section

It reported:

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)

Passed! - Failed: 0, Passed: 46, Skipped: 0, Total: 46
```

### Lead AI review

- **Files inspected:** every generated source, test, project, and README file.
- **Independent build:** `dotnet build ... --configuration Release` → **0 warnings, 0 errors**.
- **Independent tests:** `dotnet test ... --configuration Release` → **26 passed, 0 failed, 0 skipped**.
- **Console verification:** 2,000 loaded, 0 skipped, 88 named; Sol, Proxima Centauri, and 61 Cygni correct.
- **Data verification:** SHA-256 of the copied CSV matches the tutor file
  `3CD17F94FBFED5BF0E7D48A92EBB2DD1DC41D1CEC7116518C27EBF1BDE5332F2`.
- **Structure review:** the parser (`StarCollection`), naming rules
  (`StarNameBuilder`), model (`Star`), loader (`StarLoader`), and console entry
  point are separated. The code is testable and documented.
- **Issue found:** the loader did not enforce the assignment's minimum of 2,000
  stars at runtime; only the test asserted the count. This was sent back for
  correction (see Entry 2026-12-02-02).
- **Limitations accepted:** no embedded line breaks in CSV fields; only the
  Feature 1 fields are modelled; the supplied file is processed line by line.

### Code evidence

- `01Assignment1_AIprogramming_3DstarChart/ASEStarChart2026/Models/Star.cs`
- `01Assignment1_AIprogramming_3DstarChart/ASEStarChart2026/Models/StarCollection.cs`
- `01Assignment1_AIprogramming_3DstarChart/ASEStarChart2026/Services/StarNameBuilder.cs`
- `01Assignment1_AIprogramming_3DstarChart/ASEStarChart2026/Services/StarLoader.cs`
- `01Assignment1_AIprogramming_3DstarChart/ASEStarChart2026/Program.cs`
- `01Assignment1_AIprogramming_3DstarChart/ASEStarChart2026.Tests/StarCollectionTests.cs`
- `01Assignment1_AIprogramming_3DstarChart/ASEStarChart2026.Tests/StarNameBuilderTests.cs`

**Commit:** `6311424` (implementation) and `f360cb8` (tests). The branch was
pushed to `origin/feature1-create-star-chart`; PR #1 was merged into `main` as
`5633989` on 2026-12-02.

I reviewed every new C# file, XAML file, project file, test file, and the README
section. I also ran the Release build and tests myself.

**Initial review results:**

- All required Feature 2 items were present.
- No Feature 3 movement or navigation was added.
- The core/WPF separation was suitable.
- The star field, labels, filter, spectral colours, legend, and mouse/keyboard
  controls worked in the smoke test.
- Initial Feature 2 tests passed: 46 total, including 19 new tests.

**Problems identified during review:**

1. The spectral legend hardcoded its own colours instead of using
   `SpectralColourMapper`.
2. Star glyphs and labels were too close together, so the glyph could cover the
   first letters of a label.
3. Reset View snapped rather than animating.
4. Zoom restarted a short animation on every wheel event, causing stutter.
5. A nearest-stars list was added during UI work even though that list belongs to
   Feature 3.

### 3.4 Correction 1 — Single-source legend

I asked the Implementation AI to replace the hardcoded XAML legend with a
mapper-generated legend.

The correction added:

- `SpectralLegendItem`
- `SpectralColourMapper.CreateLegendItems()`
- a bound `ItemsControl` in the XAML
- frozen swatch brushes

Result: the legend and 3D points now use exactly the same colour source.

### 3.5 Correction 2 — Labels and Reset View

I reviewed a captured window image and found that the star glyphs were rendering
over label text. I also found that Reset View only called `ZoomExtents()` and did
not restore the original camera orientation.

I corrected this directly:

- Increased the label offset from 0.12 to 0.8 light-years.
- Added a dark translucent label background and smaller label font.
- Captured the fitted home camera after the first load.
- Reset View now animates position, look, up vector, and field of view back to
  the home view over 650 ms.
- The Home key uses the same reset.

Verification:

```text
Initial vs moved view: 1.04 mean pixel difference
Initial vs reset view: 0.037 mean pixel difference / 0.056% pixels changed
```

This confirmed that the reset animation returned to the saved home view.

### 3.6 Correction 3 — Smooth zoom

The first zoom implementation restarted a 180 ms animation on every wheel event,
which felt jerky. I changed the zoom path:

- Mouse wheel uses Helix’s native inertia-based zoom, matching `dibas_project`.
- Keyboard `+`/`−` uses a continuous zoom target and a 16 ms timer.
- Reset View and mouse gestures stop the zoom timer so the camera does not fight
  itself.

Frame captures confirmed that zoom moved through intermediate frames instead of
snapping.

### 3.7 Correction 4 — UI information layout and scope

I reviewed `dibas_project` and added a similar information layout:

- left: star catalogue list with name, spectral class, and distance
- centre: 3D chart
- right: selected-star details, spectral legend, navigation

The selected-star panel shows catalogue name, spectrum, distance, magnitude,
position, and constellation. Selecting a catalogue row updates the panel without
moving the camera.

I initially added a nearest-stars list as part of this work, then removed it
because the assignment places the local-star navigation list in Feature 3. The
Feature 2 branch now contains **no** nearest list, fly-to, dust, or
distance/bearing/path telemetry.

### 3.8 Feature 2 Final Verification

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)

Tests: 46 passed, 0 failed, 0 skipped
```

Feature 2 now contains:

- star-shaped glyphs (`★`) instead of square points
- optional sparkle/twinkle overlay
- names for all 88 named stars, optional unnamed labels
- spectral colours and a generated legend
- switchable unnamed-star filter
- mouse rotate/pan/zoom and keyboard navigation
- smooth Reset View
- catalogue list and read-only selected-star details
- no Feature 3 movement features

### 3.9 Feature 2 Code Evidence

Key implementation files:

- `ASEStarChart2026/Models/SpectralClassGroup.cs`
- `ASEStarChart2026/Models/StarLabelSelector.cs`
- `ASEStarChartVisualiser/Visualisation/StarPointCloudBuilder.cs`
- `ASEStarChartVisualiser/Visualisation/SpectralColourMapper.cs`
- `ASEStarChartVisualiser/Visualisation/SpectralLegendItem.cs`
- `ASEStarChartVisualiser/Visualisation/StarTwinkleAnimator.cs`
- `ASEStarChartVisualiser/Services/CameraNavigationService.cs`
- `ASEStarChartVisualiser/MainWindow.xaml`
- `ASEStarChartVisualiser/MainWindow.xaml.cs`

Core spectral grouping:

```csharp
char firstLetter = char.ToUpperInvariant(trimmed[0]);

return firstLetter switch
{
    'O' => SpectralClassGroup.O,
    'B' => SpectralClassGroup.B,
    'A' => SpectralClassGroup.A,
    'F' => SpectralClassGroup.F,
    'G' => SpectralClassGroup.G,
    'K' => SpectralClassGroup.K,
    'M' => SpectralClassGroup.M,
    'D' => SpectralClassGroup.WhiteDwarf,
    _ => SpectralClassGroup.Unknown
};
```

Label policy:

```csharp
List<Star> namedStars = uniqueStars
    .Where(star => star.HasProperName)
    .ToList();

List<Star> unnamedStars = uniqueStars
    .Where(star => !star.HasProperName)
    .Take(unnamedLimit)
    .ToList();
```

Star sprite creation:

```csharp
items.Add(new BillboardTextItem
{
    Text = StarGlyph, // "★"
    Position = new Point3D(star.X, star.Y, star.Z),
    HorizontalAlignment = HorizontalAlignment.Center,
    VerticalAlignment = VerticalAlignment.Center
});
```

The full implementation is in the files listed above. These excerpts are for
explanation in the demo, not a replacement for the source.

### 3.10 Feature 2 Critique Summary

**Defects found and corrected:**

1. Legend colours duplicated in XAML.
2. Star glyphs obscuring label text.
3. Reset View snapping.
4. Zoom stutter from restarting animations.
5. Nearest-stars list incorrectly placed in Feature 2.

**Structure assessment:**

- Core parsing, spectral grouping, and label selection are separate and
  testable.
- Rendering is grouped by spectral colour; one visual per star would be heavy.
- The WPF view is still the largest class, but chart builders, colour mapping,
  label selection, and camera logic are separated.
- 46 automated tests cover the data and pure visual rules; manual UI checks are
  still required.

**Honest limitations:**

- Labels can overlap in dense regions.
- Star glyph size is screen-space and does not grow with zoom.
- Catalogue/details panels are read-only extras, not required Feature 2 items.
- No 3D picking, local-star navigation, fly-to, dust, or bearing/path telemetry
  remains in Feature 2.

---

# 4. Final Component 1 Summary

| Area | Status |
|---|---|
| Feature 1 catalogue | Implemented, 27 tests |
| Feature 2 visualiser | Implemented, 19 additional tests |
| Total automated tests | 46 passing |
| Release build | 0 warnings, 0 errors |
| Data | 2,000 tutor-supplied stars |
| AI evidence | Programming log + domain-expert log |
| Feature 2 scope | No Feature 3 movement features |
| Git evidence | Feature 2 commits/PR still to be created |

---

# 5. Personal Reflection

I used an AI assistant to help implement Component 1 of my 3D Star Chart
project. The first feature taught me that a successful build and passing tests do
not prove that every requirement is enforced. I found that the runtime loader
did not require 2,000 stars, asked for a correction, and added a regression test.

For Feature 2, the AI produced a working visualiser quickly, but the first UI was
not good enough. I reviewed screenshots and the running application, found
overlapping labels, a legend that duplicated colours, a Reset View that snapped,
and zooming that felt jerky. I requested corrections, tested the camera with
captured frames, and removed a nearest-stars list because it belonged to
Feature 3 rather than Feature 2.

This process showed me that AI is useful for producing a first implementation,
but I still had to check the requirements, inspect the UI, test the behaviour,
and keep the branches scoped. I also learned the importance of separating the
core logic from WPF so the data and visual rules can be tested without a display.

Overall, the AI helped me build the features faster, while my review, corrections,
and scope decisions made the final implementation more suitable for assessment.

---

# 6. Git Status

The Feature 2 work is currently local:

```text
Branch: feature2-visualising-star-chart
Commits ahead of main: 3 code commits
  9d8b0de feat(feature2): add spectral class parsing
  fc5d938 feat(feature2): add deterministic star label selection
  f7993ab feat(feature2): add WPF 3D star visualiser
Push: none
PR: none
```

Feature 1 was previously merged into `main` as `5633989`.

The three Feature 2 code commits were created locally. This documentation log and
the README are committed with the documentation commit. The branch has **not**
been pushed and the Feature 2 pull request has **not** been opened yet. The
developer must review the final diff, push the branch, and open the pull request.
