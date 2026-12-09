using CargoPlan.Core.Ships;

namespace CargoPlan.Core.Tests;

/// <summary>
/// The duplicate rule (B21, D137) on real data: the baseline (the pin, ship-data\ next to the assembly, D113) has no
/// duplicate and keeps every variant sharing a model key. By hand with <c>CARGOPLAN_SHIP_DATA</c> (a data release in the
/// download layout, e.g. <c>%LOCALAPPDATA%\SC-CargoPlan\ships\ships-2026.12</c>): exactly one GAMA Hyun, the newer file,
/// and the same variants. Without the variable that test returns at once.
/// </summary>
public class ShipDuplicateDataTests
{
    /// <summary>The variants of the pin ships-2026.11.2 sharing a model key (Halt 1 v0.9.1): all of them must stay.</summary>
    private static readonly Dictionary<string, int> Variants = new()
    {
        ["anvl-carrack"] = 4,
        ["argo-mole"] = 3,
        ["anvl-valkyrie"] = 2,
        ["cnou-mustang-alpha"] = 2,
    };

    private static Dictionary<string, int> SharedModelKeys(ShipCatalog catalog) => catalog.Ships
        .Where(s => s.ModelKey is not null && !s.Id.Contains("_module", StringComparison.Ordinal))
        .GroupBy(s => s.ModelKey!)
        .Where(g => g.Count() > 1)
        .ToDictionary(g => g.Key, g => g.Count());

    [Fact]
    public void The_baseline_has_no_duplicate_and_keeps_every_variant()
    {
        var catalog = ShipLoader.LoadAll();

        catalog.Duplicates.Should().BeEmpty();
        SharedModelKeys(catalog).Should().BeEquivalentTo(Variants);
    }

    // By hand: CARGOPLAN_SHIP_DATA = ships-2026.12 in the download layout (hyun.json and hy_n.json).
    [Fact]
    public void A_downloaded_release_shows_one_GAMA_Hyun_and_keeps_every_variant()
    {
        if (Environment.GetEnvironmentVariable("CARGOPLAN_SHIP_DATA") is not { Length: > 0 } data)
        {
            return;
        }

        var catalog = ShipLoader.LoadAll(Path.Combine(data, ShipLoader.FolderName));

        catalog.Ships.Where(s => s.ModelKey == "gama-hyun").Select(s => s.Id).Should().Equal("hy_n");
        catalog.Duplicates.Should().Equal(new ShipDuplicate("hyun", "hy_n", ShipDuplicateKept.Newer));
        SharedModelKeys(catalog).Should().BeEquivalentTo(Variants);
    }
}
