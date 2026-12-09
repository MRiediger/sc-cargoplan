using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using CargoPlan.Core.Models;

namespace CargoPlan.Core.Ships;

/// <summary>Why <see cref="ShipDuplicate.WinnerId"/> stayed (B21, D137).</summary>
public enum ShipDuplicateKept
{
    /// <summary>Its <c>source</c> stamp is the newer one.</summary>
    Newer,

    /// <summary>Same stamp (or none in either): the ordinal smaller id stays.</summary>
    SameDate,

    /// <summary>It is the fallback ship (<see cref="ShipLoader.FallbackShipId"/>), which never goes.</summary>
    Fallback,
}

/// <summary>
/// A ship file skipped as a second file of a loaded ship (B21, D137): the same model key and the same name up to marks,
/// case and spaces ("GAMA Hyūn" = "GAMA Hyun"). Not a problem of the file, so it stays out of
/// <see cref="ShipCatalog.Problems"/> and the selection's "Not loaded".
/// </summary>
public sealed record ShipDuplicate(string SkippedId, string WinnerId, ShipDuplicateKept Kept)
{
    /// <summary>"Ship file hyun.json skipped: same ship as hy_n.json (newer)." for the notice, the log and the CLI.</summary>
    public string Message => $"Ship file {SkippedId}.json skipped: same ship as {WinnerId}.json ({Why}).";

    private string Why => Kept switch
    {
        ShipDuplicateKept.Newer => "newer",
        ShipDuplicateKept.SameDate => "same date",
        _ => "fallback ship",
    };
}

/// <summary>The rule of <see cref="ShipDuplicate"/>, applied by <see cref="ShipLoader.LoadAll"/> before the modules.</summary>
internal static partial class ShipDuplicates
{
    /// <summary>
    /// The ships to keep, in their order, and one entry per skipped file. Only ships with a model key take part; per group
    /// of the same model key (ordinal) and <see cref="NameKey"/> the fallback ship stays, else the newest
    /// <see cref="Stamp"/>, else the ordinal smallest id.
    /// </summary>
    public static (List<Ship> Kept, List<ShipDuplicate> Skipped) Pick(IReadOnlyList<Ship> ships)
    {
        List<ShipDuplicate> skipped = [];
        HashSet<string> gone = new(StringComparer.Ordinal);
        foreach (var group in ships.Where(s => s.ModelKey is not null).GroupBy(s => (s.ModelKey!, NameKey(s.Name))).Where(g => g.Count() > 1))
        {
            var ranked = group
                .Select(s => (Ship: s, Stamp: Stamp(s.Source)))
                .OrderByDescending(s => s.Ship.Id == ShipLoader.FallbackShipId)
                .ThenByDescending(s => s.Stamp)
                .ThenBy(s => s.Ship.Id, StringComparer.Ordinal)
                .ToList();
            var winner = ranked[0];
            foreach (var loser in ranked.Skip(1))
            {
                var kept = winner.Ship.Id == ShipLoader.FallbackShipId ? ShipDuplicateKept.Fallback
                    : winner.Stamp == loser.Stamp ? ShipDuplicateKept.SameDate
                    : ShipDuplicateKept.Newer;
                skipped.Add(new ShipDuplicate(loser.Ship.Id, winner.Ship.Id, kept));
                gone.Add(loser.Ship.Id);
            }
        }

        return ([.. ships.Where(s => !gone.Contains(s.Id))], [.. skipped.OrderBy(d => d.SkippedId, StringComparer.Ordinal)]);
    }

    /// <summary>
    /// The name without marks (decomposed per NFD, characters of class Mn dropped), without white space, in upper case:
    /// "GAMA Hyūn" and "gama  hyun" give "GAMAHYUN". Sources:
    /// https://learn.microsoft.com/dotnet/api/system.string.normalize,
    /// https://learn.microsoft.com/dotnet/api/system.globalization.unicodecategory (NonSpacingMark = Mn).
    /// </summary>
    public static string NameKey(string name)
    {
        var key = new StringBuilder(name.Length);
        foreach (var c in name.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && !char.IsWhiteSpace(c))
            {
                key.Append(char.ToUpperInvariant(c));
            }
        }

        return key.ToString();
    }

    /// <summary>
    /// The last ISO date in <paramref name="source"/>, with its time if it has one ("…, 2026-11-21T13:41:23.013Z"), in
    /// UTC; a date alone is midnight UTC. No source, no date or one that isn't a date: the oldest stamp.
    /// </summary>
    public static DateTimeOffset Stamp(string? source)
    {
        if (source is null || IsoStamp().Matches(source) is not { Count: > 0 } found)
        {
            return DateTimeOffset.MinValue;
        }

        // Source: https://learn.microsoft.com/dotnet/api/system.datetimeoffset.tryparse (AssumeUniversal for a date alone).
        return DateTimeOffset.TryParse(found[^1].Value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var stamp)
            ? stamp
            : DateTimeOffset.MinValue;
    }

    // [0-9], not \d: \d takes every Unicode digit.
    [GeneratedRegex(@"[0-9]{4}-[0-9]{2}-[0-9]{2}(?:T[0-9]{2}:[0-9]{2}(?::[0-9]{2}(?:\.[0-9]+)?)?Z)?", RegexOptions.CultureInvariant)]
    private static partial Regex IsoStamp();
}
