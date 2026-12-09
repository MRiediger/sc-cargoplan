namespace CargoPlan.Core.Routing;

/// <summary>
/// Where a planetary contract picks up and where it goes (K21a, D136), and a local one by the same rule (K21c, D138). No hub stands in for an empty side (D121: there is
/// no evidence where their board stands), and a pool side counts only up to <see cref="Loops.MaxRingStations"/> places, as
/// a ring's (D123): a larger one would be a run to every place of the planet. Beyond that, where the scans saw it go.
/// The loops, the recipe's planetary and local sections and the offer's check read it. Each local template of the pin has
/// one side of one place and the area on the other: one scan opens a direct run from its pickup, a shuttle needs one each way.
/// </summary>
internal static class PlanetaryReach
{
    /// <summary>A pool side as the planner takes it: its places up to five, else none.</summary>
    public static IReadOnlyList<string> Side(IReadOnlyList<string> pool) => pool.Count <= Loops.MaxRingStations ? pool : [];

    /// <summary><paramref name="place"/> is in its pickup side, or a scan saw it leave from there.</summary>
    public static bool PicksUpAt(HaulTemplate template, string place, ObservedEdges edges) =>
        Side(template.PickupPool).Contains(place) || edges.Of(template).Any(e => e.From == place);

    /// <summary>Where it goes from <paramref name="place"/>: what the scans saw from there and its drop-off side, in place order.</summary>
    public static IReadOnlyList<string> To(HaulTemplate template, string place, ObservedEdges edges) =>
    [
        .. edges.Of(template).Where(e => e.From == place).Select(e => e.To)
            .Concat(Side(template.DropoffPool))
            .Where(p => p != place)
            .Distinct(StringComparer.Ordinal)
            .Order(PlaceNames.Order),
    ];

    /// <summary>Every place one of <paramref name="templates"/> picks up at, in place order.</summary>
    public static IReadOnlyList<string> Starts(IEnumerable<HaulTemplate> templates, ObservedEdges edges) =>
    [
        .. templates.SelectMany(t => Side(t.PickupPool).Concat(edges.Of(t).Select(e => e.From))).Distinct(StringComparer.Ordinal).Order(PlaceNames.Order),
    ];

    /// <summary>
    /// One place to one place: an A→B, or a multi-stop one whose many side is one place (the data's eleven, all small:
    /// every stop that place), a shuttle's contract.
    /// </summary>
    public static bool PlaceToPlace(HaulTemplate template) => template.Shape switch
    {
        HaulShape.AToB => true,
        HaulShape.SingleToMulti => template.DropoffPool.Count == 1,
        HaulShape.MultiToSingle => template.PickupPool.Count == 1,
        _ => false,
    };
}
