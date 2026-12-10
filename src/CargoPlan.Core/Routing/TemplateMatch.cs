using System.Globalization;
using CargoPlan.Core.Text;
using static CargoPlan.Core.Json.EnumWords;

namespace CargoPlan.Core.Routing;

/// <summary>Which template an observation is (D122): exactly one, several the scan can't tell apart, or none and why.</summary>
public abstract record MatchResult
{
    private MatchResult()
    {
    }

    public sealed record Matched(HaulTemplate Template) : MatchResult;

    /// <param name="Candidates">At least two, in the order of the data.</param>
    public sealed record Ambiguous(IReadOnlyList<HaulTemplate> Candidates) : MatchResult;

    /// <param name="Reason">For the log: the first test no template passed, with the values that failed it.</param>
    public sealed record None(string Reason) : MatchResult;
}

/// <summary>
/// An observation to its template (T13.3, D122), after the names of one place are folded (B1) and the places resolved
/// against the positions as <see cref="PlaceMatch"/> does (B23, D140: exact, cleaned, a torn start, one letter off, the
/// body; the name as read stays in routes.json). Never by the title's text: the Red Wind card shows another title than the data (issue #22),
/// and the parts that matter (rank, size, direct) are in the key already.
/// <list type="number">
/// <item>Candidates: every template a scan of the contractor may be (<see cref="Board.Matchable"/>) of the key's rank and
/// size, and direct where the title tells it.</item>
/// <item>Covalex: the reward, fixed per variant (design §7.4). Red Wind: never, the data have none.</item>
/// <item>Commodities: each one read is one of the template's legs, as OCR may read it.</item>
/// <item>SCU per commodity: no delivery line below the smallest leg of it, none above the sum of its legs (a line may
/// carry several legs: one Red Wind drop-off of 200 SCU Carbon from two pickups of 25–175 each).</item>
/// <item>Stops: the many side of the form names as many places as the template draws, <c>min(stops, pool)</c> (a pool of
/// three repeats a station for four stops, design §2); several scans together at least that many.</item>
/// <item>Places: each in the template's pool, or the board's hub on an empty side (D121); a side without a pool and
/// hub (the system-wide templates) takes any place.</item>
/// <item>Area (K21a, D136, D122 addendum): a planetary or local (K21c, D138) template only where the places the positions
/// know lie in its area, one area for all (<see cref="BoardHubs.AreaOf"/>); the card names none.</item>
/// </list>
/// Where templates of several types pass, stellar goes before planetary and planetary before local: every match of a
/// scan before K21a and K21c stays as it was (Rookie Direct XS Silicon for 50,250 is stellar and planetary on Hurston's
/// L stations; no local key is another's in the pin). Several left of one type are ambiguous, as faction twins are (U5).
/// </summary>
public static class TemplateMatch
{
    public static MatchResult Find(Observation observation, IReadOnlyList<HaulTemplate> templates, Positions positions)
    {
        var key = observation.Key;
        var once = observation.Count == 1;
        var (pickupHits, destinationHits) = PlaceMatch.Of(observation, positions);
        var pickups = Places(pickupHits);
        var destinations = Places(destinationHits);
        var areas = Areas(pickupHits.Concat(destinationHits), positions);

        IEnumerable<HaulTemplate> candidates = Board.Matchable(templates, key.Contractor)
            .Where(t => t.Rank == key.Rank && t.Size == key.Size && (key.Direct is not { } direct || t.Direct == direct));
        (Func<HaulTemplate, bool> Passes, Func<string> Reason)[] tests =
        [
            (_ => true, () => $"no {Word(key.Contractor)} template of rank {Word(key.Rank)}, size {Word(key.Size)}{(key.Direct is { } d ? d ? ", direct" : ", not direct" : "")}"),
            (t => key.Contractor != HaulContractor.Covalex || t.Reward == key.Reward, () => $"no such template pays {key.Reward.ToString("N0", CultureInfo.InvariantCulture)} aUEC"),
            (t => observation.Scu.All(b => LegsOf(t, b.Commodity).Any()), () => $"no such template carries {string.Join(", ", observation.Scu.Select(b => b.Commodity))}"),
            (t => observation.Scu.All(b => InBand(LegsOf(t, b.Commodity).ToList(), b)), () => $"SCU outside the template's bands: {string.Join(", ", observation.Scu.Select(b => $"{b.Commodity} {b.Min}–{b.Max}"))}"),
            (t => FitsStops(t, pickups.Count, destinations.Count, once), () => $"{pickups.Count} pickups and {destinations.Count} drop-offs fit no such template's stops"),
            (t => InPools(BoardHubs.Pickups(t).Places, pickups) && InPools(BoardHubs.Dropoffs(t).Places, destinations),
                () => $"places outside the template's pools: {string.Join(", ", Outside(candidates, pickups, destinations))}"),
            (t => !OfThePlanet(t) || areas is [var area] && t.AreaKey == area, () => areas.Count == 0
                ? $"no planet's area among the places: {string.Join(", ", observation.Pickups.Concat(observation.Destinations))}"
                : $"places in more than one planet's area: {string.Join(", ", areas)}"),
        ];

        foreach (var (passes, reason) in tests)
        {
            var left = candidates.Where(passes).ToList();
            if (left.Count == 0)
            {
                return new MatchResult.None(reason());
            }

            candidates = left;
        }

        var found = Precedence.Select(type => candidates.Where(t => t.MissionType == type).ToList()).First(those => those.Count > 0);
        return found.Count == 1 ? new MatchResult.Matched(found[0]) : new MatchResult.Ambiguous(found);
    }

