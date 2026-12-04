namespace ASEStarChart2026.Models;

/// <summary>
/// Chooses which stars should receive a text label in the 3D view.
/// </summary>
/// <remarks>
/// Labelling every one of the 2,000 catalogue stars would make the chart
/// unreadable, so this class applies a simple, documented policy:
/// every star with a proper name is always labelled, and only a limited number
/// of unnamed stars are labelled. The logic lives in the core project so it can
/// be unit tested without starting WPF.
/// </remarks>
public sealed class StarLabelSelector
{
    /// <summary>
    /// The default maximum number of unnamed stars that receive a label.
    /// </summary>
    public const int DefaultMaximumUnnamedLabels = 80;

    /// <summary>
    /// Selects the labels for the currently visible stars.
    /// </summary>
    /// <param name="visibleStars">
    /// The stars that are currently rendered. Stars hidden by a display filter
    /// must not be passed here, because a label for an invisible star would look
    /// detached.
    /// </param>
    /// <param name="showLabels">
    /// When <c>false</c>, the user has switched labels off and an empty list is
    /// returned.
    /// </param>
    /// <param name="maxUnnamedLabels">
    /// The maximum number of stars without a proper name that may be labelled.
    /// Negative values are treated as zero. Named stars are not limited.
    /// </param>
    /// <returns>
    /// A deterministic list with no duplicate stars. Named stars come first,
    /// followed by the selected unnamed stars; each part is ordered by distance
    /// from the Sun and then by HYG id.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="visibleStars"/> is <c>null</c>.
    /// </exception>
    public IReadOnlyList<Star> SelectLabels(
        IEnumerable<Star> visibleStars,
        bool showLabels,
        int maxUnnamedLabels = DefaultMaximumUnnamedLabels)
    {
        ArgumentNullException.ThrowIfNull(visibleStars);

        // The user has asked for an uncluttered view.
        if (!showLabels)
        {
            return Array.Empty<Star>();
        }

        // A negative limit makes no sense; treat it as "no unnamed labels".
        int unnamedLimit = Math.Max(0, maxUnnamedLabels);

        // Sort first so the output does not depend on the order in which the
        // catalogue happened to load the rows.
        List<Star> orderedStars = visibleStars
            .OrderBy(star => star.DistanceLy)
            .ThenBy(star => star.Id)
            .ToList();

        // A star should only ever receive one label. The HYG id is unique, so
        // use it to drop duplicates even if the caller passed the same star
        // twice (for example when two filters overlap).
        var seenIds = new HashSet<int>();
        var uniqueStars = new List<Star>(orderedStars.Count);
        foreach (Star star in orderedStars)
        {
            if (seenIds.Add(star.Id))
            {
                uniqueStars.Add(star);
            }
        }

        List<Star> namedStars = uniqueStars
            .Where(star => star.HasProperName)
            .ToList();

        List<Star> unnamedStars = uniqueStars
            .Where(star => !star.HasProperName)
            .Take(unnamedLimit)
            .ToList();

        // Named stars are the most useful reference points, so they appear
        // first. The two lists are already ordered deterministically.
        var selectedLabels = new List<Star>(namedStars.Count + unnamedStars.Count);
        selectedLabels.AddRange(namedStars);
        selectedLabels.AddRange(unnamedStars);

        return selectedLabels;
    }
}
