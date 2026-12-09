using CargoPlan.Core.Models;
using CargoPlan.Core.Text;

namespace CargoPlan.Core.Routing;

/// <summary>
/// The loop ranking (T13.4, D124, design §4.7): "which loop pays best for my ship, here or at another hub?", from the
/// templates (every contract of a board counts as offered, invariant 4) and what the scans saw. Greedy per station as
/// the recipe (D123), the order of the stations by the shortest round trip: no optimum over contracts and order, the
/// player chooses at the terminal. Pure: the same inputs give the same list.
/// </summary>
public static class Loops
{
    /// <summary>A leg longer than this is a long jump (design §4.7), in Gm; shorter legs are part of a landing's time.</summary>
    public const double LongJumpGm = 10;

    /// <summary>
    /// A Stanton ring takes every place of a role's pool up to this many (design §3: five L stations at most), a larger
    /// pool only the places the recipe sends it to (D123: the L stations first).
    /// </summary>
    public const int MaxRingStations = 5;

    // Up to this many stations every order is tried (8! = 40,320); more keep the place order.
    private const int MaxPermuted = 8;

    /// <summary>
    /// Two round trips this close, in Gm, are a tie (design §9.3 gives distances to ±0.1 Gm): a trip and its reverse
    /// always are, and at Seraphim L1 → L4 → L5 and L1 → L5 → L4 differ by less than 0.01 Gm.
    /// </summary>
    public const double TieGm = 0.1;

    /// <summary>
    /// Every loop for <paramref name="ship"/> at <paramref name="rank"/>: per Stanton hub its ring, its direct runs and
    /// shuttles, and its area's planetary (K21a, D136) and local (K21c, D138) runs and shuttles from where they pick up, the
    /// system-wide ring from
    /// <paramref name="hub"/>, a ring per Pyro station for <paramref name="faction"/> (null = both
    /// sides, a variant's two sides once). <paramref name="hub"/> is where the player is (routes.hub): the travel to each
    /// loop's start is measured from it, and the system-wide ring starts there. <paramref name="fits"/> keeps the planner's
    /// answers for the next ranking (after a scan nearly all are the same); the list is the same with or without it.
    /// </summary>
    public static IReadOnlyList<LoopCandidate> For(
        IReadOnlyList<HaulTemplate> templates,
        Positions positions,
        ObservedEdges edges,
        Ship ship,
        HaulRank rank,
        HaulFaction? faction,
        string hub,
        FitCache? fits = null)
    {
        var context = new Context(positions, edges, ship, CrateCap.Of(ship), positions.Find(StarSystem.Stanton, hub), fits);
        List<LoopCandidate> loops = [];
        foreach (var (areaKey, start) in BoardHubs.ByArea.OrderBy(h => h.Key, StringComparer.Ordinal))
        {
            var board = Board.For(templates, StarSystem.Stanton, areaKey, rank, null);
            if (Ring(board, start, context) is { } ring)
            {
                loops.Add(ring);
            }

            loops.AddRange(Directs(board, start, context));
            loops.AddRange(Shuttles(board, start, context));
            loops.AddRange(OfThePlanet(board, HaulMissionType.Planetary, context));
            loops.AddRange(OfThePlanet(board, HaulMissionType.Local, context));
        }

        loops.Add(LeoRing(Board.For(templates, StarSystem.Stanton, BoardHubs.ByArea.Keys.Min(StringComparer.Ordinal)!, rank, null), hub, context));

        var pyro = Board.For(templates, StarSystem.Pyro, Board.PyroSolar, rank, faction);
        pyro = pyro with { Templates = OneSide(pyro.Templates) };
        string[] starts = [.. pyro.Block(HaulMissionType.Stellar).Where(Carried).SelectMany(t => BoardHubs.Pickups(t).Places).Distinct(StringComparer.Ordinal).Order(PlaceNames.Order)];
        loops.AddRange(starts.Select(start => Ring(pyro, start, context)).OfType<LoopCandidate>());
        loops.AddRange(starts.SelectMany(start => Shuttles(pyro, start, context)));
        return loops;
    }

