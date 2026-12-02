using System.Collections;
using System.Globalization;
using System.Text;
using ASEStarChart2026.Services;

namespace ASEStarChart2026.Models;

/// <summary>
/// Holds every star loaded from the HYG CSV catalogue and provides simple
/// lookup and search operations.
/// </summary>
/// <remarks>
/// Use <see cref="LoadFromCsv"/> to create a populated collection. Parsing is
/// header-based, so the CSV columns may appear in any order. Rows that cannot be
/// parsed are counted in <see cref="SkippedRows"/> instead of stopping the load.
/// </remarks>
public sealed class StarCollection : IEnumerable<Star>
{
    /// <summary>
    /// The number of light-years in one parsec. The HYG catalogue stores
    /// distances and Cartesian positions in parsecs; the application uses
    /// light-years so that a future 3D view has familiar units.
    /// </summary>
    public const double LightYearsPerParsec = 3.26156;

    // HYG uses 100000 as a "distance unknown" marker. Any missing, negative, or
    // sentinel distance is replaced by the Cartesian distance instead.
    private const double UnknownDistanceSentinelParsecs = 100_000d;

    // The catalogue has no magnitude for a few special rows. Zero keeps the
    // model numeric without pretending the star is extremely bright or faint.
    private const double UnknownMagnitude = 0d;

    private static readonly string[] RequiredColumns = { "id", "x", "y", "z" };
    private static readonly StarNameBuilder NameBuilder = new();

    private readonly List<Star> _stars = new();

    // A collection is only created by LoadFromCsv, so the stars list and the
    // skipped-row count always describe the same file load.
    private StarCollection()
    {
    }

    /// <summary>
    /// Gets all successfully loaded stars in file order.
    /// </summary>
    public IReadOnlyList<Star> Stars => _stars;

    /// <summary>
    /// Gets the number of stars that were loaded successfully.
    /// </summary>
    public int Count => _stars.Count;

    /// <summary>
    /// Gets the number of data rows that were ignored because they were
    /// malformed or did not contain usable values for the required columns.
    /// </summary>
    public int SkippedRows { get; private set; }