    /// <summary>Whether <paramref name="template"/> is planetary (K21a) or local (K21c): its area comes from a scan's places.</summary>
    internal static bool OfThePlanet(HaulTemplate template) => template.MissionType is HaulMissionType.Planetary or HaulMissionType.Local;

    // D122 addendum (K21c): which type answers where several pass; candidates are only of these (Board.Matchable).
    private static readonly HaulMissionType[] Precedence = [HaulMissionType.Stellar, HaulMissionType.Planetary, HaulMissionType.Local];

    /// <summary>
    /// <paramref name="observation"/> split by the area of its places (K21a, D136): one part per area its known places lie
    /// in, each with only those places; the whole where they lie in one area or none. The key has no area, so scans of one
    /// planetary or local variant on two planets are one observation; its parts are each planet's (<see cref="ObservedEdges.From"/>).
    /// </summary>
    internal static IReadOnlyList<Observation> ByArea(Observation observation, Positions positions)
    {
        var (pickups, destinations) = PlaceMatch.Of(observation, positions);
        string? AreaOf(PlaceHit hit) => hit.Position is { } position ? BoardHubs.AreaOf(position, positions) : null;
        var areas = Areas(pickups.Concat(destinations), positions);
        return areas.Count < 2
            ? [observation]
            : [.. areas.Select(area => observation with
            {
                Pickups = [.. pickups.Where(p => AreaOf(p) == area).Select(p => p.Read)],
                Destinations = [.. destinations.Where(p => AreaOf(p) == area).Select(p => p.Read)],
            })];
    }

    /// <summary>
    /// The stops of one side, each once: its position's name, or the name as read where none answers to it (B23:
    /// <see cref="PlaceMatch"/>). A place found by its body is a stop of its own (B23b, D140 addendum): two of Rayari's
    /// outposts "on Clio" are two stops, by the name as read in its anchor form (an OCR twin is one), and the pool sees Clio.
    /// </summary>
    private static List<Place> Places(IEnumerable<PlaceHit> hits) =>
    [
        .. hits.Select(h => h.Position is { } position
                ? new Place(position.Name, true, h.Step == PlaceStep.Body ? OcrText.AnchorForm(PlaceMatch.Cleaned(h.Read).Name) : position.Name)
                : new Place(h.Read, false, h.Read))
            .DistinctBy(p => p.Stop),
    ];

    /// <summary>The areas of the places a position answers to, each once, in order (K21a).</summary>
    private static List<string> Areas(IEnumerable<PlaceHit> hits, Positions positions) =>
    [
        .. hits.Select(h => h.Position is { } position ? BoardHubs.AreaOf(position, positions) : null)
            .OfType<string>()
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal),
    ];

    /// <summary>
    /// The places in no pool of any of <paramref name="candidates"/> on their side (B23: the log named every place, the
    /// ones that fit too); where each lies in some template's pool but none takes them all, every place.
    /// </summary>
    private static IEnumerable<string> Outside(IEnumerable<HaulTemplate> candidates, List<Place> pickups, List<Place> destinations)
    {
        var those = candidates.ToList();
        bool In(Place place, Func<HaulTemplate, IReadOnlyList<string>> side) =>
            those.Any(t => side(t) is var pool && (pool.Count == 0 || (place.Known && pool.Contains(place.Name, StringComparer.Ordinal))));
        string[] outside =
        [
            .. pickups.Where(p => !In(p, t => BoardHubs.Pickups(t).Places)).Concat(destinations.Where(p => !In(p, t => BoardHubs.Dropoffs(t).Places)))
                .Select(p => p.Name).Distinct(StringComparer.Ordinal),
        ];
        return outside.Length > 0 ? outside : pickups.Concat(destinations).Select(p => p.Name).Distinct(StringComparer.Ordinal);
    }

    private static IEnumerable<HaulLeg> LegsOf(HaulTemplate template, string commodity) =>
        template.Legs.Where(l => OcrText.AnchorForm(l.Commodity) == OcrText.AnchorForm(commodity));

    private static bool InBand(List<HaulLeg> legs, ScuBand band) =>
        legs.Count > 0 && band.Min >= legs.Min(l => l.MinScu) && band.Max <= legs.Sum(l => l.MaxScu);

    private static bool FitsStops(HaulTemplate template, int pickups, int destinations, bool once)
    {
        var (many, single, pool) = template.Shape switch
        {
            HaulShape.MultiToSingle => (pickups, destinations, template.PickupPool.Count),
            HaulShape.SingleToMulti => (destinations, pickups, template.DropoffPool.Count),
            _ => (destinations, pickups, 0),
        };
        var drawn = template.Shape == HaulShape.AToB ? 1 : pool > 0 ? Math.Min(template.Stops, pool) : template.Stops;

        // Several scans draw anew each time: their places together are at least one instance's.
        return once ? many == drawn && single <= 1 : many >= drawn;
    }

    // A side with places (pool or hub) takes only them; a place no position answers to is none of them.
    private static bool InPools(IReadOnlyList<string> pool, List<Place> places) =>
        pool.Count == 0 || places.All(place => place.Known && pool.Contains(place.Name, StringComparer.Ordinal));

    /// <param name="Known">A position answers to it, and <paramref name="Name"/> is that position's.</param>
    /// <param name="Stop">What makes it one stop: the position's name, or for a place on a body the name as read (B23b).</param>
    private sealed record Place(string Name, bool Known, string Stop);
}
