using System.Globalization;
using CargoPlan.Core.Routing;
using CargoPlan.Core.ShipData;
using Xunit.Abstractions;

namespace CargoPlan.Core.Tests;

/// <summary>
/// K21a (D136), K21c (D138): planetary and local contracts are new rows, every other row stays as it was (K20 asked the
/// same for the shuttles). With <c>CARGOPLAN_LOOPS_GOLDEN</c> naming a file that isn't there, every loop of the pinned
/// release without a local contract is written to it (Hull A/B/C, Senior and Master, every field), without scans and with
/// a scan of every Covalex stellar, planetary and local template in turn, and how each stellar and planetary scan
/// matches; with the file there, the same must equal it line for line. By hand only: the file comes from the code before
/// the change, and a new pin changes it. Without the variable it does nothing.
/// </summary>
public class LoopsGoldenTests(ITestOutputHelper output)
{
    private const string GoldenVariable = "CARGOPLAN_LOOPS_GOLDEN";

    private static readonly Lazy<HaulingData> Data = new(() =>
        ((HaulingLoad.Loaded)HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder))).Data);

    [Fact]
    public void Every_loop_without_a_local_contract_is_as_before()
    {
        if (Environment.GetEnvironmentVariable(GoldenVariable) is not { Length: > 0 } path)
        {
            return;
        }

        var (templates, positions) = (Data.Value.Templates, Data.Value.Positions);
        var stellar = SyntheticScans.Stellar(templates);
        var planetary = SyntheticScans.Planetary(templates);
        var local = SyntheticScans.Local(templates);
        List<string> lines = [];
        var localRows = 0;
        foreach (var observation in stellar.Entries.Concat(planetary.Entries))
        {
            lines.Add($"match {observation.Key} -> {Matched(TemplateMatch.Find(observation, templates, positions))}");
        }

        (string Name, ObservedEdges Edges)[] scenarios =
        [
            ("no scans", ObservedEdges.Empty),
            ("stellar scans", ObservedEdges.From(stellar, templates, positions)),
            ("planetary scans", ObservedEdges.From(planetary, templates, positions)),
            ("local scans", ObservedEdges.From(local, templates, positions)),
        ];
        foreach (var (name, edges) in scenarios)
        {
            foreach (var shipId in new[] { "hull_a", "hull_b", "hull_c" })
            {
                foreach (var rank in new[] { HaulRank.Senior, HaulRank.Master })
                {
                    var ship = FrozenShips.Load(shipId);
                    lines.Add($"# {name} {shipId} {rank}");
                    foreach (var loop in Loops.For(templates, positions, edges, ship, rank, null, "Everus Harbor"))
                    {
                        if (loop.Contracts.Any(c => c.Template.MissionType == HaulMissionType.Local))
                        {
                            localRows++;
                        }
                        else
                        {
                            lines.Add(Line(loop));
                        }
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

        output.WriteLine($"{localRows} local rows besides {lines.Count} lines");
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
}
