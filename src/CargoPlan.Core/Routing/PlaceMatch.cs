using System.Text.RegularExpressions;
using CargoPlan.Core.Text;

namespace CargoPlan.Core.Routing;

/// <summary>How the matching found the position of a place a scan names (B23, D140), in the order it tries.</summary>
public enum PlaceStep
{
    /// <summary>The name as read: its B1 key is a key of the position (name, name without L code, a contract name).</summary>
    Exact,

    /// <summary>Cut at a question, without a dangling preposition or where it lies ("Teasa Spaceport in Lorville").</summary>
    Cleaned,

    /// <summary>The start of one position's key ("NB Int" of "NB Int. Spaceport").</summary>
    Prefix,

    /// <summary>The start of several, one of them in the area of the scan's other places ("Covalex Distribution").</summary>
    PrefixInArea,

    /// <summary>One letter off one position's key ("Port Tressiler"); the app logs each.</summary>
    Distance,

    /// <summary>A place no position answers to on a body that is one ("Rayari McGrath Research Outpost on Clio" → Clio).</summary>
    Body,
}

/// <param name="Read">The name as the observation holds it, which stays in routes.json.</param>
/// <param name="Position">Null where no position answers to it, or several do.</param>
/// <param name="Step">How; null with no position.</param>
public sealed record PlaceHit(string Read, StarPosition? Position, PlaceStep? Step);

/// <summary>
/// The places of an observation as the matching resolves them (B23, D140). <see cref="Positions.Resolve"/> stays exact
/// for everything that names a place (the file keeps what was read: E3 of T13.3a renames by it, nothing else); here the
/// steps of <see cref="PlaceStep"/> follow where it finds none. The scans before B23 hold names the parser tore ("NB Int",
/// "HDPC-Cassillo on"); the cards name places the positions hold only as their body (the Rayari outposts on Clio, which
/// the pools name "Clio").
/// </summary>
public static partial class PlaceMatch
{
    /// <summary>A torn name counts from five characters of its B1 key on ("NB Int").</summary>
    public const int MinPrefixLength = 5;

    /// <summary>One letter off counts from eight characters of its B1 key on (Martin, B23).</summary>
    public const int MinDistanceLength = 8;

    /// <summary>One name alone, without the area of others: a plan's destination (route bar, map).</summary>
    public static PlaceHit One(StarSystem system, string read, Positions positions) => Find(system, read, positions).Hit;

    /// <summary>The places of <paramref name="observation"/>, each side apart, see the other overload.</summary>
    public static (IReadOnlyList<PlaceHit> Pickups, IReadOnlyList<PlaceHit> Destinations) Of(Observation observation, Positions positions) =>
        Of(observation.Key.System, observation.Pickups, observation.Destinations, positions);

    /// <summary>
    /// Each place of both sides; a torn name of several places is the one in the area of the others (one area, by the
    /// places found without it). On each side an unknown name that starts another of its side is left out: the
    /// observations before B23 hold "Rayari Cantwell" beside "Rayari Cantwell Research Outpost", one stop.
    /// </summary>
    public static (IReadOnlyList<PlaceHit> Pickups, IReadOnlyList<PlaceHit> Destinations) Of(
        StarSystem system, IReadOnlyList<string> pickups, IReadOnlyList<string> destinations, Positions positions)
    {
        var found = pickups.Concat(destinations).Select(read => Find(system, read, positions)).ToList();
        string[] areas =
        [
            .. found.Select(f => f.Hit.Position).OfType<StarPosition>()
                .Select(p => BoardHubs.AreaOf(p, positions)).OfType<string>()
                .Distinct(StringComparer.Ordinal),
        ];
        var hits = found.Select(f => f.Starts.Count > 1 && areas is [var area]
                && f.Starts.Where(p => BoardHubs.AreaOf(p, positions) == area).ToList() is [var one]
            ? f.Hit with { Position = one, Step = PlaceStep.PrefixInArea }
            : f.Hit).ToList();
        return (WithoutTornStarts(hits[..pickups.Count]), WithoutTornStarts(hits[pickups.Count..]));
    }

