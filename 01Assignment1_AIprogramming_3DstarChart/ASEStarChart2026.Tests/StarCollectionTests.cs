using System.Text;
using ASEStarChart2026.Models;
using ASEStarChart2026.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ASEStarChart2026.Tests;

/// <summary>
/// Verifies CSV loading, unit conversion, name generation, and search behaviour
/// for <see cref="StarCollection"/>.
/// </summary>
[TestClass]
public sealed class StarCollectionTests
{
    private const double CoordinateTolerance = 1e-6;
    private const double DistanceTolerance = 0.1;

    /// <summary>
    /// Confirms that the tutor-supplied catalogue loads every row and that the
    /// named/unnamed split matches the raw file.
    /// </summary>
    [TestMethod]
    public void TutorCatalogueLoadsExactlyTwoThousandStars()
    {
        // Pass the assignment minimum explicitly so this test documents the
        // runtime requirement as well as the data count.
        StarCollection catalogue = LoadTutorCatalogue(2_000);

        Assert.AreEqual(2_000, catalogue.Count);
        Assert.AreEqual(0, catalogue.SkippedRows);
        Assert.AreEqual(88, catalogue.GetStarsWithProperNames().Count());
        Assert.AreEqual(1_912, catalogue.GetStarsWithoutProperNames().Count());
    }

    /// <summary>
    /// The loader must enforce the requested minimum at runtime, not only in
    /// tests. A one-star fixture loaded with a minimum of two must fail with a
    /// message that states the loaded and required counts.
    /// </summary>
    [TestMethod]
    public void LoadingFewerThanMinimumStarsThrowsInvalidOperationException()
    {
        using var file = new TemporaryCsvFile("id,x,y,z\n1,0,0,0\n");

        InvalidOperationException error = Assert.ThrowsExactly<InvalidOperationException>(
            () => StarCollection.LoadFromCsv(file.Path, minimumStarCount: 2));

        StringAssert.Contains(error.Message, "contains 1 star");
        StringAssert.Contains(error.Message, "required minimum is 2");
    }

    /// <summary>
    /// Sol is HYG id 0 and is one of the 88 stars with a proper name.
    /// </summary>
    [TestMethod]
    public void SolHasProperNameAndIdentifierZero()
    {
        StarCollection catalogue = LoadTutorCatalogue();

        Star? sol = catalogue.FindById(0);

        Assert.IsNotNull(sol);
        Assert.AreEqual("Sol", sol!.ProperName);
        Assert.AreEqual("Sol", sol.DisplayName);
        Assert.IsTrue(sol.HasProperName);
    }

    /// <summary>
    /// Proxima Centauri's catalogue distance is 1.2959 parsecs, which is about
    /// 4.23 light-years.
    /// </summary>
    [TestMethod]
    public void ProximaCentauriDistanceIsAboutFourPointTwoLightYears()
    {
        StarCollection catalogue = LoadTutorCatalogue();

        Star? proxima = catalogue.FindById(70_666);

        Assert.IsNotNull(proxima);
        Assert.AreEqual(4.2, proxima!.DistanceLy, DistanceTolerance);
    }

    /// <summary>
    /// HYG id 103879 has no proper name. Its Flamsteed number and constellation
    /// should produce the catalogue name "61 Cygni".
    /// </summary>
    [TestMethod]
    public void Star103879WithoutProperNameIsNamed61Cygni()
    {
        StarCollection catalogue = LoadTutorCatalogue();

        Star? cygni = catalogue.FindById(103_879);

        Assert.IsNotNull(cygni);
        Assert.IsFalse(cygni!.HasProperName);
        Assert.AreEqual("61 Cygni", cygni.CatalogueName);
        Assert.AreEqual("61 Cygni", cygni.DisplayName);
    }

    /// <summary>
    /// Columns are located by header name, so reordering the CSV columns must
    /// not change the parsed values.
    /// </summary>
    [TestMethod]
    public void CsvHeaderCanBeReordered()
    {
        const string csv =
            "spect,z,proper,id,y,x,dist,mag,flam,con\n" +
            "G2V,0,\"Sirius, Example\",42,0,1,1,2.4,61,Cyg\n";

        using var file = new TemporaryCsvFile(csv);
        Star star = AssertSingle(StarCollection.LoadFromCsv(file.Path));

        Assert.AreEqual(42, star.Id);
        Assert.AreEqual("Sirius, Example", star.ProperName);
        Assert.AreEqual("61 Cygni", star.CatalogueName);
        Assert.AreEqual("G2V", star.SpectralClass);
        Assert.AreEqual("Cyg", star.Constellation);
        Assert.AreEqual(2.4, star.Magnitude, CoordinateTolerance);
    }

