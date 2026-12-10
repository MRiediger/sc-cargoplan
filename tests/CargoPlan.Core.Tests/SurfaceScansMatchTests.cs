using CargoPlan.Core.Routing;
using CargoPlan.Core.ShipData;
using Xunit.Abstractions;

namespace CargoPlan.Core.Tests;

/// <summary>
/// B23: Martin's 145 observations of 10 Dec 2026 (Fixtures/Routes/B23Surface), most of them planetary scans at microTech
/// whose names the parser tore ("NB Int", "Greycat Stanton IV", "HDPC-Cassillo on"). Loaded as the app loads them
/// (<see cref="Observations.Named"/>, then <see cref="ObservedEdges.From"/>), against the pin: a data test (A10). Before
/// B23 88 matched; the anchor of the fix is 126 (Martin, 10 Dec 2026: the 19 left with their reasons in TASKS.md, healed
/// by new scans, E1). Prints every one left unmatched with its reason.
/// </summary>
public class SurfaceScansMatchTests(ITestOutputHelper output)
{
    [Fact]
    public void At_least_126_of_the_145_observations_match_a_template()
    {
        var data = ((HaulingLoad.Loaded)HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder))).Data;
        using var stream = MissionFixtures.Open("routes/b23_surface.json");
        var observations = RoutesFile.Read(stream, "b23_surface.json").Observations.Named(data.Positions);

        var edges = ObservedEdges.From(observations, data.Templates, data.Positions);

        output.WriteLine($"{observations.Entries.Count} observations: {edges.Matched} matched, {edges.Ambiguous} ambiguous, {edges.None} none");
        foreach (var (key, reason) in edges.Unmatched)
        {
            output.WriteLine($"  {key}: {reason}");
        }

        observations.Entries.Should().HaveCount(145);
        edges.Matched.Should().BeGreaterThanOrEqualTo(126);
    }

    [Fact]
    public void An_observation_with_a_torn_rest_is_matched_once_a_new_scan_names_the_place_whole()
    {
        // E1 of B23: Rookie Direct Small Agricultural Supplies for 45,000 from S4LD13, read as "microTech" (the planet) and
        // none since; the same contract scanned again with the parser of B23.
        var data = ((HaulingLoad.Loaded)HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder))).Data;
        using var stream = MissionFixtures.Open("routes/b23_surface.json");
        var observations = RoutesFile.Read(stream, "b23_surface.json").Observations.Named(data.Positions);
        var torn = observations.Entries.Single(o => o.Key.Reward == 45_000 && o.Pickups is ["microTech"]);
        var again = new ObservedScan(torn.Key, null, ["microTech Logistics Depot S4LD13"],
            [new ObservedDelivery("Port Tressler", "Agricultural Supplies", 10)], torn.LastUtc.AddHours(1));

        var before = TemplateMatch.Find(torn, data.Templates, data.Positions);
        var healed = observations.Record(again).Named(data.Positions).Entries.Single(o => o.Key == torn.Key);

        before.Should().BeOfType<MatchResult.None>("only the rest of the name was read");
        healed.Pickups.Should().Equal("microTech Logistics Depot S4LD13");
        TemplateMatch.Find(healed, data.Templates, data.Positions).Should().BeOfType<MatchResult.Matched>()
            .Which.Template.PickupPool.Should().Equal("microTech Logistics Depot S4LD13");
    }
}