    /// <summary>
    /// The names of <paramref name="observations"/> resolved one letter off, each once, first seen first: the app logs
    /// them (P3 of B23), so a wrong guess shows.
    /// </summary>
    public static IReadOnlyList<PlaceHit> ByDistance(IEnumerable<Observation> observations, Positions positions) =>
    [
        .. observations.Select(o => Of(o, positions)).SelectMany(sides => sides.Pickups.Concat(sides.Destinations))
            .Where(h => h.Step == PlaceStep.Distance).DistinctBy(h => h.Read, StringComparer.Ordinal),
    ];

    // The hit, and where its name is the start of several places, those.
    private static (PlaceHit Hit, IReadOnlyList<StarPosition> Starts) Find(StarSystem system, string read, Positions positions)
    {
        if (positions.Resolve(system, read) is { } exact)
        {
            return (new(read, exact, PlaceStep.Exact), []);
        }

        var (name, body) = Cleaned(read);
        if (positions.Resolve(system, name) is { } cleaned)
        {
            return (new(read, cleaned, PlaceStep.Cleaned), []);
        }

        var key = DestinationNames.Key(name);
        var starts = key.Length >= MinPrefixLength ? positions.StartingWith(system, key) : [];
        if (starts is [var only])
        {
            return (new(read, only, PlaceStep.Prefix), []);
        }

        if (starts.Count > 1)
        {
            return (new(read, null, null), starts);
        }

        if (key.Length >= MinDistanceLength && positions.OneEditFrom(system, key) is [var near])
        {
            return (new(read, near, PlaceStep.Distance), []);
        }

        return body is not null && positions.Resolve(system, body) is { } onBody
            ? (new(read, onBody, PlaceStep.Body), [])
            : (new(read, null, null), []);
    }

    /// <summary>
    /// The name without what follows a question ("Workcenter? By the way …"), its end's punctuation, a preposition the
    /// line break left ("HDPC-Cassillo on") and where it lies (" on Hurston", " in Lorville", " at …'s L2 Lagrange point",
    /// " above microTech"); the body: the first word after " on " or " in ", a surface's planet, moon or city.
    /// </summary>
    internal static (string Name, string? Body) Cleaned(string read)
    {
        var name = Question.Replace(Whitespace.Replace(read, " ").Trim(), "").TrimEnd('.', ',', ';', ':').Trim();
        name = DanglingPreposition.Replace(name, "");
        return WhereItLies.Match(name) is { Success: true } where
            ? (where.Groups["name"].Value, where.Groups["on"].Success ? where.Groups["body"].Value : null)
            : (name, null);
    }

    // Unknown names that start another name of their side, in its B1 key.
    private static IReadOnlyList<PlaceHit> WithoutTornStarts(List<PlaceHit> side)
    {
        string[] keys = [.. side.Select(h => DestinationNames.Key(Cleaned(h.Read).Name))];
        return
        [
            .. side.Where((h, i) => h.Position is not null
                || !keys.Where((k, j) => j != i && k.Length > keys[i].Length).Any(k => k.StartsWith(keys[i], StringComparison.Ordinal))),
        ];
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace { get; }

    [GeneratedRegex(@"\s*[?!].*$", RegexOptions.CultureInvariant)]
    private static partial Regex Question { get; }

    [GeneratedRegex(@"\s+(?:on|in|at|above)$", RegexOptions.CultureInvariant)]
    private static partial Regex DanglingPreposition { get; }

    [GeneratedRegex(@"^(?<name>.+?)\s+(?:(?<on>on|in)|at|above)\s+(?<body>[^\s']+)", RegexOptions.CultureInvariant)]
    private static partial Regex WhereItLies { get; }
}
