using CargoPlan.Core.Missions;
using CargoPlan.Core.Models;
using CargoPlan.Core.Planning;
using CargoPlan.Core.Plans;

namespace CargoPlan.Core.Routing;

/// <summary>
/// One contract a route plans for (T13.6, D125): a role of the loop, kept as the recipe's line shows it, so routes.json
/// reads without the hauling data and a later data release changes no started route. The player finds it at the terminal
/// by title and reward; an accepted scan of its template fills it (<see cref="FilledBy"/>).
/// </summary>
/// <param name="Id">1 to n in the route's order: out first, then the ways back.</param>
/// <param name="Title">As the card shows it: Covalex the template's title, Red Wind the card's form (issue #22).</param>
/// <param name="Reward">The template's, else the last a scan saw (Red Wind), else unknown; never estimated (D118).</param>
/// <param name="Destinations">The places of the recipe's line: the first stops of its pool; the hub for a way back.</param>
/// <param name="AcceptAt">Where it is accepted when not at the hub at the start: always for a way back, for any other role
/// taken on the way (T13.7b, D125 addendum); null for what leaves the hub.</param>
/// <param name="CollectAt">For a way back with several pickups: where it collects the rest; null for a role that is no way back.</param>
/// <param name="FilledBy">The scan key (D101) of the contract that filled it. Filled is what the plan says: a key no
/// mission of the plan has any more (undo, discard) leaves the placeholder open again.</param>
/// <param name="SeenBy">The scan key of the offer last scanned for it at the terminal (K17, D133); an offer and its
/// accepted contract share the key, so the accepted scan fills this placeholder first. Never taken back while the route
/// runs: after an undo the placeholder shows seen again.</param>
public sealed record Placeholder(
    int Id,
    RecipeKind Kind,
    string TemplateUuid,
    string Title,
    long? Reward,
    IReadOnlyList<HaulLeg> Legs,
    IReadOnlyList<string> Destinations,
    string? AcceptAt = null,
    IReadOnlyList<string>? CollectAt = null,
    string? FilledBy = null,
    string? SeenBy = null)
{
    /// <summary>Every leg at its lower band.</summary>
    public int MinScu => Legs.Sum(l => l.MinScu);

    /// <summary>Every leg at its upper band: the worst case.</summary>
    public int MaxScu => Legs.Sum(l => l.MaxScu);

    /// <summary>The largest crate of its legs.</summary>
    public CrateSize Container => Legs.Max(l => l.Container);

    /// <summary>The placeholder of <paramref name="role"/>; the reward from the template, else from <paramref name="edges"/>.</summary>
    public static Placeholder Of(int id, RecipeRole role, ObservedEdges edges)
    {
        var t = role.Template;
        return new(id, role.Kind, t.Uuid, CardTitle(t), t.Reward ?? edges.RewardOf(t), t.Legs, role.Destinations, role.AcceptAt, role.CollectAt);
    }

    /// <summary>
    /// The title as the terminal shows it: Covalex's equals the data's; Red Wind's card says "Member | Stellar Medium
    /// Haul | to Ruin Station" where the data say "Member Hauler Needed for Medium Shipment" (T13.1, issue #22). The
    /// place after "to" is the instance's, so it is left out.
    /// </summary>
    public static string CardTitle(HaulTemplate template) => template.Contractor switch
    {
        HaulContractor.RedWind => string.Join(' ', [
            template.Rank.ToString(), "|", "Stellar", .. template.Direct ? ["Direct"] : Array.Empty<string>(),
            template.Size == HaulSize.Xs ? "Extra Small" : template.Size.ToString(), "Haul",
        ]),
        _ => template.Title,
    };
}

