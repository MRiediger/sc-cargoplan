namespace CargoPlan.Core.Routing;

/// <summary>
/// The planet a place lies on (K19c.2 for the map's clusters, K21a for a scan's area, D136): by its parent, the planet of
/// the moon its parent names, or the planet its L code names (the L stations' parent is the star); for a scan's area
/// else the nearest planet (outposts without a parent, the gateways). Distances come from <see cref="Positions"/>.
/// </summary>
public static class Planets
{
    public const string PlanetType = "Planet";

    // Parent, moon, planet: deeper chains are no station's.
    private const int MaxParentSteps = 3;

    /// <summary>
    /// The planet of <paramref name="place"/> as the map's clusters take it: its parent's, its moon's or its L code's; null
    /// for a place of the star (gateways, Wikelo) and an L code no planet or two planets begin with.
    /// </summary>
    public static string? ByParentOrCode(StarPosition place, Positions positions) => ByParent(place, positions) ?? ByCode(place, positions);

    /// <summary>
    /// The planet of <paramref name="place"/>: a planet is its own, else <see cref="ByParentOrCode"/>, else the nearest
    /// planet of its system, the first in place order on a tie; null in a system without planets.
    /// </summary>
    public static string? Of(StarPosition place, Positions positions) =>
        place.Type == PlanetType ? place.Name : ByParentOrCode(place, positions) ?? Nearest(place, OfSystem(place.System, positions))?.Name;

    /// <summary>The planets of <paramref name="system"/>.</summary>
    public static StarPosition[] OfSystem(StarSystem system, Positions positions) =>
        [.. positions.All.Where(p => p.System == system && p.Type == PlanetType)];

    /// <summary>The planet with the least distance to <paramref name="place"/>, the first in place order on a tie; null without one.</summary>
    public static StarPosition? Nearest(StarPosition place, IEnumerable<StarPosition> planets) =>
        planets.OrderBy(p => Positions.DistanceGm(place, p)).ThenBy(p => p.Name, PlaceNames.Order).FirstOrDefault();

    // The planet the parent names, or the planet of the moon it names.
    private static string? ByParent(StarPosition place, Positions positions)
    {
        var parent = place.Parent;
        for (var step = 0; step < MaxParentSteps && parent is not null; step++)
        {
            var position = positions.Find(place.System, parent);
            if (position?.Type == PlanetType)
            {
                return parent;
            }

            parent = position?.Parent;
        }

        return null;
    }

    // "HUR-L1 …" → the one planet whose name begins with HUR; none when no planet or two do (MapClustersBaselineTests).
    private static string? ByCode(StarPosition place, Positions positions) =>
        PlaceNames.PlanetCode(place.Name) is { } code
        && OfSystem(place.System, positions).Where(p => p.Name.StartsWith(code, StringComparison.OrdinalIgnoreCase)).ToList() is [var only]
            ? only.Name
            : null;
}