    /// <summary>
    /// The loops in the order of <paramref name="sort"/>, best first; those without the figure (no known reward) after
    /// them, those without contracts (a system-wide ring that needs scans) last. Ties by kind, start and stations.
    /// </summary>
    /// <param name="measured">The player's own times (T13.6c, D127): a loop with enough runs ranks per hour by them, the
    /// others by <paramref name="times"/>; null ranks every loop by the model.</param>
    public static IReadOnlyList<LoopCandidate> Rank(IEnumerable<LoopCandidate> loops, LoopSort sort, LoopTimes times, MeasuredTimes? measured = null) =>
    [
        .. loops
            .OrderBy(l => !l.HasNumbers)
            .ThenByDescending(l => Value(l, sort, times, measured) ?? double.NegativeInfinity)
            .ThenBy(l => l.Kind)
            .ThenBy(l => l.Start, PlaceNames.Order)
            .ThenBy(l => string.Join("|", l.Stations), StringComparer.Ordinal),
    ];

    /// <summary>The figure <paramref name="sort"/> ranks by; null without a reward (per crate also without crates).</summary>
    public static double? Value(LoopCandidate loop, LoopSort sort, LoopTimes times, MeasuredTimes? measured = null) => sort switch
    {
        LoopSort.PerHour => PerHour(loop, times, measured),
        LoopSort.PerLoop => loop.Reward,
        LoopSort.PerLanding => loop.PerLanding,
        LoopSort.PerCrate => loop.PerCrate,
        _ => throw new ArgumentOutOfRangeException(nameof(sort), sort, null),
    };

    /// <summary>
    /// aUEC per hour: by the median of the player's runs where there are enough (<see cref="MeasuredTimes.Usable"/>), else
    /// by the model (<see cref="LoopCandidate.PerHour"/>); never a mix. Reward per loop and per landing don't hang on time.
    /// </summary>
    public static double? PerHour(LoopCandidate loop, LoopTimes times, MeasuredTimes? measured) =>
        measured?.Usable(loop) is { } runs ? loop.Reward / runs.MedianMinutes * 60 : loop.PerHour(times);

    /// <summary>
    /// The order of <paramref name="stations"/> from <paramref name="start"/> and back with the shortest sum of distances
    /// (design §4.7). Every trip ties with its reverse: a tie goes to the trip that reaches a station of
    /// <paramref name="oneStop"/> (a contract with one destination, which opens room for the way back) first, then to the
    /// place order. More than <see cref="MaxPermuted"/> stations keep the place order.
    /// With <paramref name="before"/> (T13.7c, D130: a mission's pickup before its stops) a trip that breaks fewer of these
    /// wins first, so only where they can't all hold (two missions each way between two places) one breaks; more than
    /// <see cref="MaxPermuted"/> stations go to the nearest place whose pickups lie behind, else the nearest.
    /// </summary>
    internal static IReadOnlyList<string> Order(
        StarSystem system, string start, IReadOnlyList<string> stations, Positions positions, IReadOnlyCollection<string> oneStop,
        IReadOnlyCollection<(string Before, string After)>? before = null)
    {
        string[] ordered = [.. stations.Distinct(StringComparer.Ordinal).Where(s => s != start).Order(PlaceNames.Order)];
        (string Before, string After)[] rules = [.. (before ?? []).Where(r => r.Before != r.After && ordered.Contains(r.Before) && ordered.Contains(r.After)).Distinct()];
        if (ordered.Length > MaxPermuted)
        {
            return rules.Length == 0 ? ordered : Nearest(system, start, ordered, positions, rules);
        }

        if (ordered.Length == 0)
        {
            return ordered;
        }

        // Every order by index over the legs worked out once (T13.7c: a panel row asks this; 8 places took 130 ms with a
        // new array and two position lookups per leg). A trip sums its legs in the same order as before, so ties stay.
        string[] places = [start, .. ordered];
        var gm = new double[places.Length, places.Length];
        for (var i = 0; i < places.Length; i++)
        {
            for (var j = 0; j < places.Length; j++)
            {
                gm[i, j] = i == j ? 0 : Trip([places[i], places[j]], system, positions)[0];
            }
        }

        (int Before, int After)[] order = [.. rules.Select(r => (Array.IndexOf(ordered, r.Before), Array.IndexOf(ordered, r.After)))];
        var at = new int[ordered.Length];
        (int Broken, double Gm) Measure(int[] p)
        {
            var sum = gm[0, p[0] + 1];
            for (var k = 1; k < p.Length; k++)
            {
                sum += gm[p[k - 1] + 1, p[k] + 1];
            }

            for (var k = 0; k < p.Length; k++)
            {
                at[p[k]] = k;
            }

            var broken = 0;
            foreach (var (b, a) in order)
            {
                broken += at[b] > at[a] ? 1 : 0;
            }

            return (broken, sum + gm[p[^1] + 1, 0]);
        }

        var (fewest, shortest) = (int.MaxValue, double.MaxValue);
        foreach (var p in IndexPermutations(ordered.Length))
        {
            var (broken, length) = Measure(p);
            if (broken < fewest || (broken == fewest && length < shortest))
            {
                (fewest, shortest) = (broken, length);
            }
        }

        List<string[]> ties = [];
        foreach (var p in IndexPermutations(ordered.Length))
        {
            if (Measure(p) is var (broken, length) && broken == fewest && length <= shortest + TieGm)
            {
                ties.Add([.. p.Select(i => ordered[i])]);
            }
        }

        return ties
            .OrderBy(trip => FirstIndex(trip, oneStop))
            .ThenBy(trip => trip, Comparer<string[]>.Create(InPlaceOrder))
            .First();
    }

