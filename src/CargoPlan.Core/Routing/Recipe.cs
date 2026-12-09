using CargoPlan.Core.Missions;
using CargoPlan.Core.Models;
using CargoPlan.Core.Planning;

namespace CargoPlan.Core.Routing;

/// <summary>What a role does in a recipe (design §3): the bulk Medium, the direct with one stop, a small, the way back.</summary>
public enum RecipeKind
{
    Bulk,
    Direct,
    Small,
    Return,
}

/// <summary>
/// One contract of a recipe: its template, where its worst case goes, and how much of the ship that takes.
/// </summary>
/// <param name="Destinations">The places the role's legs go to: the first stops of its pool (or of the drop-offs the scans
/// saw) in <see cref="PlaceNames.Order"/>; the hub for a way back.</param>
/// <param name="WorstScu">Every leg at its upper band.</param>
/// <param name="Crates">The crates of <paramref name="WorstScu"/> as the elevator delivers them to this ship (D70).</param>
/// <param name="AcceptAt">For a way back: the ring station where it is accepted, its first pickup; for a role a loop takes on
/// the way (the LEO ring, a custom route): its station (T13.7b, D125 addendum); null for what leaves the start.</param>
/// <param name="CollectAt">For a way back with several pickups (multi-to-single): the ring stations after
/// <paramref name="AcceptAt"/> where it collects the rest; empty for one pickup, null for a role that is no way back.</param>
public sealed record RecipeRole(
    RecipeKind Kind, HaulTemplate Template, IReadOnlyList<string> Destinations, int WorstScu, int Crates, string? AcceptAt = null, IReadOnlyList<string>? CollectAt = null);

/// <summary>
/// The recipe of a hub's board for a ship (T13.3b, D123, design §3), a hint, never a choice for the player: what leaves the
/// hub (<see cref="Outbound"/>, checked together by the load planner) and the ways back along the ring
/// (<see cref="Returns"/>, each template once, each alone in the empty ship; slots along the ring are T13.6).
/// </summary>
/// <param name="Note">Why there is none or what is missing; null for a recipe.</param>
public sealed record Recipe(string? Hub, IReadOnlyList<RecipeRole> Outbound, IReadOnlyList<RecipeRole> Returns, string? Note = null)
{
    /// <summary>Contracts one player holds at once (design §3, §4.1: "ACCEPTED (n/10)").</summary>
    public const int MaxContracts = 10;

    /// <summary>
    /// The area's planetary contracts the scans saw leave the hub (K21a, D136), picked as the recipe picks on an empty
    /// ship: a trip to the surface of its own, apart from <see cref="Outbound"/> and its sums; empty without such a scan
    /// (no planetary pool holds a hub).
    /// </summary>
    public IReadOnlyList<RecipeRole> Planetary { get; init; } = [];

    /// <summary>
    /// The area's local contracts the scans saw leave the hub (K21c, D138), as <see cref="Planetary"/>: a trip of its own,
    /// apart from <see cref="Outbound"/> and its sums; empty without such a scan (no local pool holds a hub).
    /// </summary>
    public IReadOnlyList<RecipeRole> Local { get; init; } = [];

    /// <summary>The known rewards of what leaves the hub; the ways back are not in it.</summary>
    public long RewardSum => Outbound.Sum(r => r.Template.Reward ?? 0);

    /// <summary>The known rewards of the ways back (each template once), apart from <see cref="RewardSum"/> (gate T13.4).</summary>
    public long ReturnSum => Returns.Sum(r => r.Template.Reward ?? 0);

    public int WorstScu => Outbound.Sum(r => r.WorstScu);

    public int Crates => Outbound.Sum(r => r.Crates);

