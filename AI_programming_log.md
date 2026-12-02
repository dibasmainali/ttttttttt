# AI Programming Log — Component 1

## Provenance

This log records the actual Lead AI ↔ Implementation AI interactions used to build
Component 1. It contains the developer-style task prompts sent to the
Implementation AI and the Implementation AI's returned reports.

It deliberately does **not** contain planning messages or project-management
metadata. The log has two AI roles only:

1. **Lead AI** — plans the task, writes the implementation brief, reviews the
   output, verifies the build/tests, and records the result.
2. **Implementation AI** — implements the assigned task and reports files,
   decisions, tests, and limitations.

The code itself is in the repository. File links and representative excerpts are
included so each entry can be checked against the source.

Local timezone: Asia/Kathmandu (UTC+05:45).

---

## Entry 2026-12-02-01 — Feature 1.1: Star catalogue implementation

**Date/time:** 2026-12-02 18:10 +05:45
**Task:** Implement Feature 1 — load the tutor star catalogue, model a star,
generate catalogue names, and provide tests and documentation.
**Branch:** `feature1-create-star-chart`.

### Lead AI prompt (verbatim)

```text
You are the Implementation AI for a C#/.NET Feature 1 task in an assessed university project.

WORKSPACE ROOT:
C:\Users\DELL\Downloads\3DstarChart-master

CANONICAL REPOSITORY (work ONLY here):
C:\Users\DELL\Downloads\3DstarChart-master\2026aseassignment-aseportfolio-dibasmainali

The branch `feature1-create-star-chart` is already checked out. DO NOT run git commit, git push, git merge, git rebase, git reset, git checkout main, or any command that changes Git history. Do not modify the `main` branch. Do not add AI co-author trailers or AI attribution anywhere.

REFERENCE MATERIAL (read these first, but do not copy blindly):
- Draft implementation: C:\Users\DELL\Downloads\3DstarChart-master\project\2026aseassignment-aseportfolio-dibasmainali\01Assignment1_AIprogramming_3DstarChart
- Tutor CSV: C:\Users\DELL\Downloads\3DstarChart-master\3DstarChart-master\3DstarChart\bigstarchart.csv
- Assignment brief: C:\Users\DELL\Downloads\3DstarChart-master\2026ASEAssignment (2).pdf (Feature 1, page 7). The Feature 1 requirements are:
  1. Read real local star data (at least 2,000 stars) into a suitable class (`Star.cs`).
  2. Generate catalogue names for stars without proper names.
  3. Create `StarCollection.cs` to read and hold all stars.
  4. Several documented commits, full AI log, explanation, PR (the Lead AI handles Git; you only build files).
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
- Do not invent AI claims or test results; the Lead AI will add AI evidence later.

QUALITY RULES:
- Clean, modular, maintainable code.
- XML documentation on public types/members.
- Beginner-friendly comments explaining WHAT, WHY, inputs/outputs, and connections.
- No magic numbers; use named constants.
- No duplicated parsing/naming logic.
- Nullable enabled; avoid warnings.
- Do not modify the root README, AI logs, or any file outside the canonical repository.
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
5. A concise final response that the Lead AI can record in the AI log.
Do not include AI co-author text or suggest Git commands that commit/push.
```

### Implementation AI response (verbatim)