    // A ring from start (a Stanton hub, or a Pyro station): the recipe from there, every station its roles may draw, and
    // the best way back from each; null when nothing from there fits the ship.
    private static LoopCandidate? Ring(Board board, string start, Context context)
    {
        // In Pyro a ring keeps to as many stations as a Stanton one: a contract that would take it further stays.
        var recipe = board.System == StarSystem.Pyro
            ? Recipe.At(board, start, context.Ship, context.Edges, roles => roles.SelectMany(r => Possible(r, start, board.System, context.Positions)).Distinct().Count() <= MaxRingStations, context.Fits)
            : Recipe.At(board, start, context.Ship, context.Edges, fits: context.Fits);
        if (recipe.Outbound.Count == 0)
        {
            return null;
        }

        var places = recipe.Outbound.Select(r => (Role: r, Places: Possible(r, start, board.System, context.Positions))).ToArray();
        HashSet<string> oneStop = [.. places.Where(p => p.Role.Template.Shape != HaulShape.SingleToMulti && p.Places.Count == 1).Select(p => p.Places[0])];
        var stations = Order(board.System, start, [.. places.SelectMany(p => p.Places)], context.Positions, oneStop);
        var returns = Recipe.WaysBack(board, stations, start, context.Ship, context.Cap, context.Fits);
        return Candidate(LoopKind.LocalRing, board.System, start, stations, [.. recipe.Outbound, .. returns], context);
    }

    // Per direct template from the hub (the area's stellar block, or system-wide with an edge a scan saw from it): to its farthest place and
    // back, with a way back if one fits; runs that differ only in their commodity are one row.
    private static IEnumerable<LoopCandidate> Directs(Board board, string hub, Context context)
    {
        IEnumerable<(HaulTemplate Template, IReadOnlyList<string> Places)> directs =
        [
            .. board.Block(HaulMissionType.Stellar).Where(t => t.Direct && BoardHubs.Pickups(t).Places.Contains(hub))
                .Select(t => (t, Seen(t, hub, context.Edges) is { Count: > 0 } seen ? seen : BoardHubs.Dropoffs(t).Places)),
            .. board.Templates.Where(t => t.Direct && t.AreaKey == Board.StantonWide).Select(t => (t, Seen(t, hub, context.Edges))),
        ];

        return Runs(board.System, hub, directs, to => Recipe.WaysBack(board, [to], hub, context.Ship, context.Cap, context.Fits), context);
    }