    /// <summary>
    /// The recipe of <paramref name="board"/> at its hub for <paramref name="ship"/> (design §3, approval of T13.3):
    /// <list type="number">
    /// <item>Candidates: the area's stellar templates with a pickup at the hub (pool or D121), the system-wide ones only with an
    /// edge a scan saw from the hub (<paramref name="edges"/>); never a Large or Bulk size.</item>
    /// <item>Bulk: the best-paying Medium that fits; a second only when both take at most half the ship.</item>
    /// <item>Direct: the one with the best aUEC per crate that fits.</item>
    /// <item>Smalls: by aUEC per crate, each that fits, up to <see cref="MaxContracts"/> in all.</item>
    /// </list>
    /// "Fits" is the load planner's first fit on the worst case of all roles so far, never a sum: racks lay crates, not SCU. Ties go to
    /// the template's uuid, so a board always gives the same recipe. With <see cref="Planetary"/> (K21a, D136) and
    /// <see cref="Local"/> (K21c, D138), the trips to the surface.
    /// </summary>
    public static Recipe For(Board board, Ship ship, ObservedEdges edges) =>
        board.Hub is { } hub
            ? At(board, hub, ship, edges) with
            {
                Planetary = OfThePlanetAt(board, HaulMissionType.Planetary, hub, ship, edges),
                Local = OfThePlanetAt(board, HaulMissionType.Local, hub, ship, edges),
            }
            : new(null, [], [], "Recipe: Stanton hubs only");

    /// <summary>The section an offer of <paramref name="template"/> goes in (K21a, K21c): planetary, local, else what leaves the hub.</summary>
    public IReadOnlyList<RecipeRole> SectionOf(HaulTemplate template) => template.MissionType switch
    {
        HaulMissionType.Planetary => Planetary,
        HaulMissionType.Local => Local,
        _ => Outbound,
    };

    // The area's planetary or local contracts from the hub (only where a scan saw them leave it), greedy on the empty ship.
    private static IReadOnlyList<RecipeRole> OfThePlanetAt(Board board, HaulMissionType type, string hub, Ship ship, ObservedEdges edges)
    {
        var cap = CrateCap.Of(ship);
        RecipeRole[] candidates =
        [
            .. board.Block(type).Where(t => t.Size is not (HaulSize.Large or HaulSize.Bulk) && PlanetaryReach.PicksUpAt(t, hub, edges))
                .Select(t => Role(t, PlanetaryReach.To(t, hub, edges), cap, hub))
                .Where(r => r.Destinations.Count > 0),
        ];
        return candidates.Length == 0 ? [] : Pick(candidates, ship, cap, []);
    }

    /// <summary>
    /// The recipe of <paramref name="board"/> from <paramref name="hub"/>, a place of its pools (T13.4): <see cref="For"/>
    /// with the board's hub, or a Pyro station as the start of a loop, whose board has none. <paramref name="allowed"/>
    /// narrows the greedy (<see cref="Pick"/>); <paramref name="fits"/> keeps the first fit's answers across calls.
    /// </summary>
    internal static Recipe At(
        Board board, string hub, Ship ship, ObservedEdges edges, Func<IReadOnlyList<RecipeRole>, bool>? allowed = null, FitCache? fits = null)
    {
        var cap = CrateCap.Of(ship);
        RecipeRole[] candidates =
        [
            .. board.Block(HaulMissionType.Stellar).Where(t => BoardHubs.Pickups(t).Places.Contains(hub)).Select(t => Role(t, BoardHubs.Dropoffs(t).Places, cap, hub)),
            .. board.Templates.Where(t => t.AreaKey == Board.StantonWide)
                .Select(t => Role(t, [.. edges.Of(t).Where(e => e.From == hub).Select(e => e.To)], cap, hub)),
        ];
        candidates = [.. candidates.Where(r => r.Destinations.Count > 0 && r.Template.Size is not (HaulSize.Large or HaulSize.Bulk))];

        var chosen = Pick(candidates, ship, cap, [], allowed, fits);

        // The ways back along the ring of the departure's places, in place order.
        string[] ring = [.. chosen.SelectMany(r => r.Destinations).Distinct().Order(PlaceNames.Order)];
        var returns = WaysBack(board, ring, hub, ship, cap, fits);

        return new(hub, chosen, returns, chosen.Count == 0 ? "Recipe: nothing from this hub fits the ship" : null);
    }