```text
## 1. Files created/modified

All work is inside the canonical repository at:

`C:\Users\DELL\Downloads\3DstarChart-master\2026aseassignment-aseportfolio-dibasmainali\01Assignment1_AIprogramming_3DstarChart`

Created:

- `ASEStarChart2026.slnx`
- `README.md`
- `ASEStarChart2026/ASEStarChart2026.csproj`
- `ASEStarChart2026/Program.cs`
- `ASEStarChart2026/Data/bigstarchart.csv` — copied unchanged; SHA-256 matches the tutor file (`3CD17F94FBFED5BF0E7D48A92EBB2DD1DC41D1CEC7116518C27EBF1BDE5332F2`)
- `ASEStarChart2026/Models/Star.cs`
- `ASEStarChart2026/Models/StarCollection.cs`
- `ASEStarChart2026/Services/StarLoader.cs`
- `ASEStarChart2026/Services/StarNameBuilder.cs`
- `ASEStarChart2026.Tests/ASEStarChart2026.Tests.csproj`
- `ASEStarChart2026.Tests/MSTestSettings.cs`
- `ASEStarChart2026.Tests/StarCollectionTests.cs`
- `ASEStarChart2026.Tests/StarNameBuilderTests.cs`

No files outside the feature folder were modified. The existing `.gitkeep` was left untouched.

## 2. Key implementation decisions

- `Star` is immutable-style with `init` properties; positions and distance are stored in light-years.
- `StarCollection.LoadFromCsv` reads columns by header name, so column order is irrelevant.
- CSV parsing supports quoted fields, doubled quotes, UTF-8 BOM, blank lines, invariant-culture numbers, and malformed-row counting.
- Required columns are `id`, `x`, `y`, `z`; duplicate or missing headers throw `FormatException`.
- Parsec-to-light-year conversion uses the named constant `StarCollection.LightYearsPerParsec = 3.26156`.
- Missing, negative, or `>= 100000` parsec distances fall back to `sqrt(x² + y² + z²)`.
- `StarNameBuilder` is isolated from parsing and follows the required precedence: Bayer → Flamsteed → Gliese → HD → HIP → BF → `HYG <id>`.
- The builder contains all 88 constellation genitives, 24 Bayer Greek abbreviations, and supports `Alp-Cen`, `Alp-2`, and attached forms such as `Alp2`.
- `Program.cs` uses named constants for the three demonstration HYG ids and returns exit code `1` for IO, permission, or format errors.
- Tests use isolated temporary CSV files and method-level parallel execution.

## 3. Build/test commands and exact results

Ran from the canonical repository root:

```powershell
dotnet build .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release
```

Result:

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:07.21
```

```powershell
dotnet test .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release
```

Result:

```text
Passed!  - Failed:     0, Passed:    26, Skipped:     0, Total:    26, Duration: 270 ms
```

Console app verification:

```text
Loaded stars: 2,000
Skipped rows: 0
Stars with proper names: 88

Sol: display='Sol' | catalogue='HYG 0' | distance=0.00 ly | spectral='G2V'
Proxima Centauri: display='Proxima Centauri' | catalogue='Gl 551' | distance=4.23 ly | spectral='M5Ve'
61 Cygni: display='61 Cygni' | catalogue='61 Cygni' | distance=11.37 ly | spectral='K5V'
```

## 4. Limitations and assumptions

- The CSV reader processes one physical line at a time; quoted fields with embedded line breaks are not supported. The tutor CSV does not contain them.
- Only the HYG fields needed for Feature 1 are modelled. Proper motion, radial velocity, luminosity, and multiplicity are not exposed yet.
- `Star.Constellation` keeps the source three-letter code (for example `Cyg`); the Latin genitive is used only in generated names.
- Sol has no catalogue designation in this data slice, so its generated catalogue name is `HYG 0`; its display name remains `Sol`.
- If a Bayer or Flamsteed value exists without a constellation, the builder degrades gracefully to the designation alone.
- No WPF or 3D visualiser files were created.
- No Git history commands were run; commits, AI logs, explanation, and PR handling remain with the Lead AI.

## 5. Concise final response for the AI log

Feature 1 is implemented in `01Assignment1_AIprogramming_3DstarChart`. Added the `Star` model, header-driven `StarCollection` CSV loader, `StarNameBuilder` with the full 88-constellation map and Bayer/Flamsteed naming, thin `StarLoader`, console demo, solution, README, and 26 MSTest tests. Build succeeded with 0 warnings and 0 errors; tests passed with 26 passed, 0 failed, 0 skipped. The console loads 2,000 stars, skips 0 rows, finds 88 named stars, and prints Sol, Proxima Centauri, and 61 Cygni.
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

