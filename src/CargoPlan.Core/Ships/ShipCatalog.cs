using CargoPlan.Core.Models;

namespace CargoPlan.Core.Ships;

/// <summary>
/// The ships of a ships folder that loaded, sorted by id, and one problem per file that didn't, naming file and reason
/// (D56): a broken file costs only its own ship. A ship configuration is a catalog id (D59): selection, header,
/// switch and plan work with these entries, never with file names. A second file of a loaded ship is no problem but a
/// <see cref="Duplicates"/> entry (B21, D137).
/// </summary>
public sealed record ShipCatalog(IReadOnlyList<Ship> Ships, IReadOnlyList<ShipProblem> Problems)
{
    /// <summary>The ship files skipped as second files of a loaded ship (B21, D137), by skipped id; empty for most folders.</summary>
    public IReadOnlyList<ShipDuplicate> Duplicates { get; init; } = [];

    /// <summary>The ship with this id, or null if it isn't loaded (case-sensitive).</summary>
    public Ship? Find(string shipId) => Ships.FirstOrDefault(s => s.Id == shipId);

    /// <summary>
    /// <see cref="Find"/>, and for the id of a skipped file the ship that stayed in its place (B21 K1): settings.json and
    /// plan.json keep the id they name, every load leads it here.
    /// </summary>
    public Ship? FindOrWinner(string shipId) =>
        Find(shipId) ?? (Duplicates.FirstOrDefault(d => d.SkippedId == shipId) is { } duplicate ? Find(duplicate.WinnerId) : null);

    /// <summary>The ids of the files skipped for <paramref name="shipId"/>: a plan naming one of them is a plan for it (B21 K1).</summary>
    public IReadOnlySet<string> ReplacedBy(string shipId) =>
        Duplicates.Where(d => d.WinnerId == shipId).Select(d => d.SkippedId).ToHashSet(StringComparer.Ordinal);

    /// <exception cref="ShipNotFoundException">No loaded ship with this id (case-sensitive).</exception>
    public Ship Get(string shipId) =>
        Find(shipId) ?? throw new ShipNotFoundException(shipId, [.. Ships.Select(s => s.Id)]);
}
