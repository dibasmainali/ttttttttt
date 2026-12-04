using ASEStarChart2026.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ASEStarChart2026.Tests;

/// <summary>
/// Verifies that <see cref="SpectralClassParser"/> maps catalogue spectral text
/// to the colour groups used by the 3D visualiser.
/// </summary>
[TestClass]
public sealed class SpectralClassParserTests
{
    /// <summary>
    /// Class O is the hottest group and must map to O.
    /// </summary>
    [TestMethod]
    public void ClassOMapsToGroupO()
    {
        Assert.AreEqual(SpectralClassGroup.O, SpectralClassParser.Parse("O5V"));
    }

    /// <summary>
    /// Class B must map to B.
    /// </summary>
    [TestMethod]
    public void ClassBMapsToGroupB()
    {
        Assert.AreEqual(SpectralClassGroup.B, SpectralClassParser.Parse("B8Ia"));
    }

    /// <summary>
    /// Class A must map to A.
    /// </summary>
    [TestMethod]
    public void ClassAMapsToGroupA()
    {
        Assert.AreEqual(SpectralClassGroup.A, SpectralClassParser.Parse("A0V"));
    }

    /// <summary>
    /// Class F must map to F.
    /// </summary>
    [TestMethod]
    public void ClassFMapsToGroupF()
    {
        Assert.AreEqual(SpectralClassGroup.F, SpectralClassParser.Parse("F5IV"));
    }

    /// <summary>
    /// Class G must map to G. The Sun is a G2V star.
    /// </summary>
    [TestMethod]
    public void ClassGMapsToGroupG()
    {
        Assert.AreEqual(SpectralClassGroup.G, SpectralClassParser.Parse("G2V"));
    }

    /// <summary>
    /// Class K must map to K.
    /// </summary>
    [TestMethod]
    public void ClassKMapsToGroupK()
    {
        Assert.AreEqual(SpectralClassGroup.K, SpectralClassParser.Parse("K3III"));
    }

    /// <summary>
    /// Class M must map to M.
    /// </summary>
    [TestMethod]
    public void ClassMMapsToGroupM()
    {
        Assert.AreEqual(SpectralClassGroup.M, SpectralClassParser.Parse("M5Ve"));
    }

    /// <summary>
    /// Lower-case catalogue text such as "g2v" is valid and must be treated the
    /// same as "G2V".
    /// </summary>
    [TestMethod]
    public void LowercaseTextIsAccepted()
    {
        Assert.AreEqual(SpectralClassGroup.G, SpectralClassParser.Parse("g2v"));
        Assert.AreEqual(SpectralClassGroup.M, SpectralClassParser.Parse("m5ve"));
    }

    /// <summary>
    /// Leading and trailing whitespace must not hide the class letter.
    /// </summary>
    [TestMethod]
    public void SurroundingWhitespaceIsIgnored()
    {
        Assert.AreEqual(SpectralClassGroup.K, SpectralClassParser.Parse("  K3III  "));
    }

    /// <summary>
    /// A spectral class that starts with D identifies a white dwarf, for
    /// example "DA" or "DZ".
    /// </summary>
    [TestMethod]
    public void WhiteDwarfClassesMapToWhiteDwarfGroup()
    {
        Assert.AreEqual(
            SpectralClassGroup.WhiteDwarf,
            SpectralClassParser.Parse("DA"));
        Assert.AreEqual(
            SpectralClassGroup.WhiteDwarf,
            SpectralClassParser.Parse("DZ"));
    }

    /// <summary>
    /// Missing or blank catalogue values fall back to Unknown instead of
    /// throwing.
    /// </summary>
    [TestMethod]
    public void BlankTextMapsToUnknown()
    {
        Assert.AreEqual(SpectralClassGroup.Unknown, SpectralClassParser.Parse(null));
        Assert.AreEqual(SpectralClassGroup.Unknown, SpectralClassParser.Parse(string.Empty));
        Assert.AreEqual(SpectralClassGroup.Unknown, SpectralClassParser.Parse("   "));
    }

    /// <summary>
    /// Text that does not start with a recognised class letter is Unknown.
    /// </summary>
    [TestMethod]
    public void UnrecognisedTextMapsToUnknown()
    {
        Assert.AreEqual(SpectralClassGroup.Unknown, SpectralClassParser.Parse("X7"));
        Assert.AreEqual(SpectralClassGroup.Unknown, SpectralClassParser.Parse("123"));
    }
}
