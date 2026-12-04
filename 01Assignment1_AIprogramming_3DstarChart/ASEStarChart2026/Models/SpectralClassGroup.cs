namespace ASEStarChart2026.Models;

/// <summary>
/// Groups the detailed spectral text from the catalogue (for example
/// <c>G2V</c> or <c>M5Ve</c>) into the small number of categories that the
/// visualiser uses to choose a star's colour.
/// </summary>
/// <remarks>
/// The real Harvard spectral sequence is O, B, A, F, G, K, M: hottest blue
/// stars first, coolest red stars last. White dwarfs are not part of that
/// sequence, so they get their own group. Anything the catalogue cannot
/// classify falls back to <see cref="Unknown"/>.
/// </remarks>
public enum SpectralClassGroup
{
    /// <summary>
    /// The spectral class is missing or does not start with a known letter.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// Class O: very hot, blue stars.
    /// </summary>
    O,

    /// <summary>
    /// Class B: hot, blue-white stars.
    /// </summary>
    B,

    /// <summary>
    /// Class A: white stars.
    /// </summary>
    A,

    /// <summary>
    /// Class F: yellow-white stars.
    /// </summary>
    F,

    /// <summary>
    /// Class G: yellow stars such as the Sun.
    /// </summary>
    G,

    /// <summary>
    /// Class K: orange stars.
    /// </summary>
    K,

    /// <summary>
    /// Class M: cool, red stars.
    /// </summary>
    M,

    /// <summary>
    /// A white dwarf, identified by a spectral class that starts with <c>D</c>.
    /// </summary>
    WhiteDwarf
}

/// <summary>
/// Turns the raw spectral-class text stored in the HYG catalogue into a
/// <see cref="SpectralClassGroup"/>.
/// </summary>
/// <remarks>
/// This is pure, testable logic with no WPF dependency. Keeping it in the core
/// project means both the visualiser and the unit tests use exactly the same
/// rules. The parser only looks at the first letter because the full text also
/// contains luminosity and emission markers (for example <c>G2V</c>), which do
/// not change the displayed colour.
/// </remarks>
public static class SpectralClassParser
{
    /// <summary>
    /// Parses one catalogue spectral-class value.
    /// </summary>
    /// <param name="spectralClass">
    /// The text from the catalogue, for example <c>"G2V"</c>, <c>"m5Ve"</c>,
    /// <c>"DA"</c>, or <c>null</c>/blank when the catalogue has no value.
    /// </param>
    /// <returns>
    /// The matching <see cref="SpectralClassGroup"/>, or
    /// <see cref="SpectralClassGroup.Unknown"/> when the text is blank or starts
    /// with a letter that is not part of the supported sequence.
    /// </returns>
    public static SpectralClassGroup Parse(string? spectralClass)
    {
        // A blank value is common for catalogue rows that were never
        // classified, so it must not throw.
        if (string.IsNullOrWhiteSpace(spectralClass))
        {
            return SpectralClassGroup.Unknown;
        }

        // Trim first so leading spaces do not hide the real first letter.
        string trimmed = spectralClass.Trim();

        // Upper-case the first letter so "g2v" and "G2V" behave the same.
        char firstLetter = char.ToUpperInvariant(trimmed[0]);

        // O/B/A/F/G/K/M are the standard classes; D starts a white-dwarf
        // classification such as "DA" or "DZ".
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
    }
}
