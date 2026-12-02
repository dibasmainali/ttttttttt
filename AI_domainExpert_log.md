# AI Domain-Expert Log — Astronomy and HYG Data

## 1. Purpose

This log records the astronomy and data questions I investigated while building Component 1 of my 3D Star Chart project.

I (Developer/Student) investigated the astronomy concepts, HYG catalogue fields, data units, naming conventions, and data-quality considerations. I used the HYG field documentation and the supplied star catalogue to understand the data and decide how it should be handled in the application.

The Implementation AI did not perform this domain research. Its responsibility was to implement the requirements and decisions provided through my instructions.

This document records:

- The astronomy and data questions I investigated.
- The findings from the HYG documentation and supplied catalogue.
- How the findings influenced the Feature 1 implementation.
- The sources used to support the decisions.
- The limitations of the data and implementation.

The findings are applied in the Feature 1 code and tests. They are not a claim that the data is perfectly accurate or that the rendered chart is a physical simulation.

**Project:** 3D Star Chart
**Component:** Component 1 — Star Catalogue
**Data source:** HYG Database v4.1
**Implementation language:** C#
**Framework:** .NET 10

---

# 2. Astronomy and Data Research

## Research 1 — What units does the HYG catalogue use?

**My (Developer/Student) research question**

> The HYG CSV has `dist`, `x`, `y`, and `z`. Are these in light-years, parsecs, or something else? How should the application convert them?

**Finding**

- `dist`, `x`, `y`, and `z` are in **parsecs**.
- One parsec is approximately **3.26156 light-years**.
- The Sun is at roughly `(0, 0, 0)`, so the Cartesian values are positions relative to the Sun.
- HYG uses a very large `dist` value (`>= 100000`) as a missing/unknown marker rather than a real distance.

**Application**

- `StarCollection.LightYearsPerParsec = 3.26156`.
- The loader multiplies `dist`, `x`, `y`, and `z` by that constant.
- If `dist` is missing, negative, or at least `100000`, the loader calculates `sqrt(x² + y² + z²)` from the converted Cartesian position.
- The tests cover normal conversion and the sentinel fallback.

**Sources**

- HYG Database field documentation:
  https://github.com/astronexus/HYG-Database/blob/main/hyg/README.md
- Supplied `bigstarchart.csv` values. For example, Proxima Centauri has `dist = 1.2959`, which becomes approximately `4.23` light-years.

---

## Research 2 — Why do most stars have no proper name?

**My (Developer/Student) research question**

> Only 88 of the 2,000 tutor stars have a value in the `proper` column. What are the other catalogue fields, and how can the application produce a readable name without inventing one?

**Finding**

- A `proper` name is a traditional or common name such as `Sol`, `Sirius`, or `Proxima Centauri`.
- Most catalogue stars do not have a proper name. They are identified by catalogue designations instead:
  - **Bayer:** Greek letter plus constellation, e.g. `Alp-Cen` → `Alpha Centauri`.
  - **Flamsteed:** Number plus constellation, e.g. `61 Cyg` → `61 Cygni`.
  - **Gliese:** Nearby-star catalogue, e.g. `Gl 551`.
  - **HD:** Henry Draper catalogue number.
  - **HIP:** Hipparcos catalogue number.
  - **BF:** Boss General Catalogue / other designation.
- HYG id 103879 is the assignment's example: it has no `proper` value, but its Flamsteed number `61` and constellation `Cyg` produce `61 Cygni`.

**Application**

- `StarNameBuilder` follows the precedence:

  Bayer → Flamsteed → Gliese → HD → HIP → BF → `HYG <id>`.

- If a star has a proper name, `Star.DisplayName` uses it.
- If not, `DisplayName` uses the generated catalogue name.
- The builder does not invent common names; it only reformats catalogue data.

**Sources**

- HYG Database field documentation.
- Supplied `bigstarchart.csv`.
- IAU constellation abbreviations and Bayer/Flamsteed naming conventions.

---

## Research 3 — Why are constellation names in the genitive case?

**My (Developer/Student) research question**

> The CSV stores a three-letter code such as `Cyg`. Why do catalogue names use `Cygni` instead of `Cyg`?

**Finding**

- Astronomical designations traditionally use the **Latin genitive** of the constellation name:
  - `Cyg` → `Cygni`
  - `Cen` → `Centauri`
  - `UMa` → `Ursae Majoris`
- Bayer designations combine a Greek letter with that genitive, e.g. `Alpha Centauri`.
- Flamsteed designations combine a number with the genitive, e.g. `61 Cygni`.
- The HYG Bayer field uses three-letter Greek abbreviations such as `Alp`, `Bet`, and `Gam`. It may also include a component number (`Alp-2`) or repeat the constellation (`Alp-Cen`).

**Application**

- `StarNameBuilder` contains all 88 constellation genitives and the 24 Greek letter abbreviations.
- It handles `Alp-Cen` without duplicating the constellation, and `Alp-2` as `Alpha 2 Centauri`.
- If the constellation code is unknown or missing, the builder degrades gracefully instead of throwing an exception.

**Sources**

- IAU constellation list and standard Bayer/Flamsteed naming conventions.
- HYG `bayer`, `flam`, and `con` fields in the supplied CSV.

---

## Research 4 — What does magnitude mean?

**My (Developer/Student) research question**

> What is the `mag` column, and how should the application treat it?

**Finding**

- `mag` is **apparent visual magnitude**.
- Smaller numbers represent brighter objects; the Sun is about `-26.7`, and a faint naked-eye star is about `+6`.
- Magnitude is not a physical size. It depends on the star's luminosity and its distance from the observer.
- Some rows may have unusual or missing values; the application should keep a safe numeric default rather than failing the whole catalogue.

