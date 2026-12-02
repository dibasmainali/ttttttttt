# Assignment 1 — Feature 1: Star Catalogue

## Overview

This folder contains the Feature 1 implementation for the 2026 Advanced Software
Engineering 3D Star Chart assignment. Feature 1 is the data layer: it reads the
tutor-supplied real-star CSV, stores each record in a typed model, and generates
readable catalogue names for stars that have no proper name.

The implementation is a .NET 10 console application plus an MSTest test project.
It deliberately contains no WPF or 3D visualisation code, because those belong to
later features.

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
```

The console app loads `Data/bigstarchart.csv` from its output directory, prints
the loaded/skipped/named counts, and shows example rows for Sol, Proxima
Centauri, and 61 Cygni. A missing, unreadable, or malformed catalogue produces a
clear error message and a non-zero exit code.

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
