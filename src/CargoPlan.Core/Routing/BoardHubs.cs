namespace CargoPlan.Core.Routing;

/// <summary>
/// The hub of a local Covalex board (D121): in the local stellar blocks the game data leave the hub's side of a pool
/// empty (a single-to-multi from the hub has no pickup, a multi-to-single to it no drop-off). The board stands at the
/// planet's station, where the scans saw these contracts start (Everus → HUR-L3, design §8.3). Not in the game data: a
/// cell that uses it says so. A planetary template's empty side is the same hub where its other side has a pool (B23,
/// D121 addendum): the cards read "from a freight elevator at Port Tressler above microTech" even when scanned on the
/// surface, and a surface pickup delivers "to Port Tressler above microTech"; with both sides empty (Shubin, Rayari) the
/// scans name the surface, no hub. Local templates get none, there is no evidence where their board stands.
/// </summary>
public static class BoardHubs
{
    /// <summary><c>areaKey</c> → the hub's starmap name; a data test checks each is a position of Stanton.</summary>
    public static IReadOnlyDictionary<string, string> ByArea { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Stanton1"] = "Everus Harbor",
        ["Stanton2"] = "Seraphim Station",
        ["Stanton3"] = "Baijini Point",
        ["Stanton4"] = "Port Tressler",
    };

    /// <summary>
    /// The area of the board whose hub lies on the planet of <paramref name="place"/> (<see cref="Planets.Of"/>, K21a,
    /// D136): a planetary scan's area from its places, Covalex cards name none. Null outside Stanton and for a planet
    /// without a hub.
    /// </summary>
    public static string? AreaOf(StarPosition place, Positions positions) =>
        place.System == StarSystem.Stanton && Planets.Of(place, positions) is { } planet
            ? ByArea.Where(h => positions.Find(StarSystem.Stanton, h.Value) is { } hub && Planets.Of(hub, positions) == planet)
                .Select(h => h.Key)
                .Order(StringComparer.Ordinal)
                .FirstOrDefault()
            : null;

    /// <summary>
    /// The hub that stands in for an empty pool side of <paramref name="template"/>, or null: a stellar or planetary
    /// Covalex template of a Stanton board (a planetary one only beside a pool, see <see cref="Pickups"/>).
    /// </summary>
    public static string? HubOf(HaulTemplate template) =>
        template is { Contractor: HaulContractor.Covalex, MissionType: HaulMissionType.Stellar or HaulMissionType.Planetary, System: StarSystem.Stanton }
            ? ByArea.GetValueOrDefault(template.AreaKey)
            : null;

    /// <summary>
    /// The pickups as the matrix shows them: the pool, or the hub when the pool is empty and there is one; a planetary
    /// template's only when its drop-off pool names places (B23).
    /// </summary>
    public static (IReadOnlyList<string> Places, bool FromHub) Pickups(HaulTemplate template) => Side(template, template.PickupPool, template.DropoffPool);

    /// <summary>The drop-offs as the matrix shows them, by the rule of <see cref="Pickups"/>.</summary>
    public static (IReadOnlyList<string> Places, bool FromHub) Dropoffs(HaulTemplate template) => Side(template, template.DropoffPool, template.PickupPool);

    private static (IReadOnlyList<string> Places, bool FromHub) Side(HaulTemplate template, IReadOnlyList<string> pool, IReadOnlyList<string> other) =>
        pool.Count > 0 ? (pool, false)
        : (template.MissionType != HaulMissionType.Planetary || other.Count > 0) && HubOf(template) is { } hub ? ([hub], true)
        : ([], false);
}
