using System.Globalization;

namespace ASEStarChart2026.Services;

/// <summary>
/// Builds readable catalogue names for stars that do not have a proper name.
/// </summary>
/// <remarks>
/// The naming rules are deliberately kept away from file parsing so they can be
/// tested on their own. The builder follows this precedence:
/// Bayer designation, Flamsteed number, Gliese number, HD number, HIP number,
/// BF designation, and finally <c>HYG &lt;id&gt;</c>.
/// </remarks>
public sealed class StarNameBuilder
{
    private const string HygPrefix = "HYG";
    private const string HdPrefix = "HD";
    private const string HipPrefix = "HIP";

    // Bayer values in the HYG file use either a hyphen or a space, for example
    // "Alp-2", "Alp-Cen", or "Alp 2".
    private static readonly char[] BayerSeparators = { '-', ' ', '\t' };

    // The HYG catalogue stores a three-letter constellation code. Catalogue
    // names need the Latin genitive ("Cyg" becomes "Cygni"), so this map holds
    // all 88 IAU constellations and their genitives.
    private static readonly IReadOnlyDictionary<string, string> ConstellationGenitives =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["And"] = "Andromedae",
            ["Ant"] = "Antliae",
            ["Aps"] = "Apodis",
            ["Aqr"] = "Aquarii",
            ["Aql"] = "Aquilae",
            ["Ara"] = "Arae",
            ["Ari"] = "Arietis",
            ["Aur"] = "Aurigae",
            ["Boo"] = "Bootis",
            ["Cae"] = "Caeli",
            ["Cam"] = "Camelopardalis",
            ["Cnc"] = "Cancri",
            ["CVn"] = "Canum Venaticorum",
            ["CMa"] = "Canis Majoris",
            ["CMi"] = "Canis Minoris",
            ["Cap"] = "Capricorni",
            ["Car"] = "Carinae",
            ["Cas"] = "Cassiopeiae",
            ["Cen"] = "Centauri",
            ["Cep"] = "Cephei",
            ["Cet"] = "Ceti",
            ["Cha"] = "Chamaeleontis",
            ["Cir"] = "Circini",
            ["Col"] = "Columbae",
            ["Com"] = "Comae Berenices",
            ["CrA"] = "Coronae Australis",
            ["CrB"] = "Coronae Borealis",
            ["Crv"] = "Corvi",
            ["Crt"] = "Crateris",
            ["Cru"] = "Crucis",
            ["Cyg"] = "Cygni",
            ["Del"] = "Delphini",
            ["Dor"] = "Doradus",
            ["Dra"] = "Draconis",
            ["Equ"] = "Equulei",
            ["Eri"] = "Eridani",
            ["For"] = "Fornacis",
            ["Gem"] = "Geminorum",
            ["Gru"] = "Gruis",
            ["Her"] = "Herculis",
            ["Hor"] = "Horologii",
            ["Hya"] = "Hydrae",
            ["Hyi"] = "Hydri",
            ["Ind"] = "Indi",
            ["Lac"] = "Lacertae",
            ["Leo"] = "Leonis",
            ["LMi"] = "Leonis Minoris",
            ["Lep"] = "Leporis",
            ["Lib"] = "Librae",
            ["Lup"] = "Lupi",
            ["Lyn"] = "Lyncis",
            ["Lyr"] = "Lyrae",
            ["Men"] = "Mensae",
            ["Mic"] = "Microscopii",
            ["Mon"] = "Monocerotis",
            ["Mus"] = "Muscae",
            ["Nor"] = "Normae",
            ["Oct"] = "Octantis",
            ["Oph"] = "Ophiuchi",
            ["Ori"] = "Orionis",
            ["Pav"] = "Pavonis",
            ["Peg"] = "Pegasi",
            ["Per"] = "Persei",
            ["Phe"] = "Phoenicis",
            ["Pic"] = "Pictoris",
            ["Psc"] = "Piscium",
            ["PsA"] = "Piscis Austrini",
            ["Pup"] = "Puppis",
            ["Pyx"] = "Pyxidis",
            ["Ret"] = "Reticuli",
            ["Sge"] = "Sagittae",
            ["Sgr"] = "Sagittarii",
            ["Sco"] = "Scorpii",
            ["Scl"] = "Sculptoris",
            ["Sct"] = "Scuti",
            ["Ser"] = "Serpentis",
            ["Sex"] = "Sextantis",
            ["Tau"] = "Tauri",
            ["Tel"] = "Telescopii",
            ["Tri"] = "Trianguli",
            ["TrA"] = "Trianguli Australis",
            ["Tuc"] = "Tucanae",
            ["UMa"] = "Ursae Majoris",
            ["UMi"] = "Ursae Minoris",
            ["Vel"] = "Velorum",
            ["Vir"] = "Virginis",
            ["Vol"] = "Volantis",
            ["Vul"] = "Vulpeculae"
        };

    // HYG Bayer values abbreviate Greek letters to three characters. Names such
    // as "Alp" must be expanded to "Alpha" before they are shown to a user.
    private static readonly IReadOnlyDictionary<string, string> GreekLetterNames =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Alp"] = "Alpha",
            ["Bet"] = "Beta",
            ["Gam"] = "Gamma",
            ["Del"] = "Delta",
            ["Eps"] = "Epsilon",
            ["Zet"] = "Zeta",
            ["Eta"] = "Eta",
            ["The"] = "Theta",
            ["Iot"] = "Iota",
            ["Kap"] = "Kappa",
            ["Lam"] = "Lambda",
            ["Mu"] = "Mu",
            ["Nu"] = "Nu",
            ["Xi"] = "Xi",
            ["Omi"] = "Omicron",
            ["Pi"] = "Pi",
            ["Rho"] = "Rho",
            ["Sig"] = "Sigma",
            ["Tau"] = "Tau",
            ["Ups"] = "Upsilon",
            ["Phi"] = "Phi",
            ["Chi"] = "Chi",
            ["Psi"] = "Psi",
            ["Ome"] = "Omega"
        };

    /// <summary>
    /// Builds a displayable catalogue name from the relevant HYG CSV fields.
    /// </summary>
    /// <param name="id">
    /// The HYG identifier, used by the final <c>HYG &lt;id&gt;</c> fallback.
    /// </param>
    /// <param name="bayer">
    /// The Bayer designation, for example <c>Alp-Cen</c> or <c>Alp-2</c>.
    /// </param>
    /// <param name="flamsteed">
    /// The Flamsteed number, for example <c>61</c>.
    /// </param>
    /// <param name="gliese">
    /// The Gliese catalogue value, for example <c>Gl 551</c>, which is already
    /// readable and is kept unchanged.
    /// </param>
    /// <param name="hd">The Henry Draper catalogue number.</param>
    /// <param name="hip">The Hipparcos catalogue number.</param>
    /// <param name="bf">The BF designation, used when no better name exists.</param>
    /// <param name="constellationCode">
    /// The three-letter IAU constellation code, for example <c>Cyg</c>.
    /// </param>
    /// <returns>
    /// A non-blank catalogue name. If every catalogue field is empty, the result
    /// is <c>HYG &lt;id&gt;</c>.
    /// </returns>
    public string BuildCatalogueName(
        int id,
        string? bayer,
        string? flamsteed,
        string? gliese,
        string? hd,
        string? hip,
        string? bf,
        string? constellationCode)
    {
        string constellation = ResolveConstellation(constellationCode);

        // Rule 1: a Bayer designation is the most specific catalogue name.
        string bayerName = BuildBayerName(bayer, constellationCode, constellation);
        if (bayerName.Length > 0)
        {
            return bayerName;
        }

        // Rule 2: a Flamsteed number, for example "61 Cygni".
        string flamsteedText = Clean(flamsteed);
        if (flamsteedText.Length > 0)
        {
            return AppendConstellation(flamsteedText, constellation);
        }

        // Rule 3: Gliese values are already written as readable names.
        string glieseText = Clean(gliese);
        if (glieseText.Length > 0)
        {
            return glieseText;
        }

        // Rule 4 and 5: prefix the HD and HIP catalogue numbers.
        string hdText = Prefix(HdPrefix, hd);
        if (hdText.Length > 0)
        {
            return hdText;
        }

        string hipText = Prefix(HipPrefix, hip);
        if (hipText.Length > 0)
        {
            return hipText;
        }

        // Rule 6: keep the BF designation as supplied by the catalogue.
        string bfText = Clean(bf);
        if (bfText.Length > 0)
        {
            return bfText;
        }

        // Rule 7: every star still has a stable HYG identifier.
        return $"{HygPrefix} {id.ToString(CultureInfo.InvariantCulture)}";
    }

    /// <summary>
    /// Converts a Bayer field into a readable designation.
    /// </summary>
    /// <returns>An empty string when no Bayer value was supplied.</returns>
    private static string BuildBayerName(
        string? bayer,
        string? constellationCode,
        string constellation)
    {
        string designation = Clean(bayer);
        if (designation.Length == 0)
        {
            return string.Empty;
        }

        string[] parts = designation.Split(BayerSeparators, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return string.Empty;
        }

        string greekToken = parts[0];
        var qualifiers = new List<string>();

        // Support both "Alp-2" and the attached form "Alp2": pull trailing
        // digits off the Greek token and treat them as the component number.
        int digitStart = greekToken.Length;
        while (digitStart > 0 && char.IsDigit(greekToken[digitStart - 1]))
        {
            digitStart--;
        }

        if (digitStart < greekToken.Length)
        {
            qualifiers.Add(greekToken[digitStart..]);
            greekToken = greekToken[..digitStart];
        }

        string greekName = GreekLetterNames.TryGetValue(greekToken, out string? translated)
            ? translated
            : greekToken;

        // "Alp-Cen" repeats the constellation inside the Bayer field. Remove
        // that duplicate so the result is "Alpha Centauri", not "Alpha Cen Centauri".
        string cleanedConstellationCode = Clean(constellationCode);
        foreach (string part in parts.Skip(1))
        {
            if (cleanedConstellationCode.Length > 0
                && part.Equals(cleanedConstellationCode, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            qualifiers.Add(part);
        }

        string qualifierText = qualifiers.Count == 0
            ? string.Empty
            : $" {string.Join(' ', qualifiers)}";

        return AppendConstellation($"{greekName}{qualifierText}", constellation);
    }

    /// <summary>
    /// Converts a constellation code to its Latin genitive, keeping unknown
    /// codes unchanged so that unusual data still produces a usable name.
    /// </summary>
    private static string ResolveConstellation(string? constellationCode)
    {
        string code = Clean(constellationCode);
        if (code.Length == 0)
        {
            return string.Empty;
        }

        return ConstellationGenitives.TryGetValue(code, out string? genitive)
            ? genitive
            : code;
    }

    /// <summary>
    /// Appends a constellation only when both pieces of text are present.
    /// </summary>
    private static string AppendConstellation(string name, string constellation)
    {
        if (name.Length == 0 || constellation.Length == 0)
        {
            return name;
        }

        return $"{name} {constellation}";
    }

    /// <summary>
    /// Adds a catalogue prefix such as "HD" or "HIP" to a non-blank value.
    /// </summary>
    private static string Prefix(string prefix, string? value)
    {
        string cleaned = Clean(value);
        return cleaned.Length == 0 ? string.Empty : $"{prefix} {cleaned}";
    }

    /// <summary>
    /// Trims a CSV value and turns null into an empty string.
    /// </summary>
    private static string Clean(string? value) => value?.Trim() ?? string.Empty;
}
