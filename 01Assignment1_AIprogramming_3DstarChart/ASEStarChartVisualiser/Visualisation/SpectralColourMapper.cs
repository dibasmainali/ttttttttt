using System.Windows.Media;
using ASEStarChart2026.Models;

namespace ASEStarChartVisualiser.Visualisation;

/// <summary>
/// Maps a <see cref="SpectralClassGroup"/> to the colour used to draw its stars.
/// </summary>
/// <remarks>
/// The colours follow the common "blue is hot, red is cool" convention for the
/// Harvard spectral sequence. They are deliberately soft pastel tones so that
/// thousands of points on a dark background remain comfortable to look at.
/// </remarks>
public static class SpectralColourMapper
{
    // One reusable Color per group. Reusing them also means the legend and the
    // 3D points always agree, because both call this class.
    private static readonly Color ClassOColour = Color.FromRgb(0x7D, 0xAE, 0xFF);
    private static readonly Color ClassBColour = Color.FromRgb(0xA6, 0xCB, 0xFF);
    private static readonly Color ClassAColour = Color.FromRgb(0xE1, 0xE9, 0xFF);
    private static readonly Color ClassFColour = Color.FromRgb(0xFF, 0xF6, 0xCC);
    private static readonly Color ClassGColour = Color.FromRgb(0xFF, 0xDC, 0x7D);
    private static readonly Color ClassKColour = Color.FromRgb(0xFF, 0xAA, 0x5F);
    private static readonly Color ClassMColour = Color.FromRgb(0xFF, 0x70, 0x66);
    private static readonly Color WhiteDwarfColour = Color.FromRgb(0xA8, 0xF5, 0xFF);
    private static readonly Color UnknownColour = Colors.White;

    /// <summary>
    /// Returns the display colour for a spectral group.
    /// </summary>
    /// <param name="group">The parsed spectral group.</param>
    /// <returns>The matching <see cref="Color"/>.</returns>
    public static Color For(SpectralClassGroup group)
    {
        return group switch
        {
            SpectralClassGroup.O => ClassOColour,
            SpectralClassGroup.B => ClassBColour,
            SpectralClassGroup.A => ClassAColour,
            SpectralClassGroup.F => ClassFColour,
            SpectralClassGroup.G => ClassGColour,
            SpectralClassGroup.K => ClassKColour,
            SpectralClassGroup.M => ClassMColour,
            SpectralClassGroup.WhiteDwarf => WhiteDwarfColour,
            _ => UnknownColour
        };
    }

    /// <summary>
    /// Returns the display colour for raw catalogue spectral text.
    /// </summary>
    /// <param name="spectralClass">
    /// Text such as <c>G2V</c>. Blank or unrecognised text maps to white.
    /// </param>
    /// <returns>The matching <see cref="Color"/>.</returns>
    public static Color For(string? spectralClass)
    {
        return For(SpectralClassParser.Parse(spectralClass));
    }

    /// <summary>
    /// Creates the rows shown in the spectral-class legend.
    /// </summary>
    /// <remarks>
    /// The legend is generated from <see cref="For(SpectralClassGroup)"/> rather
    /// than from colours written in XAML, so changing a colour here also changes
    /// the legend. The brushes are frozen because the items are immutable and
    /// can be shared safely across the UI thread.
    /// </remarks>
    /// <returns>
    /// The nine legend rows in spectral order, followed by white dwarfs and
    /// unknown classifications.
    /// </returns>
    public static IReadOnlyList<SpectralLegendItem> CreateLegendItems()
    {
        return new[]
        {
            CreateLegendItem(SpectralClassGroup.O, "O · blue"),
            CreateLegendItem(SpectralClassGroup.B, "B · blue-white"),
            CreateLegendItem(SpectralClassGroup.A, "A · white"),
            CreateLegendItem(SpectralClassGroup.F, "F · yellow-white"),
            CreateLegendItem(SpectralClassGroup.G, "G · yellow"),
            CreateLegendItem(SpectralClassGroup.K, "K · orange"),
            CreateLegendItem(SpectralClassGroup.M, "M · red"),
            CreateLegendItem(SpectralClassGroup.WhiteDwarf, "White dwarf · cyan"),
            CreateLegendItem(SpectralClassGroup.Unknown, "Unknown · white")
        };
    }

    /// <summary>
    /// Builds one immutable legend row from a group and its display text.
    /// </summary>
    private static SpectralLegendItem CreateLegendItem(
        SpectralClassGroup group,
        string label)
    {
        var brush = new SolidColorBrush(For(group));

        // A frozen Freezable cannot be changed after creation, which makes it
        // safe to reuse and avoids unnecessary WPF change notifications.
        brush.Freeze();

        return new SpectralLegendItem(label, brush);
    }
}
