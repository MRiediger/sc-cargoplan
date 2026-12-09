namespace CargoPlan.Core.Routing;

/// <summary>
/// A hauling board as the terminal shows it (design §7.3, D119, T13.3): every template of one system and area a player of
/// a rank sees. The planner knows no availability: every template of the board counts as offered (invariant 4).
/// </summary>
/// <param name="AreaKey">The area of the board: <c>Stanton1</c>…<c>Stanton4</c> for a Covalex board, <c>Solar</c> for Red Wind.</param>
/// <param name="Hub">The board's hub (D121) for a local Covalex board; null otherwise.</param>
/// <param name="Templates">The local block, the system-wide templates and (Stanton, K21a) the area's planetary block, in the
/// order of the data.</param>
public sealed record Board(StarSystem System, string AreaKey, string? Hub, IReadOnlyList<HaulTemplate> Templates)
{
    /// <summary>The <c>areaKey</c> of Covalex's system-wide Stanton templates, on every Stanton board.</summary>
    public const string StantonWide = "Stanton";

    /// <summary>The <c>areaKey</c> of Red Wind's system-wide Pyro templates; the regions (<c>RegionA</c>…) are not on a board yet.</summary>
    public const string PyroSolar = "Solar";

    /// <summary>
    /// The stellar templates of the board's own area, without the system-wide ones (design §1.1: the "local block"); the
    /// recipe and the rings draw from it. The planetary block is <see cref="Planetary"/> (K21a, D136).
    /// </summary>
    public IEnumerable<HaulTemplate> Local => Templates.Where(t => t.AreaKey == AreaKey && t.MissionType != HaulMissionType.Planetary);

    /// <summary>
    /// The planetary templates of the board's area (K21a, D136): contracts on and around the planet, the board's hub in
    /// none of their pools (D121 gives them no hub). Empty on a Pyro board.
    /// </summary>
    public IEnumerable<HaulTemplate> Planetary => Templates.Where(t => t.AreaKey == AreaKey && t.MissionType == HaulMissionType.Planetary);

    /// <summary>
    /// The board of <paramref name="areaKey"/> for <paramref name="rank"/>, every rank up to it (design §1.2). Stanton:
    /// Covalex stellar of the area and the system-wide ones, and Covalex planetary of the area (K21a, D136). Pyro: Red Wind <c>Solar</c> of the player's
    /// <paramref name="faction"/> (null = both); the region blocks stay off until a scan shows which station has which
    /// region (design §5, §7.6). Any other system or area: an empty board.
    /// </summary>
    public static Board For(IEnumerable<HaulTemplate> templates, StarSystem system, string areaKey, HaulRank rank, HaulFaction? faction) =>
        new(system, areaKey, system == StarSystem.Stanton ? BoardHubs.ByArea.GetValueOrDefault(areaKey) : null,
        [.. templates.Where(t => t.Rank <= rank && On(system, areaKey, t) && (system != StarSystem.Pyro || faction is null || t.Faction == faction))]);

    /// <summary>
    /// Whether <paramref name="template"/> is on the board of <paramref name="areaKey"/> in <paramref name="system"/>, any
    /// rank and faction: Stanton the area's Covalex stellar and planetary (K21a) and the system-wide ones, Pyro Red Wind
    /// <c>Solar</c>. The custom route takes only these (T13.7c, D130: "different board").
    /// </summary>
    public static bool On(StarSystem system, string areaKey, HaulTemplate template) => system switch
    {
        StarSystem.Stanton => (IsCovalexStellar(template) && (template.AreaKey == areaKey || template.AreaKey == StantonWide))
            || (IsCovalexPlanetary(template) && template.AreaKey == areaKey),
        StarSystem.Pyro => areaKey == PyroSolar && IsRedWindSolar(template),
        _ => false,
    };

    /// <summary>
    /// Every template a scan of <paramref name="contractor"/> may be (T13.3, D122): all boards of its system at once,
    /// every rank and faction, since the scan names its rank and the player may scan at any hub. Covalex: stellar and
    /// planetary of Stanton (K21a, D136: the scan's places give a planetary one its area); Red Wind: <c>Solar</c>.
    /// </summary>
    public static IReadOnlyList<HaulTemplate> Matchable(IEnumerable<HaulTemplate> templates, HaulContractor contractor) =>
    [
        .. templates.Where(t => contractor switch
        {
            HaulContractor.Covalex => IsCovalexStellar(t) || IsCovalexPlanetary(t),
            HaulContractor.RedWind => IsRedWindSolar(t),
            _ => false,
        }),
    ];

    private static bool IsCovalexStellar(HaulTemplate t) =>
        t is { Contractor: HaulContractor.Covalex, MissionType: HaulMissionType.Stellar, System: StarSystem.Stanton };

    private static bool IsCovalexPlanetary(HaulTemplate t) =>
        t is { Contractor: HaulContractor.Covalex, MissionType: HaulMissionType.Planetary, System: StarSystem.Stanton };

    private static bool IsRedWindSolar(HaulTemplate t) =>
        t is { Contractor: HaulContractor.RedWind, MissionType: HaulMissionType.Stellar, System: StarSystem.Pyro, AreaKey: PyroSolar };
}