    // Each direct from start to the farthest of its places and back, with the first way back from there that fits; runs
    // that differ only in their commodity are one row.
    private static IEnumerable<LoopCandidate> Runs(
        StarSystem system, string start, IEnumerable<(HaulTemplate Template, IReadOnlyList<string> Places)> directs, Func<string, IReadOnlyList<RecipeRole>> waysBack, Context context)
    {
        List<LoopCandidate> runs = [];
        foreach (var (template, places) in directs.Where(d => Carried(d.Template)))
        {
            if (Farthest(system, start, places, context.Positions) is not { } to)
            {
                continue;
            }

            var role = Recipe.Role(template, [to], context.Cap, start);
            if (!Recipe.Fits(context.Ship, context.Cap, [role], context.Fits))
            {
                continue;
            }

            // A run lands only at its place: a way back with one pickup there (a ring of one station takes no other).
            RecipeRole[] contracts = [role, .. waysBack(to)];
            runs.Add(Candidate(LoopKind.Direct, system, start, [to], contracts, context));
        }

        return runs
            .GroupBy(r => (r.Contracts[0].Template.Title, r.Reward, r.Stations[0], r.Crates, r.Observed, Back: r.Contracts.Count > 1 ? r.Contracts[1].Template.Uuid : null))
            .Select(g => g.MinBy(r => r.Contracts[0].Template.Uuid, StringComparer.Ordinal)! with { Alike = g.Count() });
    }

    // From start to each place a contract of the board goes to and back (K20, D135): every contract there that fits the
    // empty ship (directs too, all go to one place), then every one back, which is empty again there, accepted at the
    // place; a row only where both ways have one, else it is a direct run.
    private static IEnumerable<LoopCandidate> Shuttles(Board board, string start, Context context) =>
        Shuttles(
            board.System,
            start,
            board.Block(HaulMissionType.Stellar).Where(t => PlaceToPlace(t) && BoardHubs.Pickups(t).Places.Contains(start)).SelectMany(t => BoardHubs.Dropoffs(t).Places)
                .Concat(board.Templates.Where(t => t.AreaKey == Board.StantonWide && PlaceToPlace(t)).SelectMany(t => Seen(t, start, context.Edges))),
            (from, to) => Between(board, from, to, context),
            context);

    private static IEnumerable<LoopCandidate> Shuttles(StarSystem system, string start, IEnumerable<string> to, Func<string, string, RecipeRole[]> between, Context context)
    {
        string[] places = [.. to.Where(p => p != start).Distinct(StringComparer.Ordinal).Order(PlaceNames.Order)];
        foreach (var place in places)
        {
            var outbound = Recipe.Pick(between(start, place), context.Ship, context.Cap, [], fits: context.Fits, directs: Recipe.MaxContracts);
            var back = outbound.Count == 0
                ? []
                : Recipe.Pick(between(place, start), context.Ship, context.Cap, [], fits: context.Fits, directs: Recipe.MaxContracts);
            if (back.Count > 0)
            {
                yield return Candidate(LoopKind.Shuttle, system, start, [place], [.. outbound, .. back.Select(r => Recipe.AcceptedAt(r, place, start))], context);
            }
        }
    }

    // K21a (D136), K21c (D138): the area's planetary or local contracts as direct runs and shuttles from each place they
    // pick up at (a pool of up to five places, or where a scan saw them leave, PlanetaryReach), ways back only of the same
    // type, so a row is never both; never in the hub's ring or the LEO ring. The travel is from routes.hub as for every loop.
    private static IEnumerable<LoopCandidate> OfThePlanet(Board board, HaulMissionType type, Context context)
    {
        HaulTemplate[] block = [.. board.Block(type).Where(Carried)];
        var edges = context.Edges;
        bool PicksUpAt(HaulTemplate t, string place) => PlanetaryReach.PicksUpAt(t, place, edges);

        RecipeRole[] Between(string from, string to) =>
        [
            .. block.Where(t => PlanetaryReach.PlaceToPlace(t) && PicksUpAt(t, from) && PlanetaryReach.To(t, from, edges).Contains(to))
                .Select(t => Recipe.Role(t, [to], context.Cap, from)),
        ];

        foreach (var start in PlanetaryReach.Starts(block, edges))
        {
            var directs = block.Where(t => t.Direct && PicksUpAt(t, start)).Select(t => (t, PlanetaryReach.To(t, start, edges)));
            IReadOnlyList<RecipeRole> WaysBack(string to) =>
                Recipe.WaysBack(block, [to], start, PicksUpAt, (t, at) => PlanetaryReach.To(t, at, edges).Contains(start), context.Ship, context.Cap, context.Fits);
            foreach (var run in Runs(board.System, start, directs, WaysBack, context))
            {
                yield return run;
            }

            var places = block.Where(t => PlanetaryReach.PlaceToPlace(t) && PicksUpAt(t, start)).SelectMany(t => PlanetaryReach.To(t, start, edges));
            foreach (var shuttle in Shuttles(board.System, start, places, Between, context))
            {
                yield return shuttle;
            }
        }
    }