    /// <summary>
    /// A quoted field may contain commas, and a doubled quote represents one
    /// literal quote character.
    /// </summary>
    [TestMethod]
    public void QuotedFieldsSupportCommasAndEscapedQuotes()
    {
        const string csv =
            "id,x,y,z,proper,con\n" +
            "1,0,0,0,\"Barnard\"\"s Star, Example\",Oph\n";

        using var file = new TemporaryCsvFile(csv);
        Star star = AssertSingle(StarCollection.LoadFromCsv(file.Path));

        Assert.AreEqual("Barnard\"s Star, Example", star.ProperName);
        Assert.AreEqual("Barnard\"s Star, Example", star.DisplayName);
    }

    /// <summary>
    /// The catalogue stores Cartesian positions and distance in parsecs; the
    /// model must expose them in light-years.
    /// </summary>
    [TestMethod]
    public void CoordinatesAndDistancesAreConvertedFromParsecsToLightYears()
    {
        const string csv = "id,x,y,z,dist\n7,1,2,2,2\n";

        using var file = new TemporaryCsvFile(csv);
        Star star = AssertSingle(StarCollection.LoadFromCsv(file.Path));

        Assert.AreEqual(
            StarCollection.LightYearsPerParsec,
            star.X,
            CoordinateTolerance);
        Assert.AreEqual(
            2 * StarCollection.LightYearsPerParsec,
            star.Y,
            CoordinateTolerance);
        Assert.AreEqual(
            2 * StarCollection.LightYearsPerParsec,
            star.Z,
            CoordinateTolerance);
        Assert.AreEqual(
            2 * StarCollection.LightYearsPerParsec,
            star.DistanceLy,
            CoordinateTolerance);
    }

    /// <summary>
    /// HYG uses 100000 as an unknown-distance marker. Blank, negative, and
    /// sentinel values should all fall back to sqrt(x^2 + y^2 + z^2).
    /// </summary>
    [TestMethod]
    public void MissingOrUnusableDistanceFallsBackToCartesianDistance()
    {
        // x=1, y=2, z=2 means the Cartesian distance is 3 parsecs.
        double expectedDistanceLy = 3 * StarCollection.LightYearsPerParsec;

        foreach (string distance in new[] { string.Empty, "-1", "100000" })
        {
            string csv = $"id,x,y,z,dist\n101,1,2,2,{distance}\n";
            using var file = new TemporaryCsvFile(csv);
            Star star = AssertSingle(StarCollection.LoadFromCsv(file.Path));

            Assert.AreEqual(
                expectedDistanceLy,
                star.DistanceLy,
                CoordinateTolerance,
                $"Distance value '{distance}' should use the Cartesian fallback.");
        }
    }

    /// <summary>
    /// Only id, x, y, and z are required. Optional columns may be absent, and
    /// the star should still be loaded with safe defaults.
    /// </summary>
    [TestMethod]
    public void OptionalColumnsMayBeMissing()
    {
        const string csv = "id,x,y,z\n1,0,0,0\n";

        using var file = new TemporaryCsvFile(csv);
        Star star = AssertSingle(StarCollection.LoadFromCsv(file.Path));

        Assert.AreEqual(string.Empty, star.ProperName);
        Assert.AreEqual(string.Empty, star.SpectralClass);
        Assert.AreEqual(string.Empty, star.Constellation);
        Assert.AreEqual("HYG 1", star.CatalogueName);
        Assert.AreEqual(0d, star.Magnitude, CoordinateTolerance);
    }

    /// <summary>
    /// A missing required column should fail immediately with a message that
    /// names the column, rather than silently loading incomplete stars.
    /// </summary>
    [TestMethod]
    public void MissingRequiredColumnThrowsFormatExceptionWithColumnName()
    {
        using var file = new TemporaryCsvFile("id,x,y\n1,0,0\n");

        FormatException error = Assert.ThrowsExactly<FormatException>(
            () => StarCollection.LoadFromCsv(file.Path));

        StringAssert.Contains(error.Message, "'z'");
    }

    /// <summary>
    /// Duplicate column names make it ambiguous which value to read, so the
    /// header is rejected.
    /// </summary>
    [TestMethod]
    public void DuplicateHeaderThrowsFormatException()
    {
        using var file = new TemporaryCsvFile("id,id,x,y,z\n1,2,0,0,0\n");

        FormatException error = Assert.ThrowsExactly<FormatException>(
            () => StarCollection.LoadFromCsv(file.Path));

        StringAssert.Contains(error.Message, "duplicate");
    }

