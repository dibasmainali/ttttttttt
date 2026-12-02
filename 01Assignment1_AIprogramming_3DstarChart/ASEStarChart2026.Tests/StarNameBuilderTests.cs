using ASEStarChart2026.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ASEStarChart2026.Tests;

/// <summary>
/// Verifies that <see cref="StarNameBuilder"/> follows the documented naming
/// precedence and translates Bayer, Flamsteed, and constellation values.
/// </summary>
[TestClass]
public sealed class StarNameBuilderTests
{
    private readonly StarNameBuilder _builder = new();

    /// <summary>
    /// "Alp-Cen" should become "Alpha Centauri", not "Alpha Cen Centauri".
    /// </summary>
    [TestMethod]
    public void BayerDesignationTranslatesGreekLetterAndConstellation()
    {
        Assert.AreEqual(
            "Alpha Centauri",
            Build(bayer: "Alp-Cen", constellation: "Cen"));
    }

    /// <summary>
    /// A component number after the Greek letter must be preserved.
    /// </summary>
    [TestMethod]
    public void BayerDesignationKeepsComponentNumber()
    {
        Assert.AreEqual(
            "Alpha 2 Centauri",
            Build(bayer: "Alp-2", constellation: "Cen"));
    }

    /// <summary>
    /// Some exports attach the component number directly to the abbreviation;
    /// both "Alp-2" and "Alp2" should produce the same readable name.
    /// </summary>
    [TestMethod]
    public void BayerComponentNumberAttachedToGreekTokenIsHandled()
    {
        Assert.AreEqual(
            "Alpha 2 Centauri",
            Build(bayer: "Alp2", constellation: "Cen"));
    }

    /// <summary>
    /// A Flamsteed number uses the Latin genitive of the constellation.
    /// </summary>
    [TestMethod]
    public void FlamsteedNumberUsesConstellationGenitive()
    {
        Assert.AreEqual(
            "61 Cygni",
            Build(flamsteed: "61", constellation: "Cyg"));
    }

    /// <summary>
    /// Gliese values are already readable and should not be rewritten.
    /// </summary>
    [TestMethod]
    public void GlieseValueIsKeptAsSupplied()
    {
        Assert.AreEqual(
            "Gl 551",
            Build(gliese: "Gl 551", constellation: "Cen"));
    }

    /// <summary>
    /// HD and HIP values need their catalogue prefixes.
    /// </summary>
    [TestMethod]
    public void HdAndHipNumbersReceiveCataloguePrefixes()
    {
        Assert.AreEqual("HD 12345", Build(hd: "12345", constellation: "Cyg"));
        Assert.AreEqual("HIP 67890", Build(hip: "67890", constellation: "Cyg"));
    }

    /// <summary>
    /// The first rule in the precedence list must win when every field exists.
    /// </summary>
    [TestMethod]
    public void BayerWinsOverEveryOtherCatalogueValue()
    {
        string name = Build(
            bayer: "Alp",
            flamsteed: "61",
            gliese: "Gl 1",
            hd: "123",
            hip: "456",
            bf: "BF",
            constellation: "Cyg");

        Assert.AreEqual("Alpha Cygni", name);
    }

    /// <summary>
    /// Removing the higher-priority fields one at a time should reveal the next
    /// rule in the documented order.
    /// </summary>
    [TestMethod]
    public void NamingFallsBackThroughFlamsteedGlieseHdHipAndBf()
    {
        Assert.AreEqual(
            "61 Cygni",
            Build(
                flamsteed: "61",
                gliese: "Gl 1",
                hd: "123",
                hip: "456",
                bf: "BF",
                constellation: "Cyg"));

        Assert.AreEqual(
            "Gl 1",
            Build(
                gliese: "Gl 1",
                hd: "123",
                hip: "456",
                bf: "BF",
                constellation: "Cyg"));

        Assert.AreEqual(
            "HD 123",
            Build(hd: "123", hip: "456", bf: "BF", constellation: "Cyg"));

        Assert.AreEqual(
            "HIP 456",
            Build(hip: "456", bf: "BF", constellation: "Cyg"));

        Assert.AreEqual(
            "BF",
            Build(bf: "BF", constellation: "Cyg"));
    }

    /// <summary>
    /// A completely anonymous star still needs a stable, unique-looking name.
    /// </summary>
    [TestMethod]
    public void MissingFieldsFallBackToHygIdentifier()
    {
        Assert.AreEqual(
            "HYG 987654",
            _builder.BuildCatalogueName(
                987_654,
                null,
                null,
                null,
                null,
                null,
                null,
                null));
    }

    /// <summary>
    /// Unknown or absent constellation codes must not throw; the builder should
    /// return the raw code or omit the constellation suffix.
    /// </summary>
    [TestMethod]
    public void UnknownOrMissingConstellationDegradesGracefully()
    {
        Assert.AreEqual("Alpha Xyz", Build(bayer: "Alp", constellation: "Xyz"));
        Assert.AreEqual("61", Build(flamsteed: "61", constellation: null));
    }

    /// <summary>
    /// A handful of well-known constellation codes should translate to their
    /// Latin genitives, including multi-word names.
    /// </summary>
    [TestMethod]
    public void ConstellationCodesTranslateToLatinGenitives()
    {
        Assert.AreEqual("Alpha Cygni", Build(bayer: "Alp", constellation: "Cyg"));
        Assert.AreEqual("Alpha Centauri", Build(bayer: "Alp", constellation: "Cen"));
        Assert.AreEqual(
            "Alpha Ursae Majoris",
            Build(bayer: "Alp", constellation: "UMa"));
        Assert.AreEqual("Alpha Crucis", Build(bayer: "Alp", constellation: "Cru"));
    }

    /// <summary>
    /// Calls the builder with a fixed id and only the fields relevant to a test.
    /// </summary>
    private string Build(
        string? bayer = null,
        string? flamsteed = null,
        string? gliese = null,
        string? hd = null,
        string? hip = null,
        string? bf = null,
        string? constellation = null)
    {
        return _builder.BuildCatalogueName(
            1,
            bayer,
            flamsteed,
            gliese,
            hd,
            hip,
            bf,
            constellation);
    }
}