    // The board's contracts from one place to another: the area's stellar block by their pools (the hub for an empty side,
    // D121), the system-wide ones along an edge a scan saw.
    private static RecipeRole[] Between(Board board, string from, string to, Context context) =>
    [
        .. board.Block(HaulMissionType.Stellar).Where(t => PlaceToPlace(t) && BoardHubs.Pickups(t).Places.Contains(from) && BoardHubs.Dropoffs(t).Places.Contains(to))
            .Concat(board.Templates.Where(t => t.AreaKey == Board.StantonWide && PlaceToPlace(t) && context.Edges.Of(t).Any(e => e.From == from && e.To == to)))
            .Select(t => Recipe.Role(t, [to], context.Cap, from)),
    ];

    // A shuttle's contract: one pickup, one drop-off (never several stops), a size the recipe carries.
    private static bool PlaceToPlace(HaulTemplate template) => template.Shape == HaulShape.AToB && Carried(template);

    // The four Stanton hubs from the player's, in the shortest order; at each the system-wide contracts a scan saw from
    // there to a hub still ahead, picked as the recipe picks, with what is still aboard (design §8.6). Without an edge
    // from a hub it names the first such hub.
    private static LoopCandidate LeoRing(Board board, string hub, Context context)
    {
        string[] hubs = [.. BoardHubs.ByArea.OrderBy(h => h.Key, StringComparer.Ordinal).Select(h => h.Value)];
        var start = hubs.Contains(hub) ? hub : hubs[0];
        HaulTemplate[] wide = [.. board.Templates.Where(t => t.AreaKey == Board.StantonWide && Carried(t))];
        var edges = context.Edges;

        HashSet<string> oneStop = [.. wide.Where(t => t.Shape != HaulShape.SingleToMulti).SelectMany(t => edges.Of(t)).Where(e => e.From == start).Select(e => e.To)];
        var stations = Order(StarSystem.Stanton, start, [.. hubs], context.Positions, oneStop);
        string[] trip = [start, .. stations];
        HashSet<string> observed = [.. hubs.Where(h => wide.Any(t => edges.Of(t).Any(e => e.From == h && hubs.Contains(e.To))))];

        List<RecipeRole> aboard = [];
        List<RecipeRole> taken = [];
        for (var i = 0; i < trip.Length; i++)
        {
            HashSet<string> ahead = [.. trip.Skip(i + 1), start];
            aboard = [.. aboard.Select(r => Ahead(r, ahead)).OfType<RecipeRole>()];
            RecipeRole[] candidates =
            [
                .. wide.Select(t => Recipe.Role(t, [.. edges.Of(t).Where(e => e.From == trip[i] && ahead.Contains(e.To)).Select(e => e.To)], context.Cap, trip[i]))
                    .Where(r => r.Destinations.Count > 0),
            ];
            var picked = Recipe.Pick(candidates, context.Ship, context.Cap, aboard, fits: context.Fits);

            // Taken on the way: accepted at this hub, not at the start (T13.7b, D125 addendum: the bar listed them at the start).
            var here = i == 0 ? picked : [.. picked.Select(r => Recipe.AcceptedAt(r, trip[i], start))];
            aboard.AddRange(here);
            taken.AddRange(here);
        }

        var loop = Candidate(LoopKind.SystemWide, StarSystem.Stanton, start, stations, taken, context);
        return loop with { Observed = observed.Count, Total = hubs.Length, NeedsScansAt = trip.FirstOrDefault(h => !observed.Contains(h)) };
    }

