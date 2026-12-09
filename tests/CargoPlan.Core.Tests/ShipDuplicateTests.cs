using CargoPlan.Core.Ships;
using static CargoPlan.Core.Tests.ShipLoaderTests;

namespace CargoPlan.Core.Tests;

/// <summary>
/// Two files of one ship (B21, D137): the same model key and the same name up to marks, case and spaces. The newer file by
/// its <c>source</c> stamp stays, the other is listed in <see cref="ShipCatalog.Duplicates"/>. Variants sharing a model key
/// (Carrack, MOLE, Valkyrie, Mustang Alpha in the pin) stay. Fixtures written per test next to the frozen Hull A (A10).
/// </summary>
public class ShipDuplicateTests
{
    private const string Older = "cryon.rocks (Motherlode) 4.10.3-LIVE.13220821, 2026-11-21T13:41:23.013Z";
    private const string Newer = "cryon.rocks (Motherlode) 4.10.3-LIVE.13220821, 2026-11-24T11:06:24.037Z";

    /// <summary>A one-rack ship of schema 6; modelKey and source left out when null.</summary>
    private static string Ship(string id, string name, string? modelKey = "gama-hyun", string? source = Older)
    {
        var key = modelKey is null ? "" : $"\n  \"modelKey\": \"{modelKey}\",";
        var from = source is null ? "" : $"\n  \"source\": \"{source}\",";
        return $$"""
            {
              "schemaVersion": 6,
              "id": "{{id}}",
              "name": "{{name}}",{{key}}{{from}}
              "totalScu": 2,
              "racks": [
                {
                  "id": "rack-0",
                  "capacityScu": 2,
                  "grid": { "length": 2, "width": 1, "stack": 1 },
                  "position": { "side": "port", "level": "lower" },
                  "origin": [0, 0, 0],
                  "stackAxis": "+z"
                }
              ]
            }
            """;
    }

    private static ShipCatalog Load(params (string Id, string Json)[] ships)
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        foreach (var (id, json) in ships)
        {
            folder.Write(id, json);
        }

