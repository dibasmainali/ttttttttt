using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ASEStarChart2026.Models;
using HelixToolkit.Wpf;

namespace ASEStarChartVisualiser.Visualisation;

/// <summary>
/// Builds the star-shaped billboards that draw the star field.
/// </summary>
/// <remarks>
/// WPF's <see cref="PointsVisual3D"/> draws square screen-space points. To make
/// the chart look like a real star field, this builder uses
/// <see cref="BillboardTextGroupVisual3D"/> with the Unicode star glyph
/// <c>★</c>. Each spectral colour becomes one billboard group, so thousands of
/// stars can be rendered without creating one WPF visual per star.
///
/// A smaller "sparkle" layer is built at the same time. It contains every
/// seventh star, drawn slightly larger and with a translucent brush. The
/// twinkle animator pulses that brush opacity, which gives the field a subtle
/// shimmer without animating thousands of individual visuals.
/// </remarks>
public static class StarPointCloudBuilder
{
    /// <summary>
    /// The default font size of a star glyph. This is a screen-space size, so
    /// stars remain visible as the camera moves.
    /// </summary>
    public const double DefaultStarSize = 13.0;

    /// <summary>
    /// The Unicode five-point star used as the normal star sprite.
    /// </summary>
    public const string StarGlyph = "\u2605";

    /// <summary>
    /// The Unicode four-point sparkle used for the twinkle overlay.
    /// </summary>
    public const string SparkleGlyph = "\u2726";

    private const int SparkleEveryNthStar = 7;
    private const byte SparkleAlpha = 190;

    /// <summary>
    /// Groups the supplied stars by spectral colour and creates the base and
    /// sparkle billboard groups.
    /// </summary>
    /// <param name="stars">The stars that should be drawn.</param>
    /// <param name="starSize">
    /// The screen-space font size of each star glyph. The default is
    /// <see cref="DefaultStarSize"/>.
    /// </param>
    /// <returns>
    /// A <see cref="StarBillboardScene"/> containing one base group and one
    /// sparkle group per spectral colour. Both lists are empty when
    /// <paramref name="stars"/> is empty.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="stars"/> is <c>null</c>.
    /// </exception>
    public static StarBillboardScene Build(
        IEnumerable<Star> stars,
        double starSize = DefaultStarSize)
    {
        ArgumentNullException.ThrowIfNull(stars);

        var baseItemsByGroup =
            new Dictionary<SpectralClassGroup, List<BillboardTextItem>>();
        var sparkleItemsByGroup =
            new Dictionary<SpectralClassGroup, List<BillboardTextItem>>();

        int starIndex = 0;
        foreach (Star star in stars)
        {
            SpectralClassGroup group = SpectralClassParser.Parse(star.SpectralClass);
            var position = new Point3D(star.X, star.Y, star.Z);

            AddItem(baseItemsByGroup, group, StarGlyph, position);

            // Every seventh star gets a second, larger glyph. The animator
            // pulses these groups, which creates a shimmer without creating
            // one animation per star.
            if (starIndex % SparkleEveryNthStar == 0)
            {
                AddItem(sparkleItemsByGroup, group, SparkleGlyph, position);
            }

            starIndex++;
        }

        var baseGroups = CreateGroups(
            baseItemsByGroup,
            starSize,
            alpha: 255,
            freezeBrush: true);

        var sparkleGroups = CreateGroups(
            sparkleItemsByGroup,
            starSize + 3.0,
            SparkleAlpha,
            freezeBrush: false);

        return new StarBillboardScene(baseGroups, sparkleGroups);
    }

    /// <summary>
    /// Adds one billboard item to the correct spectral group.
    /// </summary>
    private static void AddItem(
        Dictionary<SpectralClassGroup, List<BillboardTextItem>> itemsByGroup,
        SpectralClassGroup group,
        string glyph,
        Point3D position)
    {
        if (!itemsByGroup.TryGetValue(group, out List<BillboardTextItem>? items))
        {
            items = new List<BillboardTextItem>();
            itemsByGroup.Add(group, items);
        }

        items.Add(new BillboardTextItem
        {
            Text = glyph,
            Position = position,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        });
    }

    /// <summary>
    /// Creates one billboard visual per spectral group.
    /// </summary>
    private static IReadOnlyList<BillboardTextGroupVisual3D> CreateGroups(
        Dictionary<SpectralClassGroup, List<BillboardTextItem>> itemsByGroup,
        double fontSize,
        byte alpha,
        bool freezeBrush)
    {
        var groups = new List<BillboardTextGroupVisual3D>(itemsByGroup.Count);

        // Ordering by group keeps the generated visual list deterministic.
        foreach ((SpectralClassGroup group, List<BillboardTextItem> items) in
                 itemsByGroup.OrderBy(pair => pair.Key))
        {
            Color colour = SpectralColourMapper.For(group);
            var brush = new SolidColorBrush(
                Color.FromArgb(alpha, colour.R, colour.G, colour.B));

            if (freezeBrush)
            {
                brush.Freeze();
            }

            groups.Add(new BillboardTextGroupVisual3D
            {
                Items = items,
                Foreground = brush,
                Background = Brushes.Transparent,
                BorderBrush = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(0),
                PinWidth = 0,
                PinBrush = Brushes.Transparent,
                FontFamily = new FontFamily("Segoe UI Symbol"),
                FontSize = fontSize,
                HeightFactor = 1.0
            });
        }

        return groups;
    }
}

/// <summary>
/// The two billboard layers that make up the visible star field.
/// </summary>
/// <remarks>
/// The base layer contains every star. The sparkle layer contains a subset of
/// stars drawn with a larger glyph and an animated translucent brush. Keeping
/// them separate means the twinkle effect can be switched off without changing
/// the base star field.
/// </remarks>
public sealed class StarBillboardScene
{
    /// <summary>
    /// Creates a star-field scene.
    /// </summary>
    /// <param name="baseGroups">The full star field, grouped by spectral colour.</param>
    /// <param name="sparkleGroups">The twinkle overlay, grouped by spectral colour.</param>
    public StarBillboardScene(
        IReadOnlyList<BillboardTextGroupVisual3D> baseGroups,
        IReadOnlyList<BillboardTextGroupVisual3D> sparkleGroups)
    {
        BaseGroups = baseGroups;
        SparkleGroups = sparkleGroups;
    }

    /// <summary>
    /// Gets the full star-field groups.
    /// </summary>
    public IReadOnlyList<BillboardTextGroupVisual3D> BaseGroups { get; }

    /// <summary>
    /// Gets the twinkle-overlay groups.
    /// </summary>
    public IReadOnlyList<BillboardTextGroupVisual3D> SparkleGroups { get; }
}
