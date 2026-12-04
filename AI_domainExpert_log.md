# AI Domain-Expert Log — Astronomy and HYG Data

## Purpose

This log records the astronomy and data questions I investigated while building
Component 1. The questions and findings are my domain research notes, checked
against the HYG field documentation and the supplied catalogue.

I used AI to help research the domain, but I checked every finding against the
documentation, the supplied data, and the code. The findings are applied in the
Feature 1 catalogue and Feature 2 spectral visualisation. They are not a claim
that the data is perfectly accurate or that the rendered chart is a physical
simulation.

---

## Research 1 — What units does the HYG catalogue use?

**My (Developer/Student) research question**

> The HYG CSV has `dist`, `x`, `y`, and `z`. Are these in light-years, parsecs,
> or something else? How should the application convert them?

**What I found**

- `dist`, `x`, `y`, and `z` are in **parsecs**.
- One parsec is approximately **3.26156 light-years**.
- The Sun is at roughly `(0, 0, 0)`, so the Cartesian values are positions
  relative to the Sun.
- HYG uses a very large `dist` value (`>= 100000`) as a missing/unknown marker
  rather than a real distance.

**How I applied it**

- `StarCollection.LightYearsPerParsec = 3.26156`.
- The loader multiplies `dist`, `x`, `y`, and `z` by that constant.
- If `dist` is missing, negative, or at least `100000`, the loader calculates
  `sqrt(x² + y² + z²)` from the converted Cartesian position.
- The tests cover normal conversion and the sentinel fallback.

**Source**

- HYG Database field documentation:
  <https://github.com/astronexus/HYG-Database/blob/main/hyg/README.md>
- Supplied `bigstarchart.csv` values (for example, Proxima Centauri has
  `dist = 1.2959`, which becomes about `4.23` light-years).

---

## Research 2 — Why do most stars have no proper name?

**My (Developer/Student) research question**

> Only 88 of the 2,000 tutor stars have a value in the `proper` column. What are
> the other catalogue fields, and how can the application produce a readable
> name without inventing one?

**What I found**

- A `proper` name is a traditional/common name such as `Sol`, `Sirius`, or
  `Proxima Centauri`.
- Most catalogue stars do not have a proper name. They are identified by
  catalogue designations instead:
  - **Bayer**: Greek letter plus constellation, e.g. `Alp-Cen` → `Alpha Centauri`.
  - **Flamsteed**: number plus constellation, e.g. `61 Cyg` → `61 Cygni`.
  - **Gliese**: nearby-star catalogue, e.g. `Gl 551`.
  - **HD**: Henry Draper catalogue number.
  - **HIP**: Hipparcos catalogue number.
  - **BF**: Boss General Catalogue / other designation.
- HYG id 103879 is the assignment's example: it has no `proper` value, but its
  Flamsteed number `61` and constellation `Cyg` produce `61 Cygni`.

**How I applied it**

- `StarNameBuilder` follows the precedence:
  Bayer → Flamsteed → Gliese → HD → HIP → BF → `HYG <id>`.
- If a star has a proper name, `Star.DisplayName` uses it.
- If not, `DisplayName` uses the generated catalogue name.
- The builder never invents a common name; it only reformats catalogue data.

**Source**

- HYG Database field documentation.
- Supplied `bigstarchart.csv`.
- IAU constellation abbreviations and Bayer/Flamsteed naming conventions.

---

## Research 3 — Why are constellation names in the genitive case?

**My (Developer/Student) research question**

> The CSV stores a three-letter code such as `Cyg`. Why do catalogue names use
> `Cygni` instead of `Cyg`?

**What I found**

- Astronomical designations traditionally use the **Latin genitive** of the
  constellation name: `Cyg` → `Cygni`, `Cen` → `Centauri`, `UMa` → `Ursae
  Majoris`.
- Bayer designations combine a Greek letter with that genitive, e.g.
  `Alpha Centauri`.
- Flamsteed designations combine a number with the genitive, e.g. `61 Cygni`.
- The HYG Bayer field uses three-letter Greek abbreviations such as `Alp`, `Bet`,
  `Gam`, and may include a component number (`Alp-2`) or repeat the constellation
  (`Alp-Cen`).

**How I applied it**

- `StarNameBuilder` contains all 88 constellation genitives and the 24 Greek
  letter abbreviations.
- It handles `Alp-Cen` without duplicating the constellation, and `Alp-2` as
  `Alpha 2 Centauri`.
- If the constellation code is unknown or missing, the builder degrades
  gracefully instead of throwing.

**Source**

- IAU constellation list and standard Bayer/Flamsteed naming conventions.
- HYG `bayer`, `flam`, and `con` fields in the supplied CSV.

---

## Research 4 — What does magnitude mean?

**My (Developer/Student) research question**

> What is the `mag` column, and how should the application treat it?

**What I found**

- `mag` is **apparent visual magnitude**.
- Smaller numbers are brighter; the Sun is about `-26.7`, and a faint
  naked-eye star is about `+6`.
- Magnitude is not a physical size. It depends on the star's luminosity and its
  distance from the observer.
- Some rows may have unusual or missing values; the application should keep a
  safe numeric default rather than failing the whole catalogue.

**How I applied it**

- `Star.Magnitude` stores the value for future feature work (for example,
  brightness-based point size).
- The Feature 1 loader defaults a missing/invalid magnitude to `0` so the record
  still loads.
- Feature 1 does not use magnitude for rendering yet.

**Source**

- HYG Database field documentation.
- Supplied `bigstarchart.csv` (`mag` values range from the Sun's `-26.7` to
  faint stars around `+20`).