---

## Entry 2026-12-02-02 — Feature 1.1 review correction: runtime minimum

**Date/time:** 2026-12-02 18:22 +05:45
**Task:** Correct the requirement gap found in review: enforce the 2,000-star
minimum at runtime, add a regression test, update documentation, and remove the
unused `.gitkeep` placeholder.
**Branch:** `feature1-create-star-chart`.

### Lead AI prompt (verbatim)

```text
Lead AI review found one real requirement gap in the Feature 1 implementation.

Assignment requirement: the application must read at least 2,000 real stars. The current `StarCollection.LoadFromCsv` will happily load fewer than 2,000; only the test asserts the count. Please add runtime validation.

Implement this correction:

1. `StarCollection.LoadFromCsv(string filePath, int minimumStarCount = 0)`
   - After loading, if `_stars.Count < minimumStarCount`, throw `InvalidOperationException` with a clear message that states how many stars were loaded and how many are required.
   - Keep the default 0 so small temporary CSV fixtures in tests continue to work.
   - Update the XML documentation for the new parameter and exception.

2. `StarLoader.LoadStars(string filePath, int minimumStarCount = 0)`
   - Pass the minimum through to `StarCollection.LoadFromCsv`.
   - Update XML documentation.

3. `Program.cs`
   - Add `const int MinimumStars = 2_000;`.
   - Load with `new StarLoader().LoadStars(cataloguePath, MinimumStars)`.
   - Add `InvalidOperationException` to the existing catch filter so the user gets a clear error instead of an unhandled exception.

4. Tests
   - Add a test proving that loading a one-star temporary CSV with `minimumStarCount: 2` throws `InvalidOperationException` and the message mentions the required count.
   - Keep all 26 existing tests passing.
   - Update `TutorCatalogueLoadsExactlyTwoThousandStars` to load with `minimumStarCount: 2_000` if that better documents the requirement.
   - Aim for 27 passing tests.

5. README
   - In the implementation notes, state that the runtime loader enforces a configurable minimum and the console app requires 2,000.

6. Cleanup
   - Delete the now-unused `01Assignment1_AIprogramming_3DstarChart/.gitkeep` placeholder.
   - Do not delete or modify anything outside the Feature 1 folder.

Constraints:
- No commits, pushes, merges, or Git history changes.
- No AI co-author or attribution.
- Keep the existing code style and beginner-friendly XML comments.
- Do not add WPF/visualiser code.

Verification:
Run:
  dotnet build .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release
  dotnet test .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release
  dotnet run --project .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026\ASEStarChart2026.csproj --configuration Release --no-build

Report:
- Files changed.
- Exact test count and results.
- Console output.
- Any limitations.
- A concise final response for the AI log, including what defect was found and corrected.
```

### Implementation AI response (verbatim)

```text
## 1. Files changed

All changes are inside `01Assignment1_AIprogramming_3DstarChart`.

Updated:

- `ASEStarChart2026/Models/StarCollection.cs`
  - Added `int minimumStarCount = 0` to `LoadFromCsv`.
  - Throws `InvalidOperationException` when the loaded count is below the minimum.
  - Updated XML documentation with the new parameter and exception.
- `ASEStarChart2026/Services/StarLoader.cs`
  - Added `minimumStarCount` and passes it through.
  - Updated XML documentation.
- `ASEStarChart2026/Program.cs`
  - Added `const int MinimumStars = 2_000;`.
  - Loads with `LoadStars(cataloguePath, MinimumStars)`.
  - Added `InvalidOperationException` to the catch filter.
- `ASEStarChart2026.Tests/StarCollectionTests.cs`
  - Added `LoadingFewerThanMinimumStarsThrowsInvalidOperationException`.
  - Updated the tutor catalogue test to load with `minimumStarCount: 2_000`.
  - Updated the test helper to accept an optional minimum.
- `README.md`
  - Documented the configurable runtime minimum and the console app's 2,000-star requirement.

Deleted:

- `01Assignment1_AIprogramming_3DstarChart/.gitkeep`

No files outside the Feature 1 folder were modified. No Git history commands were run.

## 2. Exact build and test results

```powershell
dotnet build .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release
```

```text
Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.04
```

```powershell
dotnet test .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release
```

```text
Passed!  - Failed:     0, Passed:    27, Skipped:     0, Total:    27, Duration: 284 ms
```

## 3. Console output

```text
Loaded stars: 2,000
Skipped rows: 0
Stars with proper names: 88