    /// <summary>
    /// Search should match proper names, ids, spectral classes, and
    /// constellation codes without caring about letter case.
    /// </summary>
    [TestMethod]
    public void SearchMatchesNameIdentifierSpectralClassAndConstellation()
    {
        const string csv =
            "id,x,y,z,proper,spect,con\n" +
            "1,0,0,0,Alpha Test,G2V,Cyg\n" +
            "2,0,0,0,,M5Ve,Ori\n";

        using var file = new TemporaryCsvFile(csv);
        StarCollection catalogue = StarCollection.LoadFromCsv(file.Path);

        Assert.AreEqual(1, catalogue.Search("Alpha Test").Single().Id);
        Assert.AreEqual(1, catalogue.Search("1").Single().Id);
        Assert.AreEqual(2, catalogue.Search("M5Ve").Single().Id);
        Assert.AreEqual(2, catalogue.Search("oRi").Single().Id);
    }

    /// <summary>
    /// Blank lines are ignored, while a malformed row is counted and the rest of
    /// the file still loads.
    /// </summary>
    [TestMethod]
    public void BlankLinesAreIgnoredAndMalformedRowsAreCounted()
    {
        const string csv =
            "id,x,y,z\n" +
            "1,0,0,0\n" +
            "\n" +
            "not-a-number,0,0,0\n" +
            "2,1,1,1\n";

        using var file = new TemporaryCsvFile(csv);
        StarCollection catalogue = StarCollection.LoadFromCsv(file.Path);

        Assert.AreEqual(2, catalogue.Count);
        Assert.AreEqual(1, catalogue.SkippedRows);
    }

    /// <summary>
    /// A file with no usable data rows is not a valid catalogue.
    /// </summary>
    [TestMethod]
    public void CatalogueWithNoValidRowsThrowsFormatException()
    {
        using var file = new TemporaryCsvFile("id,x,y,z\nbad,0,0,0\n");

        FormatException error = Assert.ThrowsExactly<FormatException>(
            () => StarCollection.LoadFromCsv(file.Path));

        StringAssert.Contains(error.Message, "no valid star records");
    }

    /// <summary>
    /// A UTF-8 byte-order mark must not become part of the first header name.
    /// </summary>
    [TestMethod]
    public void Utf8ByteOrderMarkIsAccepted()
    {
        using var file = new TemporaryCsvFile("id,x,y,z\n1,0,0,0\n", withBom: true);

        StarCollection catalogue = StarCollection.LoadFromCsv(file.Path);

        Assert.AreEqual(1, catalogue.Count);
    }

    /// <summary>
    /// Loads the tutor-supplied CSV from the test output directory.
    /// </summary>
    /// <param name="minimumStarCount">
    /// An optional runtime minimum. The default of zero lets tests that only
    /// need the real catalogue ignore the assignment-wide count check.
    /// </param>
    private static StarCollection LoadTutorCatalogue(int minimumStarCount = 0)
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "bigstarchart.csv");

        return new StarLoader().LoadStars(path, minimumStarCount);
    }

    /// <summary>
    /// Asserts that a catalogue contains exactly one star and returns it.
    /// </summary>
    private static Star AssertSingle(StarCollection catalogue)
    {
        Assert.AreEqual(1, catalogue.Count);
        return catalogue.Stars[0];
    }

    /// <summary>
    /// Creates a temporary CSV file and deletes it when the test finishes.
    /// </summary>
    private sealed class TemporaryCsvFile : IDisposable
    {
        /// <summary>
        /// Gets the path of the temporary file.
        /// </summary>
        public string Path { get; }

        /// <summary>
        /// Writes <paramref name="content"/> to a unique file in the temp folder.
        /// </summary>
        /// <param name="content">The CSV text to write.</param>
        /// <param name="withBom">
        /// When true, writes a UTF-8 byte-order mark before the content.
        /// </param>
        public TemporaryCsvFile(string content, bool withBom = false)
        {
            Path = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                $"ase-star-chart-{Guid.NewGuid():N}.csv");

            File.WriteAllText(Path, content, new UTF8Encoding(withBom));
        }

        /// <summary>
        /// Deletes the temporary file if it still exists.
        /// </summary>
        public void Dispose()
        {
            if (File.Exists(Path))
            {
                File.Delete(Path);
            }
        }
    }
}