    /// <summary>
    /// The player's own route (T13.7b, D129; T13.7c, D130) with the ranking's figures (A1: the same sums, crates and long
    /// jumps); it is never a row of the ranking. No travel: it starts at its board's hub.
    /// </summary>
    internal static LoopCandidate Custom(StarSystem system, string start, IReadOnlyList<string> stations, IReadOnlyList<RecipeRole> roles, CustomContext custom) =>
        Candidate(LoopKind.Custom, system, start, stations, roles, new Context(custom.Positions, custom.Edges, custom.Ship, CrateCap.Of(custom.Ship), null, custom.Fits));

    // The figures of a loop from its contracts: rewards from the data or a scan, crates at the largest seen, long legs.
    private static LoopCandidate Candidate(LoopKind kind, StarSystem system, string start, IReadOnlyList<string> stations, IReadOnlyList<RecipeRole> contracts, Context context)
    {
        long?[] rewards = [.. contracts.Select(c => c.Template.Reward ?? context.Edges.RewardOf(c.Template))];
        var known = rewards.OfType<long>().ToArray();
        var legs = Trip([start, .. stations, start], system, context.Positions);
        return new(
            kind,
            system,
            start,
            stations,
            contracts,
            known.Length > 0 ? known.Sum() : null,
            known.Length > 0 && known.Length < rewards.Length,
            contracts.Sum(c => Crates(c.Template, context)),
            legs.Count(gm => gm > LongJumpGm),
            Travel(start, system, context),
            contracts.Count(c => context.Edges.ScuOf(c.Template) is not null),
            contracts.Count,
            SurfaceLandings: new[] { start }.Concat(stations).Count(p => context.Positions.Find(system, p) is { } at && !MapNodes.IsStation(at)));
    }

    // Each leg at the largest SCU a scan saw of its commodity, at most its band; else its upper band.
    private static int Crates(HaulTemplate template, Context context)
    {
        var seen = context.Edges.ScuOf(template);
        return template.Legs.Sum(leg =>
        {
            var scu = seen?.FirstOrDefault(b => OcrText.AnchorForm(b.Commodity) == OcrText.AnchorForm(leg.Commodity)) is { } band
                ? Math.Min(leg.MaxScu, band.Max)
                : leg.MaxScu;
            return CrateMix.Decompose(scu, leg.Container, context.Cap).Count;
        });
    }

    private static double? Travel(string start, StarSystem system, Context context) =>
        context.Origin is { } origin && context.Positions.Find(system, start) is { } to ? Positions.DistanceGm(origin, to) : null;

    // The stations a role may take the ring to. Where the data name none (system-wide): where the scans saw it go. In
    // Stanton, a stellar block's pool is the planet's L stations, and any of them may be drawn (worst case, design §3); a
    // larger pool gives the recipe's places. In Pyro a pool names places all over the system, and a ring of their union
    // would visit every one: the player takes the instances that go near, so the nearest drop-offs, as many as the
    // stops, and for a multi-to-single its other pickups, the nearest too.
    private static IReadOnlyList<string> Possible(RecipeRole role, string start, StarSystem system, Positions positions)
    {
        var template = role.Template;
        string[] pool = [.. BoardHubs.Dropoffs(template).Places.Where(p => p != start)];
        if (pool.Length == 0)
        {
            return role.Destinations;
        }

        if (system != StarSystem.Pyro)
        {
            return pool.Length <= MaxRingStations ? pool : role.Destinations;
        }

        IEnumerable<string> Nearest(IEnumerable<string> places, int count) =>
            places.Where(p => p != start).OrderBy(p => Trip([start, p], system, positions)[0]).ThenBy(p => p, PlaceNames.Order).Take(count);

        return template.Shape switch
        {
            HaulShape.SingleToMulti => [.. Nearest(pool, template.Stops)],
            HaulShape.MultiToSingle => [.. Nearest(BoardHubs.Pickups(template).Places, template.Stops - 1), .. Nearest(pool, 1)],
            _ => [.. Nearest(pool, 1)],
        };
    }

    // The places a scan saw a template go to from hub.
    private static IReadOnlyList<string> Seen(HaulTemplate template, string hub, ObservedEdges edges) =>
        [.. edges.Of(template).Where(e => e.From == hub).Select(e => e.To).Distinct(StringComparer.Ordinal)];

