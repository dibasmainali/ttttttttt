# Advanced Software Engineering
## Semester 1 2026

# Name: Dibas Mainali
# Student ID: [TODO: add student ID]
# Group: [TODO: add tutorial group]
# Course: [TODO: add course]
# Tutor: [TODO: add tutor name]

### [YouTube Demo Link for Assignment 1](https://insertYourLinkHere)

### [YouTube Demo Link for Assignment 2](https://insertYourLinkHere)

> **Before submission:** replace the two YouTube placeholders with the unlisted
> demo links and complete the student ID, group, course, and tutor details.

[Details on how to create a project in these repo directories](https://github.com/LeedsBeckettUniversityASE/ASEresources/blob/main/VisualStudioProjects.md)

## Assignments

You must be logged into myBeckett to view the assignment specification. Sync your
browser with your LBU account.

[Assignment Specification](https://leedsbeckett-my.sharepoint.com/:b:/g/personal/d_mullier_leedsbeckett_ac_uk/IQAfMN9DgVEdQJIvbNKtkIhCAe4herw6o4nj_Iun4tXZeNU?e=JiytOR)

**See the assignment specification for the official dates.** The dates are not
repeated here because software engineers do not repeat things as this leads to
bugs.

[Useful links for the assignments](https://github.com/LeedsBeckettUniversityASE/ASEresources/blob/main/UsefulLinks.md)

---

# Assignment 1: AI Programming — 3D Star Chart

## Project overview

This repository contains a C#/.NET 10 3D star chart built from the tutor-supplied
HYG catalogue. The application is being developed in assessed feature branches,
with the AI programming log and domain-expert log kept as evidence.

The current implementation contains:

- **Feature 1:** loading 2,000 real stars into `Star.cs`, generating catalogue
  names for unnamed stars, and storing the catalogue in `StarCollection.cs`.
- **Feature 2:** a WPF/HelixToolkit 3D visualiser with star-shaped glyphs,
  spectral colours, labels, a switchable unnamed-star filter, mouse/keyboard
  camera navigation, a catalogue list, and read-only selected-star details.

Feature 3 (3D movement) and Feature 4 (additional facilities) are later branches
and are not part of the Feature 2 implementation.

## Technologies

| Technology | Purpose |
|---|---|
| C# / .NET 10 | Application and tests |
| WPF | Desktop user interface |
| HelixToolkit.Wpf 3.1.2 | 3D viewport and camera |
| MSTest 4.2.3 | Automated tests |
| Git / GitHub | Version control and pull requests |
| VS Code | Current development environment |
| Visual Studio | Intended later IDE |

## How to build, test, and run

Run from the repository root on Windows with the .NET 10 SDK:

```powershell
# Build the core library, tests, and WPF visualiser.
dotnet build .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release

# Run all automated tests.
dotnet test .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026.slnx --configuration Release

# Run the Feature 1 console demonstration.
dotnet run --project .\01Assignment1_AIprogramming_3DstarChart\ASEStarChart2026\ASEStarChart2026.csproj --configuration Release

# Run the Feature 2 WPF visualiser.
dotnet run --project .\01Assignment1_AIprogramming_3DstarChart\ASEStarChartVisualiser\ASEStarChartVisualiser.csproj --configuration Release
```

The visualiser loads `Data/bigstarchart.csv` from its output directory. A
missing, malformed, unreadable, or too-small catalogue is reported without
closing the window.

## Class structure

| File | Responsibility |
|---|---|
| `ASEStarChart2026/Models/Star.cs` | One HYG star: id, proper/catalogue names, spectral class, constellation, XYZ position in light-years, distance, and magnitude. |
| `ASEStarChart2026/Models/StarCollection.cs` | Header-based CSV loading, validation, parsec-to-light-year conversion, search, named/unnamed filters, and minimum-star validation. |
| `ASEStarChart2026/Models/SpectralClassGroup.cs` | Maps catalogue spectral text to O/B/A/F/G/K/M, white dwarf, or unknown groups. |
| `ASEStarChart2026/Models/StarLabelSelector.cs` | Deterministic label policy: all named stars, optional capped unnamed labels. |
| `ASEStarChart2026/Services/StarNameBuilder.cs` | Generates Bayer/Flamsteed/Gliese/HD/HIP/BF/HYG catalogue names. |
| `ASEStarChart2026/Services/StarLoader.cs` | Small loading entry point. |
| `ASEStarChart2026/Program.cs` | Console demonstration for the catalogue. |
| `ASEStarChartVisualiser/MainWindow.xaml` | Three-column UI: catalogue list, 3D chart, selected-star details/legend/navigation. |
| `ASEStarChartVisualiser/MainWindow.xaml.cs` | Loads the catalogue, builds the scene, manages selection, animates reset/zoom, and handles errors. |
| `ASEStarChartVisualiser/Visualisation/StarPointCloudBuilder.cs` | Builds grouped star-shaped billboards and the sparkle layer. |
| `ASEStarChartVisualiser/Visualisation/SpectralColourMapper.cs` | Single source of truth for spectral colours and legend swatches. |
| `ASEStarChartVisualiser/Visualisation/StarTwinkleAnimator.cs` | Optional star twinkle animation. |
| `ASEStarChartVisualiser/Services/CameraNavigationService.cs` | Keyboard camera pan, rotate, and zoom calculations. |
| `ASEStarChart2026.Tests/` | 46 MSTest cases for the catalogue, naming, spectral parsing, and label selection. |

## Controls

| Input | Action |
|---|---|
| Ctrl + left drag | Rotate the chart |
| Shift + left drag | Pan |
| Alt + left drag / mouse wheel | Zoom |
| Arrow keys | Scan / rotate |
| W / S | Move forward / back |
| A / D | Pan left / right |
| Q / E | Pan up / down |
| + / − | Zoom in / out |
| Home | Reset the view |
| Catalogue row | Show the selected star's details (read-only) |

## Data source and licence

`01Assignment1_AIprogramming_3DstarChart/ASEStarChart2026/Data/bigstarchart.csv`
is the unchanged tutor-supplied 2,000-row HYG subset. Its SHA-256 is:

```text
3CD17F94FBFED5BF0E7D48A92EBB2DD1DC41D1CEC7116518C27EBF1BDE5332F2
```

The HYG Database is licensed under
[CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/). Field
definitions are in the
[HYG documentation](https://github.com/astronexus/HYG-Database/blob/main/hyg/README.md).

## AI system and approach

The project is being developed with AI assistance: GitHub Copilot in VS Code and
an OpenCode implementation agent for delegated coding tasks. Every important AI
interaction is captured in [AI_programming_log.md](AI_programming_log.md), and
astronomy research is in [AI_domainExpert_log.md](AI_domainExpert_log.md).

I reviewed the generated code, ran the Release build and tests, inspected the
running WPF application, and requested corrections where the AI output was
incomplete or unsuitable. The logs distinguish delegated AI work from direct
developer corrections; no missing prompts or responses have been invented.

## Current evidence status

| Item | Status |
|---|---|
| Feature 1 code | Implemented and merged into `main` |
| Feature 1 tests | 27 passing |
| Feature 2 code | Implemented on `feature2-visualising-star-chart` |
| Feature 2 tests | 19 additional tests, 46 total |
| Feature 2 commits/PR | Local commits created; push/PR pending |
| AI programming log | Written in the repository root |
| AI domain-expert log | Written in the repository root |
| YouTube demo | TODO |
| Google Demo Form | TODO |
| MyBeckett submission | TODO |

## Assignment 2: BOOSE Programming Language interpreter

Assignment 2 is outside the current Feature 1/2 implementation. The BOOSE
specification, interfaces, and example programs must be used when that component
is started.

---

# Submitting Assignments

This applies to **both** assignments.

**You MUST do all of these steps or you may lose marks.** See the assignment
specification for the official requirements.

### GitHub Classroom

All code must be in the ASE Classroom50 repository. Do not commit after the
deadline.

### YouTube demonstration

Record a demonstration with a microphone, explaining the code. Upload it as
**Unlisted** and put the link in this README and the Google Form.

### myBeckett

Submit:

- the GitHub repository link;
- the YouTube demonstration link;
- the full source code directory;
- any other information requested in the assessment submission area.

The myBeckett submission records the official hand-in time.

### Academic integrity

Cite and reference all sources, including generative AI tools. Declare AI use in
the demonstration. Keep draft versions as evidence of the development journey.

[University's Flexible Submission Policy](https://drive.google.com/file/d/108-9vWaaakjDZKFBI6SffSGaSzmYbNJk/view?usp=sharing)

[University's Extenuating Circumstances Policy](https://www.leedsbeckett.ac.uk/student-information/exams-assessments-and-awards/mitigation-and-extenuating-circumstances/)