    /// <summary>
    /// The ways back to <paramref name="hub"/> along <paramref name="ring"/>, its stations in the order flown: at each
    /// station the best-paying stellar template of the area of <paramref name="board"/> that picks up there, not taken at an earlier one,
    /// and fits the empty ship alone; never a Large or Bulk size; ties to the uuid. A template is one contract (gate
    /// T13.4: one multi-to-single was a way back at every station): one with several pickups is accepted at its first
    /// and collects at the next stations of the ring in its pool, as many as it has stops; where too few follow, it is
    /// not a way back from there. A ring of one station (a direct run's) takes only one-pickup ways back.
    /// </summary>
    internal static IReadOnlyList<RecipeRole> WaysBack(Board board, IReadOnlyList<string> ring, string hub, Ship ship, CrateCap cap, FitCache? fits = null) =>
        WaysBack(board.Block(HaulMissionType.Stellar), ring, hub, (t, station) => BoardHubs.Pickups(t).Places.Contains(station), (t, _) => BoardHubs.Dropoffs(t).Places.Contains(hub), ship, cap, fits);

    /// <summary>
    /// <see cref="WaysBack(Board, IReadOnlyList{string}, string, Ship, CrateCap, FitCache?)"/> over <paramref name="templates"/>:
    /// <paramref name="picksUpAt"/> says where one picks up, <paramref name="toHubFrom"/> whether it goes to the hub from
    /// a station (the planetary runs, K21a, D136: their pools of up to five places and what the scans saw).
    /// </summary>
    internal static IReadOnlyList<RecipeRole> WaysBack(
        IEnumerable<HaulTemplate> templates,
        IReadOnlyList<string> ring,
        string hub,
        Func<HaulTemplate, string, bool> picksUpAt,
        Func<HaulTemplate, string, bool> toHubFrom,
        Ship ship,
        CrateCap cap,
        FitCache? fits = null)
    {
        HashSet<string> taken = [];
        List<RecipeRole> back = [];
        for (var i = 0; i < ring.Count; i++)
        {
            var station = ring[i];
            var way = templates
                .Where(t => !taken.Contains(t.Uuid) && t.Size is not (HaulSize.Large or HaulSize.Bulk)
                    && picksUpAt(t, station) && toHubFrom(t, station))
                .OrderByDescending(t => t.Reward ?? 0)
                .ThenBy(t => t.Uuid, StringComparer.Ordinal)
                .Select(t => (Template: t, Collect: (IReadOnlyList<string>)[.. ring.Skip(i + 1).Where(s => picksUpAt(t, s)).Take(Pickups(t) - 1)]))
                .Where(x => x.Collect.Count == Pickups(x.Template) - 1)
                .Select(x => Role(x.Template, [], cap, hub) with { Kind = RecipeKind.Return, Destinations = [hub], AcceptAt = station, CollectAt = x.Collect })
                .FirstOrDefault(r => Fits(ship, cap, [r], fits)); // the first that fits of the best-paying: the same one, fewer first fits
            if (way is not null)
            {
                taken.Add(way.Template.Uuid);
                back.Add(way);
            }
        }

        return back;
    }

    /// <summary>
    /// <paramref name="role"/> taken at <paramref name="station"/> on a loop from <paramref name="start"/> (T13.7b, D125
    /// addendum): accepted there; one that goes only to the start is a way back, collecting nowhere.
    /// </summary>
    internal static RecipeRole AcceptedAt(RecipeRole role, string station, string start) =>
        role.Destinations.All(d => d == start)
            ? role with { Kind = RecipeKind.Return, AcceptAt = station, CollectAt = [] }
            : role with { AcceptAt = station };

    // The places a template picks up at: its stops for a multi-to-single, else one.
    private static int Pickups(HaulTemplate template) => template.Shape == HaulShape.MultiToSingle ? template.Stops : 1;