Sol: display='Sol' | catalogue='HYG 0' | distance=0.00 ly | spectral='G2V'
Proxima Centauri: display='Proxima Centauri' | catalogue='Gl 551' | distance=4.23 ly | spectral='M5Ve'
61 Cygni: display='61 Cygni' | catalogue='61 Cygni' | distance=11.37 ly | spectral='K5V'
```

## 4. Limitations and assumptions

- `minimumStarCount` applies to successfully loaded stars, after malformed rows have been skipped.
- The default of `0` keeps small temporary CSV fixtures valid; only the console app enforces 2,000.
- The error message uses the current culture's `N0` number formatting.
- No visualiser or WPF code was added, and no other Feature 1 behaviour was changed.

## 5. Concise final response for the AI log

The review found a real gap: the runtime loader accepted catalogues with fewer than 2,000 stars, while only the test suite checked the count. This was corrected by adding an optional `minimumStarCount` to `StarCollection.LoadFromCsv` and `StarLoader.LoadStars`; the loader now throws `InvalidOperationException` stating both the loaded and required counts. `Program.cs` passes `MinimumStars = 2_000` and catches that exception with a clear error and non-zero exit code. A new test covers the one-star/minimum-two failure case. Build succeeded with 0 warnings and 0 errors; all 27 tests passed. The console still loads 2,000 stars, skips 0 rows, finds 88 named stars, and prints Sol, Proxima Centauri, and 61 Cygni.
```

### Lead AI review

- **Files inspected:** `StarCollection.cs`, `StarLoader.cs`, `Program.cs`,
  `StarCollectionTests.cs`, and `README.md`.
- **Independent build:** **0 warnings, 0 errors**.
- **Independent tests:** **27 passed, 0 failed, 0 skipped**.
- **Console verification:** 2,000 loaded, 0 skipped, 88 named; examples correct.
- **Defect found and corrected:** the runtime loader did not enforce the
  assignment's minimum star count. It now throws `InvalidOperationException`
  with the loaded and required counts, and the console app passes `2_000`.
- **Regression test added:** a one-star catalogue with a minimum of two throws
  the expected exception and message.
- **Structure assessment:** the correction fits the existing separation of
  concerns; loading policy remains in `StarCollection`, the console app supplies
  its own minimum, and tests can use small fixtures.
- **Cleanup:** the unused `.gitkeep` was removed.
- **Residual limitations:** CSV fields with embedded line breaks are not
  supported; only Feature 1 fields are modelled; the default minimum is zero for
  test fixtures.

**Commit:** `6311424` (implementation and runtime-minimum correction) and
`f360cb8` (tests). The runtime-minimum correction was included in the pushed
Feature 1 branch; PR #1 was merged into `main` as `5633989` on 2026-12-02.

---

## Repository status after the Feature 1 merge

- Feature 1 branch: `feature1-create-star-chart`
- Pull request: **#1 — Feature 1 Star Chart**
- Merge commit on `main`: `5633989`
- Required AI evidence files: `AI_programming_log.md` and
  `AI_domainExpert_log.md`
- `AI_LOG.md` is not part of the submitted evidence and has been removed. The
  assessment brief asks for the two specifically named logs above.
