using System.Text;
using CargoPlan.Core.Models;
using CargoPlan.Core.Planning;
using CargoPlan.Core.Plans;

namespace CargoPlan.Core.Tests;

/// <summary>
/// The translation at the file boundary (B21 K1, D137): a plan.json naming a skipped ship file's id reads as a plan for
/// the winner, so Core holds one id; the writer names the file's id again until the player chooses a ship.
/// </summary>
public class PlanFileSameShipTests
{
    private static readonly Ship HullA = FrozenShips.Load("hull_a");

    /// <summary>The same racks under the id of the newer file, as the catalog has it with ships-2026.12.</summary>
    private static readonly Ship Winner = HullA with { Id = "hull_a_new" };

    private static SavedPlan Planned()
    {
        var missions = MissionFixtures.SplitAndSharedMissions;
        var planned = SavedPlan.FromStops(missions, LoadPlanner.Plan(HullA, missions.ToStops(), FillOrder.BowFirst), CrateCap.Of(HullA));
        return new SavedPlan(planned.Missions, LoadPlanner.SetDelivered(planned.Plan, HullA, "Riker", true), planned.CrateCap);
    }

    private static byte[] Written(SavedPlan saved, string? fileShipId = null)
    {
        using var stream = new MemoryStream();
        if (fileShipId is null)
        {
            PlanFile.Write(stream, saved, 3);
        }
        else
        {
            PlanFile.Write(stream, saved, 3, fileShipId);
        }

        return stream.ToArray();
    }

    private static SavedPlan Read(byte[] file, Ship ship, IReadOnlySet<string>? sameShip = null)
    {
        using var stream = new MemoryStream(file);
        return sameShip is null
            ? PlanFile.ReadContent(stream, "plan.json", ship).Plan
            : PlanFile.ReadContent(stream, "plan.json", ship, sameShip).Plan;
    }

    [Fact]
    public void A_plan_naming_a_skipped_id_reads_as_the_winners_with_crates_and_ticks()
    {
        var saved = Planned();

        var read = Read(Written(saved), Winner, new HashSet<string> { "hull_a" });

        read.Plan.ShipId.Should().Be("hull_a_new");
        read.Plan.Crates.Should().Equal(saved.Plan.Crates);
        read.CrateCap.Should().Be(CrateCap.Of(Winner), "the grid was checked as the winner's, nothing to plan anew");
        LoadPlanner.Replan(read, Winner).Plan.ShipId.Should().Be("hull_a_new");
    }

    [Fact]
    public void Without_the_set_a_plan_for_another_id_stays_that_ships()
    {
        Read(Written(Planned()), Winner).Plan.ShipId.Should().Be("hull_a");
    }

    [Fact]
    public void The_set_takes_only_the_ids_it_names()
    {
        Read(Written(Planned()), Winner, new HashSet<string> { "hyun" }).Plan.ShipId.Should().Be("hull_a");
    }

    [Fact]
    public void An_empty_set_reads_as_before()
    {
        var file = Written(Planned());

        var read = Read(file, HullA, new HashSet<string>());

        read.Plan.ShipId.Should().Be("hull_a");
        Written(read).Should().Equal(Written(Read(file, HullA)));
    }

    [Fact]
    public void The_writer_names_the_file_id_and_changes_nothing_else()
    {
        var saved = Read(Written(Planned()), Winner, new HashSet<string> { "hull_a" });

        var asFile = Encoding.UTF8.GetString(Written(saved, fileShipId: "hull_a"));
        var asWinner = Encoding.UTF8.GetString(Written(saved));

        asFile.Should().Contain("\"shipId\": \"hull_a\"");
        asWinner.Should().Contain("\"shipId\": \"hull_a_new\"");
        asFile.Should().Be(asWinner.Replace("\"shipId\": \"hull_a_new\"", "\"shipId\": \"hull_a\"", StringComparison.Ordinal));
    }

    [Fact]
    public void Round_trip_file_id_to_winner_and_back_is_byte_identical()
    {
        var file = Written(Planned());

        var read = Read(file, Winner, new HashSet<string> { "hull_a" });

        Written(read, fileShipId: "hull_a").Should().Equal(file);
    }
}
