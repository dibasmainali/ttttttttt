using ASEStarChart2026.Models;
using ASEStarChart2026.Services;

// These ids are stable HYG identifiers for the three demonstration stars. Using
// named constants keeps the example lookup readable and avoids unexplained
// numbers in the console output code.
const int SolId = 0;
const int ProximaCentauriId = 70666;
const int Cygnus61Id = 103_879;

// Feature 1 requires at least 2,000 real stars. The loader enforces this at
// runtime rather than relying only on the test suite.
const int MinimumStars = 2_000;

string cataloguePath = Path.Combine(
    AppContext.BaseDirectory,
    "Data",
    "bigstarchart.csv");

try
{
    StarCollection stars = new StarLoader().LoadStars(cataloguePath, MinimumStars);

    Console.WriteLine($"Loaded stars: {stars.Count:N0}");
    Console.WriteLine($"Skipped rows: {stars.SkippedRows:N0}");
    Console.WriteLine(
        $"Stars with proper names: {stars.GetStarsWithProperNames().Count():N0}");

    Console.WriteLine();
    PrintStar("Sol", stars.FindById(SolId));
    PrintStar("Proxima Centauri", stars.FindById(ProximaCentauriId));
    PrintStar("61 Cygni", stars.FindById(Cygnus61Id));
}
catch (Exception ex) when (
    ex is IOException
        or UnauthorizedAccessException
        or FormatException
        or InvalidOperationException)
{
    // A missing file, permission problem, malformed catalogue, or catalogue
    // with too few stars should produce a clear message rather than an
    // unhandled exception.
    Console.Error.WriteLine($"Could not load the star catalogue: {ex.Message}");
    return 1;
}

return 0;

static void PrintStar(string label, Star? star)
{
    if (star is null)
    {
        Console.WriteLine($"{label}: not found in catalogue.");
        return;
    }

    Console.WriteLine(
        $"{label}: display='{star.DisplayName}' | " +
        $"catalogue='{star.CatalogueName}' | " +
        $"distance={star.DistanceLy:F2} ly | " +
        $"spectral='{star.SpectralClass}'");
}
