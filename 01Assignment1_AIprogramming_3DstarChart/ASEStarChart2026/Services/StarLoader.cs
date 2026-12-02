using ASEStarChart2026.Models;

namespace ASEStarChart2026.Services;

/// <summary>
/// Small service that gives the application one entry point for loading the
/// star catalogue.
/// </summary>
/// <remarks>
/// The parsing rules live in <see cref="StarCollection"/>. Keeping this service
/// thin means the console app does not need to know how the CSV is decoded, and
/// a future feature can replace or extend loading without changing callers.
/// </remarks>
public sealed class StarLoader
{
    /// <summary>
    /// Loads all stars from the supplied HYG-format CSV file.
    /// </summary>
    /// <param name="filePath">The full or relative path to the CSV file.</param>
    /// <param name="minimumStarCount">
    /// The smallest acceptable number of stars. Zero disables the check so small
    /// test fixtures still work; the console app passes 2,000.
    /// </param>
    /// <returns>A populated <see cref="StarCollection"/>.</returns>
    /// <exception cref="FileNotFoundException">
    /// Thrown when the file does not exist.
    /// </exception>
    /// <exception cref="FormatException">
    /// Thrown when the file has an invalid header or no valid star records.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when fewer than <paramref name="minimumStarCount"/> stars were
    /// loaded.
    /// </exception>
    public StarCollection LoadStars(string filePath, int minimumStarCount = 0) =>
        StarCollection.LoadFromCsv(filePath, minimumStarCount);
}