    /// <summary>
    /// Loads a star catalogue from a HYG-format CSV file.
    /// </summary>
    /// <param name="filePath">The full or relative path to the CSV file.</param>
    /// <param name="minimumStarCount">
    /// The smallest number of stars that makes the catalogue acceptable. The
    /// default of zero disables the check, which keeps small temporary test
    /// fixtures valid. The console app passes 2,000 to enforce the assignment
    /// requirement.
    /// </param>
    /// <returns>A populated, read-only-style <see cref="StarCollection"/>.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="filePath"/> is null, empty, or whitespace.
    /// </exception>
    /// <exception cref="FileNotFoundException">
    /// Thrown when the file does not exist.
    /// </exception>
    /// <exception cref="FormatException">
    /// Thrown when the header is empty, contains duplicate column names, is
    /// missing a required column, or when no data row can be parsed.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when fewer than <paramref name="minimumStarCount"/> stars were
    /// loaded from an otherwise valid file.
    /// </exception>
    public static StarCollection LoadFromCsv(string filePath, int minimumStarCount = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                $"The star catalogue file was not found: {filePath}",
                filePath);
        }

        // detectEncodingFromByteOrderMarks removes a UTF-8 BOM before the header
        // is parsed, which keeps the first column name clean.
        using var reader = new StreamReader(
            filePath,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true);

        string? headerLine = ReadNextNonBlankLine(reader);
        if (headerLine is null)
        {
            throw new FormatException("The star catalogue is empty; a header row is required.");
        }

        IReadOnlyDictionary<string, int> columns = ParseHeader(headerLine);
        var collection = new StarCollection();

        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            // Blank lines are separators, not malformed star records, so they
            // are ignored without increasing SkippedRows.
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            try
            {
                IReadOnlyList<string> cells = ParseCsvLine(line);
                if (TryReadStar(cells, columns, out Star? star))
                {
                    collection._stars.Add(star!);
                }
                else
                {
                    collection.SkippedRows++;
                }
            }
            catch (FormatException)
            {
                // A row with an unterminated quote is malformed. Other rows can
                // still be useful, so record the problem and continue.
                collection.SkippedRows++;
            }
        }

        if (collection._stars.Count == 0)
        {
            throw new FormatException("The star catalogue contains no valid star records.");
        }

        // The assignment requires at least 2,000 real stars. The check is
        // configurable so small CSV fixtures can still be used in unit tests.
        if (collection._stars.Count < minimumStarCount)
        {
            string loadedStarsLabel = collection._stars.Count == 1 ? "star" : "stars";
            throw new InvalidOperationException(
                $"The star catalogue contains {collection._stars.Count:N0} " +
                $"{loadedStarsLabel}, but the required minimum is {minimumStarCount:N0}.");
        }

        return collection;
    }

    /// <summary>
    /// Finds a star by its HYG identifier.
    /// </summary>
    /// <param name="id">The HYG identifier to find.</param>
    /// <returns>The matching star, or <c>null</c> when no star has that id.</returns>
    public Star? FindById(int id) => _stars.FirstOrDefault(star => star.Id == id);

    /// <summary>
    /// Searches stars by display name, catalogue name, HYG id, spectral class,
    /// or constellation code. Matching ignores case.
    /// </summary>
    /// <param name="query">
    /// The text to find. A blank query returns every star.
    /// </param>
    /// <returns>The stars whose fields contain the query text.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="query"/> is <c>null</c>.
    /// </exception>
    public IEnumerable<Star> Search(string query)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (string.IsNullOrWhiteSpace(query))
        {
            return _stars;
        }

        return _stars.Where(star =>
            star.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase)
            || star.CatalogueName.Contains(query, StringComparison.OrdinalIgnoreCase)
            || star.SpectralClass.Contains(query, StringComparison.OrdinalIgnoreCase)
            || star.Constellation.Contains(query, StringComparison.OrdinalIgnoreCase)
            || star.Id.ToString(CultureInfo.InvariantCulture)
                .Contains(query, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Gets the stars that have a traditional or proper name.
    /// </summary>
    public IEnumerable<Star> GetStarsWithProperNames() =>
        _stars.Where(star => star.HasProperName);

    /// <summary>
    /// Gets the stars whose display names must come from generated catalogue
    /// designations.
    /// </summary>
    public IEnumerable<Star> GetStarsWithoutProperNames() =>
        _stars.Where(star => !star.HasProperName);

    /// <summary>
    /// Returns an enumerator over all loaded stars.
    /// </summary>
    public IEnumerator<Star> GetEnumerator() => _stars.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Reads the CSV header and builds a case-insensitive column-name to index
    /// map. Reading by name means callers may reorder the columns safely.
    /// </summary>
    private static IReadOnlyDictionary<string, int> ParseHeader(string headerLine)
    {
        IReadOnlyList<string> cells = ParseCsvLine(headerLine);
        var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        for (int index = 0; index < cells.Count; index++)
        {
            // TrimStart removes a BOM if the reader did not already consume it.
            string columnName = cells[index].Trim().TrimStart('\uFEFF');
            if (columnName.Length == 0)
            {
                // Ignore empty names, usually caused by a trailing comma.
                continue;
            }

            if (!columns.TryAdd(columnName, index))
            {
                throw new FormatException(
                    $"The catalogue header contains a duplicate '{columnName}' column.");
            }
        }

        foreach (string requiredColumn in RequiredColumns)
        {
            if (!columns.ContainsKey(requiredColumn))
            {
                throw new FormatException(
                    $"The catalogue is missing the required '{requiredColumn}' column. " +
                    $"Required columns are: {string.Join(", ", RequiredColumns)}.");
            }
        }

        return columns;
    }

    /// <summary>
    /// Converts one CSV row into a <see cref="Star"/>.
    /// </summary>
    /// <returns>
    /// <c>true</c> when the required numeric fields were present and valid;
    /// otherwise <c>false</c> so the caller can count the row as skipped.
    /// </returns>
    private static bool TryReadStar(
        IReadOnlyList<string> cells,
        IReadOnlyDictionary<string, int> columns,
        out Star? star)
    {
        star = null;

        if (!int.TryParse(
                Cell(cells, columns, "id"),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out int id)
            || !TryNumber(Cell(cells, columns, "x"), out double xParsecs)
            || !TryNumber(Cell(cells, columns, "y"), out double yParsecs)
            || !TryNumber(Cell(cells, columns, "z"), out double zParsecs))
        {
            return false;
        }

        // Convert the Cartesian position from parsecs to light-years once, so
        // every consumer of Star sees consistent units.
        double x = xParsecs * LightYearsPerParsec;
        double y = yParsecs * LightYearsPerParsec;
        double z = zParsecs * LightYearsPerParsec;

        if (!double.IsFinite(x) || !double.IsFinite(y) || !double.IsFinite(z))
        {
            return false;
        }

        double distanceLy = ResolveDistanceLy(
            Cell(cells, columns, "dist"),
            x,
            y,
            z);

        string constellation = Cell(cells, columns, "con").Trim();
        string catalogueName = NameBuilder.BuildCatalogueName(
            id,
            Cell(cells, columns, "bayer"),
            Cell(cells, columns, "flam"),
            Cell(cells, columns, "gl"),
            Cell(cells, columns, "hd"),
            Cell(cells, columns, "hip"),
            Cell(cells, columns, "bf"),
            constellation);

        star = new Star
        {
            Id = id,
            ProperName = Cell(cells, columns, "proper").Trim(),
            CatalogueName = catalogueName,
            SpectralClass = Cell(cells, columns, "spect").Trim(),
            Constellation = constellation,
            X = x,
            Y = y,
            Z = z,
            DistanceLy = distanceLy,
            Magnitude = ParseMagnitude(Cell(cells, columns, "mag"))
        };

        return true;
    }

    /// <summary>
    /// Returns the catalogue distance in light-years, or the Cartesian distance
    /// when the catalogue value is missing, negative, or the unknown sentinel.
    /// </summary>
    private static double ResolveDistanceLy(string distanceText, double x, double y, double z)
    {
        if (TryNumber(distanceText, out double distanceParsecs)
            && distanceParsecs >= 0d
            && distanceParsecs < UnknownDistanceSentinelParsecs)
        {
            return distanceParsecs * LightYearsPerParsec;
        }

        return Math.Sqrt((x * x) + (y * y) + (z * z));
    }

    /// <summary>
    /// Parses a magnitude, returning a safe default when the field is blank or
    /// malformed.
    /// </summary>
    private static double ParseMagnitude(string value) =>
        TryNumber(value, out double magnitude) ? magnitude : UnknownMagnitude;

    /// <summary>
    /// Gets the first non-blank line, used to tolerate blank lines before the
    /// CSV header.
    /// </summary>
    private static string? ReadNextNonBlankLine(TextReader reader)
    {
        string? line;
        do
        {
            line = reader.ReadLine();
        }
        while (line is not null && string.IsNullOrWhiteSpace(line));

        return line;
    }

    /// <summary>
    /// Splits one CSV line, supporting fields wrapped in double quotes and
    /// doubled quotes used to represent a literal quote character.
    /// </summary>
    private static IReadOnlyList<string> ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var field = new StringBuilder();
        bool insideQuotes = false;

        for (int index = 0; index < line.Length; index++)
        {
            char current = line[index];

            if (current == '"')
            {
                if (insideQuotes && index + 1 < line.Length && line[index + 1] == '"')
                {
                    // Two quotes inside a quoted field mean one literal quote.
                    field.Append('"');
                    index++;
                }
                else if (insideQuotes)
                {
                    insideQuotes = false;
                }
                else if (field.Length == 0)
                {
                    // A quote at the start of a field opens a quoted value.
                    insideQuotes = true;
                }
                else
                {
                    // A quote in the middle of an unquoted value is literal.
                    field.Append(current);
                }
            }
            else if (current == ',' && !insideQuotes)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else
            {
                field.Append(current);
            }
        }

        if (insideQuotes)
        {
            throw new FormatException("A CSV field has an unterminated quoted value.");
        }

        fields.Add(field.ToString());
        return fields;
    }

    /// <summary>
    /// Reads a cell by column name, returning an empty string when the optional
    /// column or the cell is absent.
    /// </summary>
    private static string Cell(
        IReadOnlyList<string> cells,
        IReadOnlyDictionary<string, int> columns,
        string columnName)
    {
        return columns.TryGetValue(columnName, out int index) && index < cells.Count
            ? cells[index]
            : string.Empty;
    }

    /// <summary>
    /// Parses an invariant-culture floating-point number and rejects NaN and
    /// infinity.
    /// </summary>
    private static bool TryNumber(string value, out double result)
    {
        return double.TryParse(
                value,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out result)
            && double.IsFinite(result);
    }
}