    // The place of places farthest from hub, a tie to the place order: an instance may draw any of them (worst case).
    private static string? Farthest(StarSystem system, string hub, IReadOnlyList<string> places, Positions positions) =>
        places.Where(p => p != hub)
            .OrderByDescending(p => Trip([hub, p], system, positions)[0])
            .ThenBy(p => p, PlaceNames.Order)
            .FirstOrDefault();

    // The role with only its legs still to go to a place of ahead; null when none is left. The custom route walks its
    // stations the same way (CustomPlan).
    internal static RecipeRole? Ahead(RecipeRole role, IReadOnlySet<string> ahead)
    {
        var left = role.Template.Legs.Select((leg, i) => (Leg: leg, To: role.Destinations[i % role.Destinations.Count])).Where(x => ahead.Contains(x.To)).ToArray();
        return left.Length == 0
            ? null
            : role with { Template = role.Template with { Legs = [.. left.Select(x => x.Leg)] }, Destinations = [.. left.Select(x => x.To)] };
    }

    // Never a Large or Bulk size, as the recipe (design §3).
    private static bool Carried(HaulTemplate template) => template.Size is not (HaulSize.Large or HaulSize.Bulk);

    // A variant's two sides (faction twins, D122) once: the scan can't tell them apart, and both would count twice.
    private static IReadOnlyList<HaulTemplate> OneSide(IReadOnlyList<HaulTemplate> templates)
    {
        List<HaulTemplate> kept = [];
        foreach (var template in templates.OrderBy(t => t.Uuid, StringComparer.Ordinal))
        {
            if (!kept.Any(k => ObservedEdges.FactionTwins([k, template])))
            {
                kept.Add(template);
            }
        }

        return kept;
    }

    // The legs of a trip in Gm; a place without a position counts 0.
    private static double[] Trip(IReadOnlyList<string> places, StarSystem system, Positions positions) =>
    [
        .. places.Zip(places.Skip(1)).Select(p =>
            positions.Find(system, p.First) is { } a && positions.Find(system, p.Second) is { } b ? Positions.DistanceGm(a, b) ?? 0 : 0),
    ];

    // Too many places to try every order: the nearest place none of whose pickups is still to come, ties to the place
    // order; when every place waits for another (a cycle), the nearest.
    private static string[] Nearest(StarSystem system, string start, string[] places, Positions positions, IReadOnlyList<(string Before, string After)> rules)
    {
        List<string> left = [.. places];
        List<string> trip = [];
        var at = start;
        while (left.Count > 0)
        {
            var free = left.Where(p => !rules.Any(r => r.After == p && left.Contains(r.Before))).ToList();
            var next = (free.Count > 0 ? free : left).OrderBy(p => Trip([at, p], system, positions)[0]).ThenBy(p => p, PlaceNames.Order).First();
            trip.Add(next);
            left.Remove(next);
            at = next;
        }

        return [.. trip];
    }

    private static int FirstIndex(string[] trip, IReadOnlyCollection<string> oneStop)
    {
        var index = Array.FindIndex(trip, oneStop.Contains);
        return index < 0 ? trip.Length : index;
    }

    private static int InPlaceOrder(string[] a, string[] b)
    {
        foreach (var (x, y) in a.Zip(b))
        {
            var order = PlaceNames.Order.Compare(x, y);
            if (order != 0)
            {
                return order;
            }
        }

        return a.Length.CompareTo(b.Length);
    }

    // Every order of 0 … n − 1 once (Heap's algorithm), in one array changed in place: copy what is kept.
    // Source: B. R. Heap, "Permutations by Interchanges", The Computer Journal 6 (3), 1963, doi:10.1093/comjnl/6.3.293
    private static IEnumerable<int[]> IndexPermutations(int n)
    {
        var a = Enumerable.Range(0, n).ToArray();
        var c = new int[n];
        yield return a;
        var i = 0;
        while (i < n)
        {
            if (c[i] < i)
            {
                var j = i % 2 == 0 ? 0 : c[i];
                (a[j], a[i]) = (a[i], a[j]);
                yield return a;
                c[i]++;
                i = 0;
            }
            else
            {
                c[i] = 0;
                i++;
            }
        }
    }

    private sealed record Context(Positions Positions, ObservedEdges Edges, Ship Ship, CrateCap Cap, StarPosition? Origin, FitCache? Fits);
}