/// <summary>
/// The route the player flies (T13.6, D125): a loop's stations in order and a placeholder per role, kept in routes.json
/// next to the observations, never in plan.json (D118). What is loaded and delivered is the plan's; the route keeps only
/// which scan filled which placeholder and the contracts accepted beside it.
/// </summary>
/// <param name="Name">The loop's row as the Plan tab showed it ("Everus ring").</param>
/// <param name="Hub">The loop's start, where it ends.</param>
/// <param name="Stations">In the order flown, without the hub.</param>
/// <param name="Extras">Scan keys of accepted contracts no placeholder took (U9.2); they count for the route.</param>
/// <param name="DepartedUtc">When the player left the hub (T13.6 6b); the round's time runs from here.</param>
/// <param name="At">Where the station bar stands (6b), by name (B18): null the hub at the start, a stop's name that stop, the
/// hub's name the hub at the end. <see cref="RouteProgress.IndexOf"/> finds it among the bar's stops, which hold the
/// extras' places too and order anew before leaving: an index would point elsewhere.</param>
public sealed record Route(
    string Name,
    DateTime StartedUtc,
    string Hub,
    LoopKind Kind,
    StarSystem System,
    IReadOnlyList<string> Stations,
    IReadOnlyList<Placeholder> Placeholders,
    IReadOnlyList<string> Extras,
    DateTime? DepartedUtc = null,
    string? At = null)
{
    /// <summary>What leaves the hub.</summary>
    public IEnumerable<Placeholder> Outbound => Placeholders.Where(p => p.Kind != RecipeKind.Return);

    /// <summary>The ways back, accepted along the ring.</summary>
    public IEnumerable<Placeholder> Back => Placeholders.Where(p => p.Kind == RecipeKind.Return);

    /// <summary>The known rewards of <see cref="Outbound"/>.</summary>
    public long OutboundReward => Outbound.Sum(p => p.Reward ?? 0);

    /// <summary>The known rewards of <see cref="Back"/>.</summary>
    public long BackReward => Back.Sum(p => p.Reward ?? 0);

    /// <summary>
    /// The route of <paramref name="loop"/> (D124 gives the stations and roles): its stations as flown, a placeholder per
    /// contract in the loop's order. The source is always a loop, also from the recipe view: the recipe has no order.
    /// </summary>
    public static Route From(LoopCandidate loop, string name, ObservedEdges edges, DateTime now) => new(
        name, now, loop.Start, loop.Kind, loop.System, loop.Stations,
        [.. loop.Contracts.Select((role, i) => Placeholder.Of(i + 1, role, edges))], []);

    /// <summary>
    /// The bar moved by hand (‹ ›, T13.6 6b): <paramref name="delta"/> stops on, within the stops of
    /// <paramref name="progress"/>; from a name the bar lacks it goes on from the start (B18, K4). Leaving the hub at the
    /// start sets <see cref="DepartedUtc"/>, once: the time at the terminal to accept is no part of the round (D126).
    /// </summary>
    public Route Step(int delta, RouteProgress progress, DateTime now)
    {
        var at = Math.Clamp((progress.IndexOf(this) ?? 0) + delta, 0, progress.Stops.Count - 1);
        return this with { At = progress.NameAt(at), DepartedUtc = DepartedUtc ?? (at > 0 ? now : null) };
    }

    /// <summary>
    /// The bar follows the ticks (E(b) of T13.6): a line ticked at a later stop moves it there; the last open line of the
    /// stop it stands at ticked moves it to the next. Ticking back moves nothing; ‹ goes back by hand.
    /// </summary>
    public static Route Advance(Route route, RouteProgress before, RouteProgress after, DateTime now)
    {
        var stops = after.Stops.Count;
        if (before.Stops.Count != stops)
        {
            return route;
        }

        var ticked = Enumerable.Range(1, stops - 1).Where(i => after.Stops[i].LinesDone > before.Stops[i].LinesDone).DefaultIfEmpty(0).Max();
        var at = after.IndexOf(route) ?? 0;
        if (ticked > at)
        {
            route = route.Step(ticked - at, after, now);
            at = ticked;
        }

        return at >= 1 && at < stops - 1 && before.Stops[at].Open > 0 && after.Stops[at].Open == 0 ? route.Step(+1, after, now) : route;
    }

    /// <summary>
    /// "Finish plan" at the hub (T13.6 6b, D126): the run of the route. The reward is the filled placeholders' and the
    /// extras' as the plan read them (a placeholder's own where the scan read none), never an open one's; the crates are
    /// theirs; landings and long jumps (over <see cref="Loops.LongJumpGm"/>) are the stops'; the time runs from the
    /// departure (<see cref="RouteRun.Time"/>).
    /// </summary>
    /// <param name="ship">The overlay's ship: with the route's stations the loop's identity (T13.6c).</param>
    /// <param name="templates">The hauling data's templates: a direct run names its outbound template's rank, size and
    /// reward (<see cref="DirectContract"/>, T13.6c), looked up by uuid as <see cref="Adopt"/> does.</param>
    public static RouteRun Finish(
        Route route, SavedPlan? plan, RouteProgress progress, Positions positions, Ship ship, IReadOnlyList<HaulTemplate> templates, DateTime now)
    {
        var missions = plan?.Missions.Where(m => m.Contract is not null).ToDictionary(m => m.Contract!.Scan.Key) ?? [];
        HashSet<string> keys = [.. missions.Keys];
        var filled = route.Placeholders.Where(p => IsFilled(p, keys)).ToList();
        var extras = route.Extras.Where(missions.ContainsKey).ToList();
        HashSet<int> ids = [.. filled.Select(p => missions[p.FilledBy!].Id), .. extras.Select(k => missions[k].Id)];
        var reward = filled.Sum(p => missions[p.FilledBy!].Contract!.Reward ?? p.Reward ?? 0) + extras.Sum(k => missions[k].Contract!.Reward ?? 0);
        var crates = plan?.Plan.Crates.Count(c => ids.Contains(c.Mission)) ?? 0;

        var names = progress.Stops.Select(s => s.Name).ToList();
        var longJumps = names.Zip(names.Skip(1)).Count(leg =>
            positions.Find(route.System, leg.First) is { } a && positions.Find(route.System, leg.Second) is { } b && Positions.DistanceGm(a, b) > Loops.LongJumpGm);

        // A direct loop's first role is its contract (Loops.Directs); the template, not the placeholder, as the candidate has it.
        var direct = route.Kind == LoopKind.Direct && route.Outbound.FirstOrDefault() is { } outbound
            && templates.FirstOrDefault(t => t.Uuid == outbound.TemplateUuid) is { } template
            ? new DirectContract(template.Rank, template.Size, template.Reward)
            : null;

        return new(route.Name, route.StartedUtc, route.DepartedUtc, now, route.Hub, route.Kind, route.System,
            progress.Landings, crates, longJumps, reward, filled.Count, route.Placeholders.Count, extras.Count, ship.Id, route.Stations, direct);
    }

    /// <summary>
    /// "Start plan" takes the cargo (gate 6a, Martin 25 Nov, option 1): every accepted contract of <paramref name="plan"/>
    /// the route doesn't hold yet, in scan order, against the templates of the open placeholders. The scan key (D101) has no
    /// title, so each template lends its rank and size and <see cref="TemplateMatch"/> checks the rest (reward, commodities,
    /// bands, stops, places, D122). Only a Covalex contract that fits exactly one of these templates fills its first open
    /// placeholder; one contract fills at most one. Red Wind has no reward to check, so rank and size would rest on the
    /// template alone: such a contract, like every other one left, is an extra (U9.2), and its next accepted scan moves it
    /// into its placeholder (<see cref="Fill"/>, K3 as the fallback). An estimate (an offer) and a typed mission are no
    /// contract yet and stay out. Nothing new is kept: routes.json holds the keys as after a scan.
    /// </summary>
    /// <param name="plan">The overlay's plan; null without one.</param>
    /// <param name="templates">The hauling data's templates, to look the placeholders' up by uuid.</param>
    public static (Route Route, IReadOnlyList<Adoption> Adopted) Adopt(
        Route route, SavedPlan? plan, IReadOnlyList<HaulTemplate> templates, Positions positions)
    {
        if (plan is null)
        {
            return (route, []);
        }

        HashSet<string> keys = [.. plan.Missions.Select(m => m.Contract?.Scan.Key).OfType<string>()];
        HashSet<string> held = [.. route.Placeholders.Where(p => IsFilled(p, keys)).Select(p => p.FilledBy!), .. route.Extras];
        var byUuid = templates.ToDictionary(t => t.Uuid);
        HaulTemplate[] open =
        [
            .. route.Placeholders.Where(p => !IsFilled(p, keys)).Select(p => byUuid.GetValueOrDefault(p.TemplateUuid))
                .OfType<HaulTemplate>().Where(t => t.Contractor == HaulContractor.Covalex).DistinctBy(t => t.Uuid),
        ];

        var placeholders = route.Placeholders.ToList();
        List<string> extras = [.. route.Extras];
        List<Adoption> adopted = [];
        foreach (var mission in plan.Missions.Where(m => m.Contract?.Scan is { QuantitiesEstimated: false } s && !held.Contains(s.Key))
                     .OrderBy(m => m.Contract!.Scan.No))
        {
            var scan = mission.Contract!.Scan;
            var fits = open.Where(t => Fits(mission, t, positions)).ToList();
            var index = fits.Count == 1
                ? placeholders.FindIndex(p => p.TemplateUuid == fits[0].Uuid && !IsFilled(p, keys)) // a filled one holds a key of the plan
                : -1;
            if (index >= 0)
            {
                placeholders[index] = placeholders[index] with { FilledBy = scan.Key };
                adopted.Add(new(scan.No, placeholders[index].Id));
            }
            else
            {
                extras.Add(scan.Key);
                adopted.Add(new(scan.No, null));
            }
        }

        return adopted.Count == 0 ? (route, adopted) : (route with { Placeholders = placeholders, Extras = extras }, adopted);
    }

    // The mission as a scan of the template's rank and size would have seen it: one look of D122's tests.
    private static bool Fits(Mission mission, HaulTemplate template, Positions positions)
    {
        var items = mission.Stops.SelectMany(s => s.Items.Select(i => (s.Destination, Item: i))).ToList();
        var key = new ObservationKey(template.Contractor, template.Rank, template.Size, template.Direct, mission.Contract!.Reward ?? 0,
            [.. items.Select(x => x.Item.Commodity)]);
        var scan = new ObservedScan(key, null, [.. items.SelectMany(x => x.Item.Pickup ?? []).Distinct()],
            [.. items.Select(x => new ObservedDelivery(x.Destination, x.Item.Commodity, x.Item.Scu))], DateTime.UnixEpoch);
        return TemplateMatch.Find(Observation.Of(scan), [template], positions) is MatchResult.Matched;
    }

    /// <summary>
    /// Whether <paramref name="placeholder"/> is filled: its scan key is a mission's of the plan. The plan is the truth
    /// about the cargo (D125): an undo or a discard opens the placeholder again, routes.json keeps the key.
    /// </summary>
    /// <param name="keysInPlan">The scan keys of the plan's missions.</param>
    public static bool IsFilled(Placeholder placeholder, IReadOnlySet<string> keysInPlan) =>
        placeholder.FilledBy is { } key && keysInPlan.Contains(key);

    /// <summary>Whether an offer of <paramref name="placeholder"/>'s template was scanned at the terminal (K17, D133).</summary>
    public static bool IsSeen(Placeholder placeholder) => placeholder.SeenBy is not null;

    /// <summary>How many placeholders are filled (<see cref="IsFilled"/>).</summary>
    public int FilledCount(IReadOnlySet<string> keysInPlan) => Placeholders.Count(p => IsFilled(p, keysInPlan));

    // The open placeholders of the template(s) match names (any of the candidates if ambiguous, U5), in the route's order.
    private IEnumerable<Placeholder> OpenOf(MatchResult? match, IReadOnlySet<string> keysInPlan)
    {
        IReadOnlyList<string> uuids = match switch
        {
            MatchResult.Matched m => [m.Template.Uuid],
            MatchResult.Ambiguous a => [.. a.Candidates.Select(t => t.Uuid)],
            _ => [],
        };
        return Placeholders.Where(p => uuids.Contains(p.TemplateUuid) && !IsFilled(p, keysInPlan));
    }

    /// <summary>
    /// What an offer scanned at the terminal does to the route while it runs (K17, D133): it marks an open placeholder of
    /// its template with <paramref name="key"/> – the one it marked already, else the first without a mark, else the first
    /// (the last scan wins). The cargo stays as it is; only the accepted scan fills (<see cref="Fill"/>).
    /// </summary>
    /// <param name="match">The offer's template; null where the scan was no observation (title or reward unread).</param>
    /// <param name="key">The offer's scan key (D101), the same as its accepted contract's.</param>
    /// <param name="keysInPlan">The scan keys of the plan's missions.</param>
    public static (Route Route, SeeOutcome Outcome) See(Route route, MatchResult? match, string key, IReadOnlySet<string> keysInPlan)
    {
        if (match is not (MatchResult.Matched or MatchResult.Ambiguous))
        {
            return (route, new SeeOutcome.None());
        }

        var open = route.OpenOf(match, keysInPlan).ToList();
        if (open.FirstOrDefault(p => p.SeenBy == key) is { } marked)
        {
            return (route, new SeeOutcome.Seen(marked));
        }

        // Every open one marked by another offer: the last scan wins (condition of the K17 approval). It is the offer the
        // player has in front of him; two marks on one placeholder would have no picture.
        if ((open.FirstOrDefault(p => p.SeenBy is null) ?? open.FirstOrDefault()) is not { } target)
        {
            return (route, new SeeOutcome.AlreadyFilled());
        }

        var now = target with { SeenBy = key };
        return (route with { Placeholders = [.. route.Placeholders.Select(p => p.Id == target.Id ? now : p)] }, new SeeOutcome.Seen(now));
    }

    /// <summary>
    /// What a scan does to the route (U3, U9.2, D125). Only an accepted contract the plan took fills: an estimate (an
    /// offer, a view not told apart, D102) or a refused update leaves the route as it is. Then, in turn: a placeholder
    /// filled by this key already is <see cref="FillOutcome.AlreadyFilled"/>; the open placeholder of the matched template
    /// its offer marked (<see cref="Placeholder.SeenBy"/>, K17), else the first open one, takes the key (a key of the extras
    /// moves to it); a key among the extras is already there; anything else
    /// is an extra. <see cref="ScanChange.AlreadyInPlan"/> fills too (K3 of T13.6): the scan key (D101) has no title,
    /// so a contract scanned before the route started can only be placed by scanning it again.
    /// </summary>
    /// <param name="match">The scan's template (<see cref="TemplateMatch.Find"/>); null where the scan was no observation.</param>
    /// <param name="scan">The scan's identity as read, not the mission's: an offer after the accepted contract is an estimate.</param>
    /// <param name="keysInPlan">The scan keys of the plan after the scan.</param>
    public static (Route Route, FillOutcome Outcome) Fill(Route route, MatchResult? match, ScanIdentity scan, ScanChange change, IReadOnlySet<string> keysInPlan)
    {
        if (scan.QuantitiesEstimated || change == ScanChange.Refused)
        {
            return (route, new FillOutcome.NotAccepted());
        }

        if (route.Placeholders.FirstOrDefault(p => p.FilledBy == scan.Key) is { } filled)
        {
            return (route, new FillOutcome.AlreadyFilled(filled));
        }

        // The placeholder its offer marked first (K17, D133), else the first open one as before.
        var candidates = route.OpenOf(match, keysInPlan).ToList();
        if ((candidates.FirstOrDefault(p => p.SeenBy == scan.Key) ?? candidates.FirstOrDefault()) is { } open)
        {
            var now = open with { FilledBy = scan.Key };
            return (route with
            {
                Placeholders = [.. route.Placeholders.Select(p => p.Id == open.Id ? now : p)],
                Extras = [.. route.Extras.Where(k => k != scan.Key)],
            }, new FillOutcome.Filled(now));
        }

        return route.Extras.Contains(scan.Key)
            ? (route, new FillOutcome.AlreadyFilled(null))
            : (route with { Extras = [.. route.Extras, scan.Key] }, new FillOutcome.Extra());
    }
}

