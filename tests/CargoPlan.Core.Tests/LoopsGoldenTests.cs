using System.Globalization;
using CargoPlan.Core.Routing;
using CargoPlan.Core.ShipData;
using Xunit.Abstractions;

namespace CargoPlan.Core.Tests;

/// <summary>
/// K21a (D136): planetary contracts are new rows, every other row stays as it was (K20 asked the same for the shuttles).
/// With <c>CARGOPLAN_LOOPS_GOLDEN</c> naming a file that isn't there, every loop of the pinned release is written to it
/// (Hull A/B/C, Senior and Master, every field), once without scans and once with a scan of every Covalex stellar
/// template, and how each of those scans matches; with the file there, the same without the rows that carry a planetary
/// contract must equal it line for line. By hand only: the file comes from the code before the change, and a new pin
/// changes it. Without the variable it does nothing.
/// </summary>
public class LoopsGoldenTests(ITestOutputHelper output)
{
    private const string GoldenVariable = "CARGOPLAN_LOOPS_GOLDEN";

    private static readonly DateTime Monday = new(2026, 11, 23, 10, 0, 0, DateTimeKind.Utc);

    private static readonly Lazy<HaulingData> Data = new(() =>
        ((HaulingLoad.Loaded)HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder))).Data);

    [Fact]
    public void Every_loop_without_a_planetary_contract_is_as_before()
    {
        if (Environment.GetEnvironmentVariable(GoldenVariable) is not { Length: > 0 } path)
        {
            return;
        }

        var (templates, positions) = (Data.Value.Templates, Data.Value.Positions);
        var scans = StellarScans(templates);
        List<string> lines = [];
        List<string> planetary = [];
        foreach (var observation in scans.Entries)
        {
            lines.Add($"match {observation.Key} -> {Matched(TemplateMatch.Find(observation, templates, positions))}");
        }

        foreach (var (name, edges) in new[] { ("no scans", ObservedEdges.Empty), ("stellar scans", ObservedEdges.From(scans, templates, positions)) })
        {
            foreach (var shipId in new[] { "hull_a", "hull_b", "hull_c" })
            {
                foreach (var rank in new[] { HaulRank.Senior, HaulRank.Master })
                {
                    var ship = FrozenShips.Load(shipId);
                    lines.Add($"# {name} {shipId} {rank}");
                    foreach (var loop in Loops.For(templates, positions, edges, ship, rank, null, "Everus Harbor"))
                    {
                        (loop.Contracts.Any(c => c.Template.MissionType == HaulMissionType.Planetary) ? planetary : lines).Add(Line(loop));
                    }
                }
            }
        }

        if (!File.Exists(path))
        {
            File.WriteAllLines(path, lines);
            output.WriteLine($"{lines.Count} lines written to {path}");
            return;
        }

        output.WriteLine($"{planetary.Count} planetary rows besides {lines.Count} lines");
        lines.Should().Equal(File.ReadAllLines(path));
    }

    // Every field of the candidate, each role with its template's uuid; a double round-trips ("R").
    private static string Line(LoopCandidate l)
    {
        var roles = string.Join(" ; ", l.Contracts.Select(c =>
            $"{c.Kind} {c.Template.Uuid} [{string.Join("|", c.Destinations)}] {c.WorstScu} {c.Crates} {c.AcceptAt} [{string.Join("|", c.CollectAt ?? [])}]"));
        return string.Create(CultureInfo.InvariantCulture,
            $"{l.Kind} {l.System} {l.Start} [{string.Join("|", l.Stations)}] {l.Reward} {l.RewardPartial} {l.Crates} {l.LongJumps} {l.TravelGm:R} {l.Observed} {l.Total} {l.NeedsScansAt} {l.Alike} :: {roles}");
    }

    // The uuids a scan went to; a miss without its reason, which names the first test none passed and may change with
    // the candidates while the result doesn't.
    private static string Matched(MatchResult result) => result switch
    {
        MatchResult.Matched m => m.Template.Uuid,
        MatchResult.Ambiguous a => "ambiguous " + string.Join(",", a.Candidates.Select(c => c.Uuid)),
        _ => "none",
    };

    // One scan of every Covalex stellar template of Stanton, in uuid order: from its pickup (the hub for an empty side,
    // D121; a hub in turn for a system-wide one) to its drop-offs (the other hubs where the data name none), every leg at
    // its upper band. Deterministic, not realistic: it gives the system-wide templates edges and every matching rule work.
    private static Observations StellarScans(IReadOnlyList<HaulTemplate> templates)
    {
        string[] hubs = [.. BoardHubs.ByArea.OrderBy(h => h.Key, StringComparer.Ordinal).Select(h => h.Value)];
        var observations = Observations.Empty;
        var turn = 0;
        foreach (var t in templates
            .Where(t => t is { Contractor: HaulContractor.Covalex, MissionType: HaulMissionType.Stellar, System: StarSystem.Stanton })
            .OrderBy(t => t.Uuid, StringComparer.Ordinal))
        {
            var hub = hubs[turn++ % hubs.Length];
            IReadOnlyList<string> pickups = BoardHubs.Pickups(t).Places is { Count: > 0 } pool ? pool : [hub];
            string[] dropoffs = [.. (BoardHubs.Dropoffs(t).Places is { Count: > 0 } drop ? drop : hubs).Where(p => p != pickups[0]).Distinct()];
            if (dropoffs.Length == 0)
            {
                continue;
            }

            var (from, to) = t.Shape switch
            {
                HaulShape.SingleToMulti => ((string[])[pickups[0]], dropoffs.Take(t.Stops).ToArray()),
                HaulShape.MultiToSingle => ([.. pickups.Where(p => p != dropoffs[0]).Distinct().Take(t.Stops)], [dropoffs[0]]),
                _ => ([pickups[0]], [dropoffs[0]]),
            };
            var key = new ObservationKey(HaulContractor.Covalex, t.Rank, t.Size, t.Direct, t.Reward ?? 0, [.. t.Legs.Select(l => l.Commodity)]);
            ObservedDelivery[] deliveries = [.. t.Legs.Select((leg, i) => new ObservedDelivery(to[i % to.Length], leg.Commodity, leg.MaxScu))];
            observations = observations.Record(new ObservedScan(key, null, from, deliveries, Monday));
        }

        return observations;
    }
}