    /// <summary>
    /// The greedy of the recipe over <paramref name="candidates"/>, bulk → direct → smalls (the smalls would take the
    /// direct's room otherwise, approval of T13.3, precision 8), each checked by the first fit together with
    /// <paramref name="aboard"/>, what the ship still carries (a loop's later station, T13.4); at most
    /// <see cref="MaxContracts"/> held at once, and only where <paramref name="allowed"/> says yes to the new roles so far
    /// (a Pyro ring: at most five stations, T13.4). Returns the new roles only.
    /// <paramref name="directs"/>: how many directs it takes; one in a recipe (design §3), more in a shuttle, whose roles
    /// all go to one place (K20, D135).
    /// </summary>
    internal static IReadOnlyList<RecipeRole> Pick(
        IReadOnlyList<RecipeRole> candidates,
        Ship ship,
        CrateCap cap,
        IReadOnlyList<RecipeRole> aboard,
        Func<IReadOnlyList<RecipeRole>, bool>? allowed = null,
        FitCache? fits = null,
        int directs = 1)
    {
        List<RecipeRole> chosen = [];
        bool TryAdd(RecipeRole role)
        {
            if (aboard.Count + chosen.Count >= MaxContracts
                || (allowed is not null && !allowed([.. chosen, role]))
                || !Fits(ship, cap, [.. aboard, .. chosen, role], fits))
            {
                return false;
            }

            chosen.Add(role);
            return true;
        }

        var half = ship.TotalScu / 2;
        foreach (var bulk in Ranked(candidates, RecipeKind.Bulk, r => r.Template.Reward ?? 0))
        {
            switch (chosen.Count)
            {
                case 0:
                    TryAdd(bulk);
                    break;
                case 1 when chosen[0].WorstScu <= half && bulk.WorstScu <= half:
                    TryAdd(bulk);
                    break;
            }
        }

        var taken = 0;
        foreach (var direct in Ranked(candidates, RecipeKind.Direct, PerCrate))
        {
            if (TryAdd(direct) && ++taken == directs)
            {
                break;
            }
        }

        foreach (var small in Ranked(candidates, RecipeKind.Small, PerCrate))
        {
            TryAdd(small);
        }

        return chosen;
    }

    private static IEnumerable<RecipeRole> Ranked(IEnumerable<RecipeRole> candidates, RecipeKind kind, Func<RecipeRole, double> value) =>
        candidates.Where(r => r.Kind == kind).OrderByDescending(value).ThenBy(r => r.Template.Uuid, StringComparer.Ordinal);

    private static double PerCrate(RecipeRole role) => (double)(role.Template.Reward ?? 0) / role.Crates;

    /// <summary>
    /// The role of <paramref name="template"/> to <paramref name="places"/>: the first of them it draws, in place order, the
    /// hub left out; its kind from the title (direct, else Medium = bulk, else small).
    /// </summary>
    internal static RecipeRole Role(HaulTemplate template, IReadOnlyList<string> places, CrateCap cap, string hub)
    {
        var stops = template.Shape == HaulShape.SingleToMulti ? template.Stops : 1;
        string[] destinations = [.. places.Where(p => p != hub).Distinct().Order(PlaceNames.Order).Take(stops)];
        var kind = template.Direct ? RecipeKind.Direct : template.Size == HaulSize.Medium ? RecipeKind.Bulk : RecipeKind.Small;
        var crates = template.Legs.Sum(l => CrateMix.Decompose(l.MaxScu, l.Container, cap).Count);
        return new(kind, template, destinations, template.MaxScu, crates);
    }

    /// <summary>
    /// Whether the worst case of <paramref name="roles"/> lies in the ship: each role's legs in turn to its destinations,
    /// one stop per place for all roles, laid by the planner's first fit (<see cref="LoadPlanner.Lays"/>): where it says
    /// yes the planner lays it too; its search would take about a second per question. With <paramref name="fits"/> each
    /// question is asked once (T13.4).
    /// </summary>
    internal static bool Fits(Ship ship, CrateCap cap, IReadOnlyList<RecipeRole> roles, FitCache? fits = null)
    {
        var items = roles.SelectMany(r => r.Template.Legs.Select((leg, i) => (
            Destination: r.Destinations[i % r.Destinations.Count],
            Item: new MissionItem(leg.Commodity, leg.MaxScu, leg.Container))));
        MissionStop[] stops =
        [
            .. items.GroupBy(x => x.Destination, StringComparer.Ordinal)
                .OrderBy(g => g.Key, PlaceNames.Order)
                .Select((g, order) => new MissionStop(g.Key, order + 1, [.. g.Select(x => x.Item)])),
        ];

        bool Lay() => LoadPlanner.Lays(ship, [.. stops.Select(s => s.ToStop(cap))]);
        return fits is null ? Lay() : fits.Lays(ship, stops, Lay);
    }
}