---

## Research 5 — What are the data-quality risks?

**My (Developer/Student) research question**

> Which HYG fields are unreliable, missing, or easy to misread, and how should
> the loader protect the application?

**What I found**

- `dist >= 100000` is a sentinel for missing/dubious distance.
- Some spectral classes are blank; some are white dwarfs (`D...`), which do not
  start with O/B/A/F/G/K/M.
- Some stars have no proper name and no Bayer/Flamsteed designation; the HYG id
  is the final stable fallback.
- The `con` field is a three-letter code, not a full constellation name.
- Quoted CSV fields and a UTF-8 BOM must be handled; the full HYG export quotes
  every field.
- Coordinates are not a physical-scale simulation; they are catalogue positions
  used for visualisation.

**How I applied it**

- The loader handles quoted fields, doubled quotes, BOM, blank lines, invariant
  culture, sentinel distance fallback, and malformed-row counting.
- The code does not claim that the 3D chart is to scale or that the data is
  complete.
- Feature 1 tests cover the common data-quality cases.

**Source**

- HYG Database field documentation.
- Supplied `bigstarchart.csv`.
- Direct inspection of the 2,000-row file (2,000 ids, 88 proper names, 1,912
  unnamed, 150 blank spectral values).

---

## Research 6 — Data source and licence

**My (Developer/Student) research question**

> Can the supplied catalogue be included in the repository, and what attribution
> is required?

**What I found**

- The tutor-supplied file is a 2,000-row subset of the HYG Database v4.1.
- The HYG Database is published under **Creative Commons Attribution-ShareAlike
  4.0 International (CC BY-SA 4.0)**.
- The file should be kept unchanged and attributed in the README.

**How I applied it**

- `bigstarchart.csv` is copied unchanged; its SHA-256 is
  `3CD17F94FBFED5BF0E7D48A92EBB2DD1DC41D1CEC7116518C27EBF1BDE5332F2`.
- The Feature 1 README records the source, licence, and field list.
- No star names or positions are invented.

**Source**

- HYG Database: <https://github.com/astronexus/HYG-Database>
- CC BY-SA 4.0: <https://creativecommons.org/licenses/by-sa/4.0/>

---

## Research 7 — What do spectral classes mean, and how should colours be chosen?

**My (Developer/Student) research question**

> Feature 2 needs to colour stars by spectral class. What does the spectral text
> in the HYG `spect` column mean, and how should the application turn it into a
> display colour without pretending the colours are exact measurements?

**What I found**

- The main Morgan–Keenan sequence is **O, B, A, F, G, K, M**, from hottest blue
  stars to coolest red stars.
- The catalogue text often includes more than the main class, for example `G2V`,
  `M5Ve`, or `K3III`. The first letter is the broad spectral class; the remaining
  characters describe temperature subdivision, luminosity class, and emission
  features.
- **White dwarfs** use a separate `D` classification such as `DA` or `DZ`. They
  are not part of the OBAFGKM sequence.
- Some rows have a blank spectral field or an unusual code. The application must
  fall back to an unknown colour rather than crashing.
- A colour map for a visualisation is an **approximation**, not a photometric
  measurement. Human colour perception, interstellar reddening, and monitor
  calibration are not modelled.

**How I applied it**

- `SpectralClassParser.Parse` trims the text, ignores case, reads the first
  letter, maps O/B/A/F/G/K/M, maps `D` to a white-dwarf group, and returns
  `Unknown` for blank or unrecognised input.
- `SpectralColourMapper` maps those groups to soft display colours: O blue,
  B blue-white, A white, F yellow-white, G yellow, K orange, M red, white dwarf
  light cyan, unknown white.
- The legend is generated from the same mapper so the key cannot drift from the
  chart.
- `SpectralClassParserTests` cover each class, lower case, whitespace, white
  dwarfs, blank values, and unknown text.

**Source**

- HYG Database field documentation for the `spect` column.
- Morgan–Keenan spectral classification references (NASA/University of Alabama
  astronomy resources and standard stellar-classification tables).
- Supplied `bigstarchart.csv` values such as `G2V`, `M5Ve`, and `DA`.

---

## Summary of domain decisions used in Feature 1 and Feature 2

| Decision | Reason | Where applied |
|---|---|---|
| Convert parsecs to light-years | The UI should use familiar units | `StarCollection.LightYearsPerParsec` |
| Fall back from sentinel distance to Cartesian distance | `dist >= 100000` is not a real measurement | `StarCollection.ResolveDistanceLy` |
| Generate names from catalogue designations | Most stars have no proper name | `StarNameBuilder` |
| Use Latin genitives | Standard astronomical naming | `StarNameBuilder.ConstellationGenitives` |
| Expand Greek abbreviations | `Alp` is not user-friendly | `StarNameBuilder.GreekLetterNames` |
| Keep magnitude numeric with a safe default | Future brightness features; avoid load failures | `Star.Magnitude` |
| Group spectral text by first letter | The visualisation needs broad classes, not full spectral codes | `SpectralClassParser.Parse` |
| Use approximate class colours | Visual differentiation, not photometric accuracy | `SpectralColourMapper` + legend |
| Keep the catalogue unchanged | Reproducibility and licence compliance | `Data/bigstarchart.csv` |

## Limitations

- This is a 2,000-star local subset, not the full HYG catalogue.
- The data is used for visualisation, not for a physically accurate simulation.
- Names are generated from catalogue fields; they are not cross-matched against
  SIMBAD or other name databases.
- Spectral class, magnitude, and distance values retain the source data's
  accuracy limitations.