        return ShipLoader.LoadAll(folder.Path);
    }

    private static string[] Ids(ShipCatalog catalog) => [.. catalog.Ships.Select(s => s.Id).Where(id => id != "hull_a")];

    // --- the case of ships-2026.12 ---

    [Fact]
    public void The_spelling_pair_loads_as_one_ship_the_newer_file()
    {
        var catalog = Load(("hyun", Ship("hyun", "GAMA Hyun", source: Older)), ("hy_n", Ship("hy_n", "GAMA Hyūn", source: Newer)));

        Ids(catalog).Should().Equal("hy_n");
        catalog.Duplicates.Should().Equal(new ShipDuplicate("hyun", "hy_n", ShipDuplicateKept.Newer));
        catalog.Duplicates[0].Message.Should().Be("Ship file hyun.json skipped: same ship as hy_n.json (newer).");
        catalog.Problems.Should().BeEmpty("a duplicate is no broken file and stays out of 'Not loaded'");
    }

    [Fact]
    public void The_older_file_loses_also_with_the_ordinal_smaller_id()
    {
        var catalog = Load(("hy_n", Ship("hy_n", "GAMA Hyūn", source: Older)), ("hyun", Ship("hyun", "GAMA Hyun", source: Newer)));

        Ids(catalog).Should().Equal("hyun");
        catalog.Duplicates.Should().Equal(new ShipDuplicate("hy_n", "hyun", ShipDuplicateKept.Newer));
    }

    // --- the criterion stays narrow ---

    [Fact]
    public void Variants_sharing_a_model_key_all_stay()
    {
        var catalog = Load(
            ("carrack", Ship("carrack", "ANVL Carrack", "anvl-carrack")),
            ("carrack_expedition", Ship("carrack_expedition", "ANVL Carrack Expedition", "anvl-carrack")),
            ("carrack_expedition_w_c8x", Ship("carrack_expedition_w_c8x", "ANVL Carrack Expedition w/C8X", "anvl-carrack")),
            ("carrack_w_c8x", Ship("carrack_w_c8x", "ANVL Carrack w/C8X", "anvl-carrack")),
            ("mole", Ship("mole", "ARGO MOLE", "argo-mole")),
            ("mole_carbon_edition", Ship("mole_carbon_edition", "ARGO MOLE Carbon Edition", "argo-mole")));

        Ids(catalog).Should().HaveCount(6);
        catalog.Duplicates.Should().BeEmpty();
    }

    [Fact]
    public void The_same_name_under_another_model_key_stays()
    {
        var catalog = Load(("hyun", Ship("hyun", "GAMA Hyun")), ("hyun_b", Ship("hyun_b", "GAMA Hyun", "gama-hyun-b", Newer)));

        Ids(catalog).Should().Equal("hyun", "hyun_b");
        catalog.Duplicates.Should().BeEmpty();
    }

    [Fact]
    public void Files_without_a_model_key_are_never_duplicates()
    {
        var catalog = Load(("a_ship", Ship("a_ship", "Test ship", null)), ("b_ship", Ship("b_ship", "Test ship", null, Newer)));

        Ids(catalog).Should().Equal("a_ship", "b_ship");
        catalog.Duplicates.Should().BeEmpty();
    }

    [Theory]
    [InlineData("GAMA Hyūn")]
    [InlineData("gama hyun")]
    [InlineData("GAMA  HYUN")]
    [InlineData("GAMAHyun")]
    [InlineData("GAMA Hyún")]
    public void Names_compare_without_marks_case_and_spaces(string other)
    {
        var catalog = Load(("hyun", Ship("hyun", "GAMA Hyun")), ("hyun_2", Ship("hyun_2", other, source: Newer)));

        Ids(catalog).Should().Equal("hyun_2");
    }

    [Theory]
    [InlineData("GAMA Hyun X")]
    [InlineData("GAMA Hyon")]
    [InlineData("GAMA-Hyun")]
    public void Names_that_differ_beyond_marks_case_and_spaces_are_two_ships(string other)
    {
        var catalog = Load(("hyun", Ship("hyun", "GAMA Hyun")), ("hyun_2", Ship("hyun_2", other, source: Newer)));

        Ids(catalog).Should().Equal("hyun", "hyun_2");
    }

    // --- which file wins ---

    [Fact]
    public void A_tie_keeps_the_ordinal_smaller_id_and_says_same_date()
    {
        var catalog = Load(("hyun", Ship("hyun", "GAMA Hyun", source: Newer)), ("hy_n", Ship("hy_n", "GAMA Hyūn", source: Newer)));

        Ids(catalog).Should().Equal("hy_n");
        catalog.Duplicates.Should().Equal(new ShipDuplicate("hyun", "hy_n", ShipDuplicateKept.SameDate));
        catalog.Duplicates[0].Message.Should().Be("Ship file hyun.json skipped: same ship as hy_n.json (same date).");
    }

    [Fact]
    public void A_date_alone_counts_as_midnight_utc()
    {
        var catalog = Load(
            ("a_ship", Ship("a_ship", "GAMA Hyun", source: "cryon.rocks (Motherlode) 4.10.2-LIVE.12913470, 2026-11-07")),
            ("b_ship", Ship("b_ship", "GAMA Hyun", source: "cryon.rocks (Motherlode) 4.10.2-LIVE.12913470, 2026-11-06T23:59:59.999Z")));

        Ids(catalog).Should().Equal("a_ship");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("in game")]
    [InlineData("in game, 2026-13-45")]
    public void A_file_without_a_readable_stamp_counts_as_the_oldest(string? source)
    {
        var catalog = Load(
            ("a_ship", Ship("a_ship", "GAMA Hyun", source: source)),
            ("b_ship", Ship("b_ship", "GAMA Hyun", source: "Fleetyards API (CIG ship matrix), export 2020-01-01")));

        Ids(catalog).Should().Equal("b_ship");
    }

    [Fact]
    public void The_last_stamp_in_the_source_counts()
    {
        var catalog = Load(
            ("a_ship", Ship("a_ship", "GAMA Hyun", source: "export 2026-01-01, checked 2026-12-01")),
            ("b_ship", Ship("b_ship", "GAMA Hyun", source: "export 2026-11-01")));

        Ids(catalog).Should().Equal("a_ship");
    }

    [Fact]
    public void The_fallback_ship_never_loses()
    {
        var catalog = Load(("hull_a_copy", Ship("hull_a_copy", "MISC Hull A", "misc-hull-a", Newer)));

        catalog.Ships.Select(s => s.Id).Should().Equal("hull_a");
        catalog.Duplicates.Should().Equal(new ShipDuplicate("hull_a_copy", "hull_a", ShipDuplicateKept.Fallback));
        catalog.Duplicates[0].Message.Should().Be("Ship file hull_a_copy.json skipped: same ship as hull_a.json (fallback ship).");
    }

    [Fact]
    public void Three_files_of_one_ship_keep_one_and_list_two()
    {
        var catalog = Load(
            ("a_ship", Ship("a_ship", "GAMA Hyun", source: Older)),
            ("b_ship", Ship("b_ship", "GAMA Hyūn", source: Newer)),
            ("c_ship", Ship("c_ship", "gama hyun", source: "export 2026-11-22")));

        Ids(catalog).Should().Equal("b_ship");
        catalog.Duplicates.Should().BeEquivalentTo(
        [
            new ShipDuplicate("a_ship", "b_ship", ShipDuplicateKept.Newer),
            new ShipDuplicate("c_ship", "b_ship", ShipDuplicateKept.Newer),
        ]);
    }

    // --- the skipped id leads to the winner (P2, K1) ---

    [Fact]
    public void FindOrWinner_leads_the_skipped_id_to_the_winner_and_Find_stays_strict()
    {
        var catalog = Load(("hyun", Ship("hyun", "GAMA Hyun", source: Older)), ("hy_n", Ship("hy_n", "GAMA Hyūn", source: Newer)));

        catalog.Find("hyun").Should().BeNull();
        catalog.FindOrWinner("hyun")!.Id.Should().Be("hy_n");
        catalog.FindOrWinner("hy_n")!.Id.Should().Be("hy_n");
        catalog.FindOrWinner("nothing").Should().BeNull();
        catalog.ReplacedBy("hy_n").Should().BeEquivalentTo(["hyun"]);
        catalog.ReplacedBy("hull_a").Should().BeEmpty();
    }

    [Fact]
    public void A_module_on_the_skipped_ship_is_a_problem_line()
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        folder.Write("hyun", Ship("hyun", "GAMA Hyun", source: Older));
        folder.Write("hy_n", Ship("hy_n", "GAMA Hyūn", source: Newer));
        folder.WriteModule("test_module", """
            {
              "schemaVersion": 1,
              "id": "test_module",
              "name": "test module",
              "ships": ["hyun"],
              "racks": [
                {
                  "id": "module-0",
                  "capacityScu": 1,
                  "grid": { "length": 1, "width": 1, "stack": 1 },
                  "position": { "side": "port", "level": "lower" },
                  "origin": [4, 0, 0],
                  "stackAxis": "+z"
                }
              ]
            }
            """);

        var catalog = ShipLoader.LoadAll(folder.Path);

        catalog.Problems.Should().ContainSingle().Which.Should().Be(
            new ShipProblem("hyun_test_module", "Module file 'test_module.json' can't be added to 'hyun': ship 'hyun' isn't loaded."));
    }

    [Fact]
    public void A_catalog_built_in_code_has_no_duplicates()
    {
        var catalog = new ShipCatalog([FrozenShips.Load("hull_a")], []);

        catalog.Duplicates.Should().BeEmpty();
        catalog.FindOrWinner("hull_a")!.Id.Should().Be("hull_a");
    }
}
