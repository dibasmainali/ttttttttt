using ASEStarChart2026.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ASEStarChart2026.Tests;

/// <summary>
/// Verifies the label policy implemented by <see cref="StarLabelSelector"/>:
/// every named star is labelled, unnamed stars are capped and sorted, and the
/// result never contains duplicates.
/// </summary>
[TestClass]
public sealed class StarLabelSelectorTests
{
    private readonly StarLabelSelector _selector = new();

    /// <summary>
    /// Switching labels off must return an empty list even when visible stars
    /// are supplied.
    /// </summary>
    [TestMethod]
    public void ShowLabelsFalseReturnsEmptyList()
    {
        var stars = new[]
        {
            CreateStar(1, "Sol", 0),
            CreateStar(2, string.Empty, 4)
        };

        IReadOnlyList<Star> labels = _selector.SelectLabels(stars, showLabels: false);

        Assert.AreEqual(0, labels.Count);
    }

    /// <summary>
    /// Every star with a proper name must be labelled, regardless of how small
    /// the unnamed limit is.
    /// </summary>
    [TestMethod]
    public void AllNamedStarsAreIncluded()
    {
        var stars = new[]
        {
            CreateStar(1, "Sol", 0),
            CreateStar(2, "Sirius", 8.6),
            CreateStar(3, "Vega", 25),
            CreateStar(4, string.Empty, 2),
            CreateStar(5, string.Empty, 3)
        };

        IReadOnlyList<Star> labels = _selector.SelectLabels(
            stars,
            showLabels: true,
            maxUnnamedLabels: 0);

        CollectionAssert.AreEquivalent(
            new[] { 1, 2, 3 },
            labels.Select(star => star.Id).ToArray());
    }

    /// <summary>
    /// The number of unnamed stars that receive a label must not exceed the
    /// requested limit.
    /// </summary>
    [TestMethod]
    public void UnnamedLabelLimitIsRespected()
    {
        var stars = new[]
        {
            CreateStar(1, string.Empty, 1),
            CreateStar(2, string.Empty, 2),
            CreateStar(3, string.Empty, 3),
            CreateStar(4, string.Empty, 4),
            CreateStar(5, string.Empty, 5)
        };

        IReadOnlyList<Star> labels = _selector.SelectLabels(
            stars,
            showLabels: true,
            maxUnnamedLabels: 2);

        Assert.AreEqual(2, labels.Count);
    }

    /// <summary>
    /// Unnamed stars are chosen from nearest to farthest. When two stars have
    /// the same distance, the lower HYG id comes first so the result is stable.
    /// </summary>
    [TestMethod]
    public void UnnamedStarsAreOrderedByDistanceThenId()
    {
        var stars = new[]
        {
            CreateStar(5, string.Empty, 5),
            CreateStar(2, string.Empty, 5),
            CreateStar(9, string.Empty, 1)
        };

        IReadOnlyList<Star> labels = _selector.SelectLabels(
            stars,
            showLabels: true,
            maxUnnamedLabels: 10);

        CollectionAssert.AreEqual(
            new[] { 9, 2, 5 },
            labels.Select(star => star.Id).ToArray());
    }

    /// <summary>
    /// Passing the same star twice (for example from two overlapping filters)
    /// must not create two labels for it.
    /// </summary>
    [TestMethod]
    public void DuplicateStarsDoNotProduceDuplicateLabels()
    {
        Star sol = CreateStar(1, "Sol", 0);
        Star nearby = CreateStar(2, string.Empty, 4);

        IReadOnlyList<Star> labels = _selector.SelectLabels(
            new[] { sol, nearby, sol, nearby },
            showLabels: true,
            maxUnnamedLabels: 10);

        Assert.AreEqual(2, labels.Count);
        Assert.AreEqual(
            labels.Count,
            labels.Select(star => star.Id).Distinct().Count());
    }

    /// <summary>
    /// A negative unnamed limit is a caller mistake. Treating it as zero keeps
    /// the method predictable and avoids a negative <c>Take</c> call.
    /// </summary>
    [TestMethod]
    public void NegativeUnnamedLimitIsTreatedAsZero()
    {
        var stars = new[]
        {
            CreateStar(1, string.Empty, 1),
            CreateStar(2, string.Empty, 2)
        };

        IReadOnlyList<Star> labels = _selector.SelectLabels(
            stars,
            showLabels: true,
            maxUnnamedLabels: -5);

        Assert.AreEqual(0, labels.Count);
    }

    /// <summary>
    /// Named stars are listed before unnamed stars, which puts the most useful
    /// reference labels first in the returned sequence.
    /// </summary>
    [TestMethod]
    public void NamedStarsComeBeforeUnnamedStars()
    {
        var stars = new[]
        {
            CreateStar(1, string.Empty, 1),
            CreateStar(2, "Sol", 20)
        };

        IReadOnlyList<Star> labels = _selector.SelectLabels(
            stars,
            showLabels: true,
            maxUnnamedLabels: 10);

        CollectionAssert.AreEqual(
            new[] { 2, 1 },
            labels.Select(star => star.Id).ToArray());
    }

    /// <summary>
    /// Creates a star for a label test. Only the fields used by the selector
    /// are set, which keeps the test data easy to read.
    /// </summary>
    private static Star CreateStar(int id, string properName, double distanceLy)
    {
        return new Star
        {
            Id = id,
            ProperName = properName,
            CatalogueName = $"HYG {id}",
            DistanceLy = distanceLy
        };
    }
}
