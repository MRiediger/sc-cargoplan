using CargoPlan.Core.Routing;

namespace CargoPlan.Core.Tests;

/// <summary>
/// One scan of every Covalex template of a kind in Stanton, made from the templates (K21a): the golden and the timing of
/// the loops need edges without anybody's routes.json. Deterministic, not realistic: each leg at its upper band, places
/// from the pools, where a pool is empty a hub or a place of the area.
/// </summary>
internal static class SyntheticScans
{
    private static readonly DateTime Monday = new(2026, 11, 23, 10, 0, 0, DateTimeKind.Utc);

    private static string[] Hubs => [.. BoardHubs.ByArea.OrderBy(h => h.Key, StringComparer.Ordinal).Select(h => h.Value)];

    /// <summary>
    /// Every stellar template, in uuid order: from its pickup (the hub for an empty side, D121; a hub in turn for a
    /// system-wide one) to its drop-offs (the other hubs where the data name none).
    /// </summary>
    public static Observations Stellar(IReadOnlyList<HaulTemplate> templates)
    {
        var observations = Observations.Empty;
        var turn = 0;
        foreach (var t in Of(templates, HaulMissionType.Stellar))
        {
            var hub = Hubs[turn++ % Hubs.Length];
            IReadOnlyList<string> pickups = BoardHubs.Pickups(t).Places is { Count: > 0 } pool ? pool : [hub];
            string[] dropoffs = [.. (BoardHubs.Dropoffs(t).Places is { Count: > 0 } drop ? drop : Hubs).Where(p => p != pickups[0]).Distinct()];
            observations = Record(observations, t, pickups, dropoffs);
        }

        return observations;
    }

    /// <summary>
    /// Every planetary template, in uuid order: from its pickup pool, else its area's hub (scanned there, as Everus →
    /// HDPC-Cassillo, design §1), to its drop-off side (the hub beside a pickup pool, B23), else the places the area's
    /// planetary pools name, in place order.
    /// </summary>
    public static Observations Planetary(IReadOnlyList<HaulTemplate> templates)
    {
        var observations = Observations.Empty;
        foreach (var t in Of(templates, HaulMissionType.Planetary))
        {
            string[] area =
            [
                .. templates.Where(o => o.MissionType == HaulMissionType.Planetary && o.AreaKey == t.AreaKey)
                    .SelectMany(o => o.PickupPool.Concat(o.DropoffPool)).Distinct().Order(PlaceNames.Order),
            ];
            IReadOnlyList<string> pickups = BoardHubs.Pickups(t).Places is { Count: > 0 } pool ? pool : [BoardHubs.ByArea[t.AreaKey]];
            string[] dropoffs = [.. (BoardHubs.Dropoffs(t).Places is { Count: > 0 } drop ? drop : area).Where(p => p != pickups[0]).Distinct()];
            observations = Record(observations, t, pickups, dropoffs);
        }

        return observations;
    }

    /// <summary>
    /// Every local template (K21c, D138), in uuid order: from its pickup pool, else the places the area's local pools name
    /// in place order (no hub stands in, D121; a multi-to-single takes as many as its stops), to its drop-off pool, else
    /// those places.
    /// </summary>
    public static Observations Local(IReadOnlyList<HaulTemplate> templates)
    {
        var observations = Observations.Empty;
        foreach (var t in Of(templates, HaulMissionType.Local))
        {
            string[] area =
            [
                .. templates.Where(o => o.MissionType == HaulMissionType.Local && o.AreaKey == t.AreaKey)
                    .SelectMany(o => o.PickupPool.Concat(o.DropoffPool)).Distinct().Order(PlaceNames.Order),
            ];
            IReadOnlyList<string> pickups = t.PickupPool.Count > 0 ? t.PickupPool : area;
            string[] dropoffs = [.. (t.DropoffPool.Count > 0 ? t.DropoffPool : area).Where(p => p != pickups[0]).Distinct()];
            observations = Record(observations, t, pickups, dropoffs);
        }

        return observations;
    }

    private static IEnumerable<HaulTemplate> Of(IEnumerable<HaulTemplate> templates, HaulMissionType type) =>
        templates.Where(t => t.Contractor == HaulContractor.Covalex && t.MissionType == type && t.System == StarSystem.Stanton)
            .OrderBy(t => t.Uuid, StringComparer.Ordinal);

    // One scan of t: the many side as many places as it draws, every leg at its upper band.
    private static Observations Record(Observations observations, HaulTemplate t, IReadOnlyList<string> pickups, string[] dropoffs)
    {
        if (dropoffs.Length == 0)
        {
            return observations;
        }

        var (from, to) = t.Shape switch
        {
            HaulShape.SingleToMulti => ((string[])[pickups[0]], dropoffs.Take(t.Stops).ToArray()),
            HaulShape.MultiToSingle => ([.. pickups.Where(p => p != dropoffs[0]).Distinct().Take(t.Stops)], [dropoffs[0]]),
            _ => ([pickups[0]], [dropoffs[0]]),
        };
        var key = new ObservationKey(HaulContractor.Covalex, t.Rank, t.Size, t.Direct, t.Reward ?? 0, [.. t.Legs.Select(l => l.Commodity)]);
        ObservedDelivery[] deliveries = [.. t.Legs.Select((leg, i) => new ObservedDelivery(to[i % to.Length], leg.Commodity, leg.MaxScu))];
        return observations.Record(new ObservedScan(key, null, from, deliveries, Monday));
    }
}