/// <summary>What "Start plan" did with one accepted contract of the cargo (<see cref="Route.Adopt"/>).</summary>
/// <param name="ScanNo">The mission's scan number (#n).</param>
/// <param name="PlaceholderId">The placeholder it filled; null for an extra.</param>
public sealed record Adoption(int ScanNo, int? PlaceholderId);

/// <summary>What an offer did to the route (<see cref="Route.See"/>, K17).</summary>
public abstract record SeeOutcome
{
    private SeeOutcome()
    {
    }

    /// <summary>The offer marks <paramref name="Placeholder"/> (newly or again).</summary>
    public sealed record Seen(Placeholder Placeholder) : SeeOutcome;

    /// <summary>Its template's placeholders are all filled: the offer of a contract the plan holds.</summary>
    public sealed record AlreadyFilled : SeeOutcome;

    /// <summary>No placeholder of the route has its template, or the offer was no observation.</summary>
    public sealed record None : SeeOutcome;
}

/// <summary>What a scan did to the route (<see cref="Route.Fill"/>).</summary>
public abstract record FillOutcome
{
    private FillOutcome()
    {
    }

    /// <summary>The scan filled <paramref name="Placeholder"/>.</summary>
    public sealed record Filled(Placeholder Placeholder) : FillOutcome;

    /// <summary>The scan's contract is in the route already: in <paramref name="Placeholder"/>, or among the extras (null).</summary>
    public sealed record AlreadyFilled(Placeholder? Placeholder) : FillOutcome;

    /// <summary>An accepted contract no placeholder took: it counts for the route (U9.2).</summary>
    public sealed record Extra : FillOutcome;

    /// <summary>An estimate or a refused update: the route is as it was.</summary>
    public sealed record NotAccepted : FillOutcome;
}
