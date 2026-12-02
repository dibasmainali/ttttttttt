namespace ASEStarChart2026.Models;

/// <summary>
/// Represents one star from the HYG star catalogue.
/// </summary>
/// <remarks>
/// The class is immutable-style: all values are supplied through <c>init</c>
/// properties while the object is being created and cannot be changed afterwards.
/// Positions (<see cref="X"/>, <see cref="Y"/>, <see cref="Z"/>) and
/// <see cref="DistanceLy"/> are stored in light-years so that a future 3D view
/// can use them without converting units again.
/// </remarks>
public sealed class Star
{
    /// <summary>
    /// Gets the HYG catalogue identifier. This is the unique row number used by
    /// the source CSV and is also the final fallback for display names.
    /// </summary>
    public int Id { get; init; }

    /// <summary>
    /// Gets the star's traditional or proper name, for example <c>Sol</c> or
    /// <c>Proxima Centauri</c>. Empty when the catalogue has no proper name.
    /// </summary>
    public string ProperName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the generated catalogue designation, for example <c>61 Cygni</c>,
    /// <c>Gl 551</c>, or <c>HYG 103879</c>.
    /// </summary>
    public string CatalogueName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the spectral classification text from the catalogue, for example
    /// <c>G2V</c> or <c>M5Ve</c>. The text is kept exactly as supplied.
    /// </summary>
    public string SpectralClass { get; init; } = string.Empty;

    /// <summary>
    /// Gets the three-letter IAU constellation code from the catalogue, for
    /// example <c>Cyg</c> for Cygnus. Empty when the catalogue does not list one.
    /// </summary>
    public string Constellation { get; init; } = string.Empty;

    /// <summary>
    /// Gets the star's X position in light-years, measured from the Sun.
    /// </summary>
    public double X { get; init; }

    /// <summary>
    /// Gets the star's Y position in light-years, measured from the Sun.
    /// </summary>
    public double Y { get; init; }

    /// <summary>
    /// Gets the star's Z position in light-years, measured from the Sun.
    /// </summary>
    public double Z { get; init; }

    /// <summary>
    /// Gets the distance from the Sun in light-years. When the catalogue distance
    /// is missing or marked as unknown, this is calculated from
    /// <see cref="X"/>, <see cref="Y"/>, and <see cref="Z"/> instead.
    /// </summary>
    public double DistanceLy { get; init; }

    /// <summary>
    /// Gets the apparent visual magnitude. Lower numbers are brighter; for
    /// example the Sun is about -26.7 and a faint naked-eye star is about +6.
    /// </summary>
    public double Magnitude { get; init; }

    /// <summary>
    /// Gets a value indicating whether this star has a non-blank proper name.
    /// </summary>
    public bool HasProperName => !string.IsNullOrWhiteSpace(ProperName);

    /// <summary>
    /// Gets the name that should be shown to a user. The proper name is preferred
    /// when one exists; otherwise the generated catalogue name is used.
    /// </summary>
    public string DisplayName => HasProperName ? ProperName : CatalogueName;
}
