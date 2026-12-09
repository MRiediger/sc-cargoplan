using System.Globalization;
using CargoPlan.Core.Routing;
using CargoPlan.Core.ShipData;
using Xunit.Abstractions;

namespace CargoPlan.Core.Tests;

/// <summary>
/// K20 (D135): the shuttles are new rows, every row there was stays as it was. With <c>CARGOPLAN_LOOPS_GOLDEN</c> naming a
/// file that isn't there, every loop of the pinned release is written to it (Hull A/B/C, Senior and Master, every field);
/// with the file there, the loops of today without the shuttles must equal it line for line. By hand only: the file comes
/// from the code before the change, and a new pin changes it. Without the variable it does nothing.
/// </summary>
public class LoopsGoldenTests(ITestOutputHelper output)
{
    private const string GoldenVariable = "CARGOPLAN_LOOPS_GOLDEN";

    private static readonly Lazy<HaulingData> Data = new(() =>
        ((HaulingLoad.Loaded)HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder))).Data);

    [Fact]
    public void Every_loop_but_the_shuttles_is_as_before()
    {
        if (Environment.GetEnvironmentVariable(GoldenVariable) is not { Length: > 0 } path)
        {
            return;
        }

        List<string> lines = [];
        List<string> shuttles = [];
        foreach (var shipId in new[] { "hull_a", "hull_b", "hull_c" })
        {
            foreach (var rank in new[] { HaulRank.Senior, HaulRank.Master })
            {
                var ship = FrozenShips.Load(shipId);
                lines.Add($"# {shipId} {rank}");
                foreach (var loop in Loops.For(Data.Value.Templates, Data.Value.Positions, ObservedEdges.Empty, ship, rank, null, "Everus Harbor"))
                {
                    (loop.Kind == LoopKind.Shuttle ? shuttles : lines).Add(Line(loop));
                }
            }
        }

        if (!File.Exists(path))
        {
            File.WriteAllLines(path, lines);
            output.WriteLine($"{lines.Count} lines written to {path}");
            return;
        }

        output.WriteLine($"{shuttles.Count} shuttle rows besides {lines.Count} lines");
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
}