**Application**

- `Star.Magnitude` stores the value for future feature work, for example brightness-based point size.
- The Feature 1 loader defaults a missing or invalid magnitude to `0` so the record can still load.
- Feature 1 does not use magnitude for rendering yet.

**Sources**

- HYG Database field documentation.
- Supplied `bigstarchart.csv`. The `mag` values range from the Sun's `-26.7` to faint stars around `+20`.

---

## Research 5 — What are the data-quality risks?

**My (Developer/Student) research question**

> Which HYG fields are unreliable, missing, or easy to misread, and how should the loader protect the application?

**Finding**

- `dist >= 100000` is a sentinel for missing or dubious distance.
- Some spectral classes are blank; some are white dwarfs (`D...`), which do not start with O/B/A/F/G/K/M.
- Some stars have no proper name and no Bayer/Flamsteed designation; the HYG id is the final stable fallback.
- The `con` field is a three-letter code, not a full constellation name.
- Quoted CSV fields and a UTF-8 BOM must be handled; the full HYG export quotes every field.
- Coordinates are not a physical-scale simulation; they are catalogue positions used for visualisation.

**Application**

- The loader handles quoted fields, doubled quotes, BOM, blank lines, invariant culture, sentinel distance fallback, and malformed-row counting.
- The code does not claim that the 3D chart is to scale or that the data is complete.
- Feature 1 tests cover the common data-quality cases.

**Sources**

- HYG Database field documentation.
- Supplied `bigstarchart.csv`.
- Direct inspection of the 2,000-row file:
  - 2,000 ids.
  - 88 proper names.
  - 1,912 unnamed stars.
  - 150 blank spectral values.

---

## Research 6 — Data source and licence

**My (Developer/Student) research question**

> Can the supplied catalogue be included in the repository, and what attribution is required?

**Finding**

- The tutor-supplied file is a 2,000-row subset of the HYG Database v4.1.
- The HYG Database is published under **Creative Commons Attribution-ShareAlike 4.0 International (CC BY-SA 4.0)**.
- The file should be kept unchanged and attributed in the README.

**Application**

- `bigstarchart.csv` is copied unchanged; its SHA-256 is:

  `3CD17F94FBFED5BF0E7D48A92EBB2DD1DC41D1CEC7116518C27EBF1BDE5332F2`

- The Feature 1 README records the source, licence, and field list.
- No star names or positions are invented.

**Sources**

- HYG Database: https://github.com/astronexus/HYG-Database
- CC BY-SA 4.0: https://creativecommons.org/licenses/by-sa/4.0/

---

# 3. Summary of Domain Decisions Used in Feature 1

| Decision | Reason | Where applied |
|---|---|---|
| Convert parsecs to light-years | The UI should use familiar units | `StarCollection.LightYearsPerParsec` |
| Fall back from sentinel distance to Cartesian distance | `dist >= 100000` is not a real measurement | `StarCollection.ResolveDistanceLy` |
| Generate names from catalogue designations | Most stars have no proper name | `StarNameBuilder` |
| Use Latin genitives | Standard astronomical naming | `StarNameBuilder.ConstellationGenitives` |
| Expand Greek abbreviations | `Alp` is not user-friendly | `StarNameBuilder.GreekLetterNames` |
| Keep magnitude numeric with a safe default | Future brightness features; avoid load failures | `Star.Magnitude` |
| Keep the catalogue unchanged | Reproducibility and licence compliance | `Data/bigstarchart.csv` |

---

# 4. Responsibilities: Domain Research and Implementation

The domain research and software implementation had separate responsibilities.

| Responsibility | My role (Developer/Student) | Implementation AI |
|---|---|---|
| Identify astronomy questions | Investigated the questions | Followed the supplied requirements |
| Understand HYG data fields | Reviewed the documentation and supplied CSV | Implemented the required data handling |
| Decide distance units | Identified the parsec-to-light-year conversion | Implemented the conversion |
| Understand catalogue naming | Investigated Bayer, Flamsteed, and constellation naming | Implemented `StarNameBuilder` |
| Identify data-quality risks | Reviewed missing values and sentinel values | Implemented parsing and fallback handling |
| Verify requirements | Reviewed the implementation and requested corrections | Returned implementation and test reports |

This separation helped me understand the astronomy concepts before applying them to the software.

---

# 5. Limitations

- This is a 2,000-star local subset, not the full HYG catalogue.
- The data is used for visualisation, not for a physically accurate simulation.
- Names are generated from catalogue fields; they are not cross-matched against SIMBAD or other name databases.
- Spectral class, magnitude, and distance values retain the source data's accuracy limitations.
- The application does not yet use magnitude to control star size or brightness.
- The current catalogue implementation does not expose every field available in the HYG database.

---

# 6. Final Reflection

Investigating the astronomy and data concepts helped me understand how the supplied HYG catalogue should be interpreted before implementing the star catalogue component.

I learned that the distance and Cartesian coordinate values are stored in parsecs and need to be converted into light-years for the application. I also learned why many stars do not have common names and how Bayer and Flamsteed designations can be used to generate readable catalogue names.

Understanding constellation genitives was particularly useful because the application needed to display designations in a more familiar astronomical format. I also considered data-quality issues such as missing distances, blank spectral classes, and unusual catalogue values.

These findings influenced the requirements I gave to the Implementation AI and the tests used to check the resulting code.

**Overall, the domain research helped me make informed decisions about the astronomy data, while the Implementation AI helped translate those decisions into the C# implementation.**