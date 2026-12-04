using System.Windows.Media;

namespace ASEStarChartVisualiser.Visualisation;

/// <summary>
/// One row in the spectral-class legend.
/// </summary>
/// <remarks>
/// The legend is data-driven so that its text and swatch colour cannot drift
/// away from the colours used to draw the stars. The item is immutable: the
/// label and the (frozen) brush are both supplied when the item is created.
/// </remarks>
public sealed class SpectralLegendItem
{
    /// <summary>
    /// Creates a legend row.
    /// </summary>
    /// <param name="label">
    /// The text shown next to the swatch, for example <c>G · yellow</c>.
    /// </param>
    /// <param name="swatch">
    /// The brush used to fill the swatch ellipse. Callers should pass a frozen
    /// brush so it can be shared safely across the UI.
    /// </param>
    public SpectralLegendItem(string label, Brush swatch)
    {
        Label = label;
        Swatch = swatch;
    }

    /// <summary>
    /// Gets the human-readable legend text.
    /// </summary>
    public string Label { get; }

    /// <summary>
    /// Gets the brush that shows the spectral colour.
    /// </summary>
    public Brush Swatch { get; }
}
