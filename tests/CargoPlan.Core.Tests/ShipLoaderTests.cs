using CargoPlan.Core.Models;
using CargoPlan.Core.Ships;

namespace CargoPlan.Core.Tests;

public class ShipLoaderTests
{
    // --- Shipped ships (the baseline, ship-data/ships/ next to the test assembly, D113) ---

    [Fact]
    public void Load_hull_a_returns_four_racks_of_16_scu()
    {
        var ship = ShipLoader.Load("hull_a");

        ship.Id.Should().Be("hull_a");
        ship.TotalScu.Should().Be(64);
        ship.Racks.Should().HaveCount(4);
        ship.Racks.Should().AllSatisfy(r =>
        {
            r.CapacityScu.Should().Be(16);
            r.Grid.Should().Be(new Dimensions(4, 2, 2));
        });
    }

    [Fact]
    public void Load_assigns_rack_index_from_array_order()
    {
        var ship = ShipLoader.Load("hull_a");

        ship.Racks.Select(r => r.Index).Should().Equal(0, 1, 2, 3);
    }

    [Fact]
    public void Load_hull_a_assigns_positions_in_rack_order()
    {
        var ship = ShipLoader.Load("hull_a");

        ship.Racks.Select(r => r.Position).Should().Equal(
            new RackPosition(RackSide.Port, RackLevel.Upper),
            new RackPosition(RackSide.Port, RackLevel.Lower),
            new RackPosition(RackSide.Starboard, RackLevel.Upper),
            new RackPosition(RackSide.Starboard, RackLevel.Lower));
    }

    [Fact]
    public void Load_hull_a_assigns_origins_in_rack_order()
    {
        var ship = ShipLoader.Load("hull_a");

        // From the game files (D92): five cells between the plates, the spindle in its cargo pose; three from Fleetyards
        // (K5.2, D78), one before. Zero point = the game model's origin plus a fraction per axis.
        ship.Racks.Select(r => r.Origin).Should().Equal(
            new ShipPoint(-9, 3, 1),
            new ShipPoint(-9, 3, -2),
            new ShipPoint(-9, -4, 1),
            new ShipPoint(-9, -4, -2));
    }

    // In the game the Hull A stacks from the spindle outwards (D26).
    [Fact]
    public void Load_hull_a_stacks_away_from_the_spindle()
    {
        var ship = ShipLoader.Load("hull_a");

        ship.Racks.Select(r => r.StackAxis).Should().Equal(StackAxis.PlusY, StackAxis.PlusY, StackAxis.MinusY, StackAxis.MinusY);
    }

    [Fact]
    public void Load_hull_a_bounds_span_all_racks()
    {
        var ship = ShipLoader.Load("hull_a");

        ship.Bounds.Should().Be(new ShipBox(new ShipPoint(-9, -4, -2), new ShipPoint(-5, 5, 3)));
    }

    // Position and origin are kept separately (D14); for the Hull A they must tell the same story.
    [Fact]
    public void Load_hull_a_origins_agree_with_positions()
    {
        var racks = ShipLoader.Load("hull_a").Racks;

        racks.Where(r => r.Position is { Side: RackSide.Port })
            .Should().AllSatisfy(r => r.Bounds.Min.Y.Should().BePositive());
        racks.Where(r => r.Position is { Side: RackSide.Starboard })
            .Should().AllSatisfy(r => r.Bounds.Max.Y.Should().BeLessThanOrEqualTo(0));

        foreach (var side in racks.GroupBy(r => r.Position?.Side))
        {
            var upper = side.Single(r => r.Position is { Level: RackLevel.Upper });
            var lower = side.Single(r => r.Position is { Level: RackLevel.Lower });
            upper.Bounds.Min.Z.Should().BeGreaterThanOrEqualTo(lower.Bounds.Max.Z);
        }
    }

    [Fact]
    public void LoadAll_contains_hull_a()
    {
        ShipLoader.LoadAll().Ships.Select(s => s.Id).Should().Contain(ShipLoader.FallbackShipId);
    }

    // Gate for the ship files (T7.1b converts ~96): every file of the baseline loads, none is skipped.
    [Fact]
    public void LoadAll_loads_every_shipped_file_without_problems()
    {
        var catalog = ShipLoader.LoadAll();
        var files = ShipLoader.ListShips(ShipLoader.DefaultFolder);

        catalog.Problems.Should().BeEmpty();
        catalog.Ships.Select(s => s.Id).Should().Contain(files);
        // Beyond the files only the ships with a module (K5.3): a new module shows up here.
        catalog.Ships.Select(s => s.Id).Except(files).Should().Equal("aurora_mk_ii_ts_module");
    }

    // D92: every ship's racks come from the game files, except the one the catalog can't place (600i Executive Edition:
    // not in the catalog). ships-2026.11.1 brought the F7C Hornet Mk II's (T12.5), ships-2026.11.2 the 135c's, whose
    // grids had no transform before (T13.2). A ship falling back shows up here. That totalScu matches the catalog is
    // checked by the pipeline, which holds the catalog (sc-cargoplan-shipdata, D111).
    [Fact]
    public void Every_ship_but_one_has_its_racks_from_the_game_files()
    {
        var ships = ShipLoader.ListShips(ShipLoader.DefaultFolder).Select(id => ShipLoader.Load(id)).ToList();

        ships.Where(s => s.Source?.StartsWith("cryon.rocks (Motherlode) ", StringComparison.Ordinal) != true).Select(s => s.Id)
            .Should().BeEquivalentTo("600i_executive_edition");
    }

    public static TheoryData<string> ShippedShipIds => [.. ShipLoader.ListShips(ShipLoader.DefaultFolder)];

    // Gate for community PRs: every ship file of the baseline must load; one case per file names the broken one.
    [Theory]
    [MemberData(nameof(ShippedShipIds))]
    public void Every_shipped_ship_loads(string shipId)
    {
        // Lowercase snake_case: no casing surprises between Windows and Linux file systems.
        shipId.Should().MatchRegex("^[a-z0-9]+(_[a-z0-9]+)*$");

        var ship = ShipLoader.Load(shipId);

        ship.Id.Should().Be(shipId);
    }

    // A rack's minimum (K3.3): the Hull C's spindle takes 32s only, the MPUV Tractor 16s, the CSV-SM 4s (Fleetyards limits.min).
    [Fact]
    public void Exactly_three_shipped_ships_have_a_minimum()
    {
        ShipLoader.LoadAll().Ships.Where(s => s.Racks.Any(r => r.MinCrateSize is not null)).Select(s => s.Id)
            .Should().Equal("csv_sm", "hull_c", "mpuv_tractor");
    }

    // The game files lay the Hull C's sixteen grids as two crosses along the spindle, each arm an inner block of 384 SCU and
    // an outer one of 192, every grid stacking along the spindle away from the ship's middle (D92). Rounding to whole cells
    // leaves a cross up to half a cell off its middle. Centres doubled to stay whole.
    [Fact]
    public void Hull_c_racks_form_two_crosses()
    {
        var crosses = ShipLoader.Load("hull_c").Racks.GroupBy(r => r.Bounds.Min.X).OrderBy(g => g.Key).ToList();

        crosses.Should().HaveCount(2);
        foreach (var cross in crosses)
        {
            var (y, z) = (cross.Min(r => r.Bounds.Min.Y) + cross.Max(r => r.Bounds.Max.Y), cross.Min(r => r.Bounds.Min.Z) + cross.Max(r => r.Bounds.Max.Z));
            cross.Should().HaveCount(8);
            cross.Count(r => r.CapacityScu == 384).Should().Be(4);
            cross.Count(r => Math.Abs(r.Bounds.Min.Y + r.Bounds.Max.Y - y) <= 1).Should().Be(4, "two arms point up, two down");
            cross.Count(r => Math.Abs(r.Bounds.Min.Z + r.Bounds.Max.Z - z) <= 1).Should().Be(4, "two arms point to port, two to starboard");
        }

        crosses[0].Should().OnlyContain(r => r.StackAxis == StackAxis.MinusX, "the aft cross stacks aft");
        crosses[1].Should().OnlyContain(r => r.StackAxis == StackAxis.PlusX, "the forward cross stacks forward");
    }

    [Theory]
    [MemberData(nameof(ShippedShipIds))]
    public void A_shipped_minimum_is_one_the_rack_takes(string shipId)
    {
        foreach (var rack in ShipLoader.Load(shipId).Racks.Where(r => r.MinCrateSize is not null))
        {
            rack.CanHold(rack.MinCrateSize!.Value).Should().BeTrue($"rack {rack.Number} of {shipId} has minCrateSize {(int)rack.MinCrateSize}");
        }
    }

    [Fact]
    public void Load_reads_the_minimum_and_without_one_every_size_counts()
    {
        var rack = TestShips.Load("min_crate_size").Racks.Single();

        rack.MinCrateSize.Should().Be(CrateSize.Sixteen);
        (rack.CanHold(CrateSize.Eight), rack.CanHold(CrateSize.Sixteen)).Should().Be((false, true));
        TestShips.Load("max_crate_size").Racks.Should().OnlyContain(r => r.MinCrateSize == null && r.CanHold(CrateSize.One));
    }

    // Schema 6 adds a rack's rotation (D91); the shipped files say so, schemas 4 and 5 stay readable.
    [Theory]
    [MemberData(nameof(ShippedShipIds))]
    public void A_shipped_file_is_schema_6(string shipId)
    {
        File.ReadAllText(System.IO.Path.Combine(ShipLoader.DefaultFolder, shipId + ".json")).Should().Contain("\"schemaVersion\": 6,");
    }

    // maxCrateSize is a door smaller than the grid (D70): a value the grid enforces anyway says nothing and is left out.
    [Theory]
    [MemberData(nameof(ShippedShipIds))]
    public void A_shipped_max_crate_size_is_below_what_the_grid_takes(string shipId)
    {
        foreach (var rack in ShipLoader.Load(shipId).Racks.Where(r => r.MaxCrateSize is not null))
        {
            var gridTakes = (int)Enum.GetValues<CrateSize>().Where(rack.FitsGrid).Max();
            gridTakes.Should().BeGreaterThan((int)rack.MaxCrateSize!.Value, $"rack {rack.Number} of {shipId} has maxCrateSize {(int)rack.MaxCrateSize}");
        }
    }

    [Fact]
    public void Load_unknown_id_throws_ShipNotFoundException_listing_available_ids()
    {
        var act = () => ShipLoader.Load("hull_z");

        var ex = act.Should().Throw<ShipNotFoundException>().Which;
        ex.ShipId.Should().Be("hull_z");
        ex.AvailableShipIds.Should().Contain("hull_a");
        ex.Message.Should().Contain("hull_z").And.Contain("hull_a");
    }

    [Fact]
    public void Load_is_case_sensitive()
    {
        var act = () => ShipLoader.Load("Hull_A");

        act.Should().Throw<ShipNotFoundException>();
    }

    // --- The ships folder (D56) ---

    [Fact]
    public void LoadAll_without_folder_throws_ShipFolderException_naming_the_folder()
    {
        using var folder = new ShipFolder();
        Directory.Delete(folder.Path);

        var act = () => ShipLoader.LoadAll(folder.Path);

        act.Should().Throw<ShipFolderException>()
            .WithMessage("Ships folder missing next to the exe – unzip the release again.*")
            .Which.Message.Should().Contain(folder.Path);
    }

    [Fact]
    public void Load_without_folder_throws_ShipFolderException()
    {
        using var folder = new ShipFolder();
        Directory.Delete(folder.Path);

        var act = () => ShipLoader.Load(folder.Path, "hull_a");

        act.Should().Throw<ShipFolderException>();
    }

    [Theory]
    [InlineData("malformed")]            // JSON error
    [InlineData("id_mismatch")]          // id ≠ file name
    [InlineData("unknown_stack_axis")]   // format invalid
    [InlineData("overlapping_racks")]    // racks overlap
    public void LoadAll_skips_a_broken_file_and_names_it(string shipId)
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        folder.AddTestShip(shipId);

        var catalog = ShipLoader.LoadAll(folder.Path);

        catalog.Ships.Select(s => s.Id).Should().Equal("hull_a");
        var problem = catalog.Problems.Should().ContainSingle().Which;
        problem.ShipId.Should().Be(shipId);
        problem.Message.Should().Contain($"'{shipId}.json'");
    }

    [Fact]
    public void LoadAll_without_hull_a_throws_ShipFolderException()
    {
        using var folder = new ShipFolder();
        folder.AddTestShip("spike_uneven");

        var act = () => ShipLoader.LoadAll(folder.Path);

        act.Should().Throw<ShipFolderException>()
            .WithMessage("Ship file hull_a.json missing – unzip the release again.*");
    }

    [Fact]
    public void LoadAll_with_broken_hull_a_throws_ShipFolderException_with_the_reason()
    {
        using var folder = new ShipFolder();
        folder.Write("hull_a", "{");
        folder.AddTestShip("spike_uneven");

        var act = () => ShipLoader.LoadAll(folder.Path);

        act.Should().Throw<ShipFolderException>()
            .WithMessage("Ship file hull_a.json is invalid – unzip the release again.*'hull_a.json'*")
            .WithInnerException<ShipFormatException>();
    }

    // Ordinal: the same order on every machine and culture; "2" sorts before "_".
    [Fact]
    public void LoadAll_sorts_ships_by_id_ordinal()
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        folder.AddRenamed("spike_uneven", "b_ship");
        folder.AddRenamed("spike_uneven", "a_ship");
        folder.AddRenamed("spike_uneven", "hull2");

        var catalog = ShipLoader.LoadAll(folder.Path);

        catalog.Ships.Select(s => s.Id).Should().Equal("a_ship", "b_ship", "hull2", "hull_a");
    }

    [Fact]
    public void LoadAll_ignores_files_that_are_not_json()
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        File.WriteAllText(Path.Combine(folder.Path, "README.txt"), "not a ship");
        File.WriteAllText(Path.Combine(folder.Path, "hull_a.json.bak"), "{");

        var catalog = ShipLoader.LoadAll(folder.Path);

        catalog.Ships.Select(s => s.Id).Should().Equal("hull_a");
        catalog.Problems.Should().BeEmpty();
    }

    // --- Cargo modules (K5.3, D59): one catalog entry per base ship, checked like a ship file ---

    // Behind the Hull A's plates (x 0..4), clear of them; the door takes 2 SCU, the grid would take a 4.
    private static string TestModule(string ships = "\"hull_a\"", string origin = "[-4, 0, 0]", int schemaVersion = 1) => $$"""
        {
          "schemaVersion": {{schemaVersion}},
          "id": "test_module",
          "name": "test module",
          "ships": [{{ships}}],
          "source": "test",
          "racks": [
            { "id": "module-0", "capacityScu": 4, "grid": { "length": 2, "width": 2, "stack": 1 }, "origin": {{origin}}, "stackAxis": "+z", "maxCrateSize": 2 }
          ]
        }
        """;

    [Fact]
    public void A_module_adds_one_entry_per_base_ship_after_its_racks()
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        folder.WriteModule("test_module", TestModule());

        var catalog = ShipLoader.LoadAll(folder.Path);

        catalog.Problems.Should().BeEmpty();
        catalog.Ships.Select(s => s.Id).Should().Equal("hull_a", "hull_a_test_module");
        var hullA = catalog.Get("hull_a");
        var withModule = catalog.Get("hull_a_test_module");
        withModule.Name.Should().Be("MISC Hull A · test module");
        withModule.TotalScu.Should().Be(68);
        withModule.Racks.Select(r => r.Id).Should().Equal("rack-0", "rack-1", "rack-2", "rack-3", "module-0");
        withModule.Racks[^1].MaxCrateSize.Should().Be(CrateSize.Two);
        (withModule.Manufacturer, withModule.ModelKey).Should().Be((hullA.Manufacturer, hullA.ModelKey), "outline and hologram are the base ship's");
        hullA.Racks.Should().HaveCount(4);
    }

    [Fact]
    public void A_module_for_a_ship_that_is_not_loaded_costs_only_that_entry()
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        folder.WriteModule("test_module", TestModule(ships: "\"hull_a\", \"nope\""));

        var catalog = ShipLoader.LoadAll(folder.Path);

        catalog.Ships.Select(s => s.Id).Should().Equal("hull_a", "hull_a_test_module");
        var problem = catalog.Problems.Should().ContainSingle().Which;
        problem.ShipId.Should().Be("nope_test_module");
        problem.Message.Should().Contain("'test_module.json'").And.Contain("'nope'");
    }

    [Theory]
    [InlineData("{", "test_module")]                                     // not valid JSON: no entry can be named
    [InlineData("schema 2", "test_module")]                              // a module schema this reader doesn't know
    [InlineData("overlap", "hull_a_test_module")]                        // the module rack lies on a Hull A plate (frozen copy, D92)
    public void A_broken_module_costs_its_entries_never_the_base_ship(string broken, string problemId)
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        folder.WriteModule("test_module", broken switch
        {
            "{" => "{",
            "schema 2" => TestModule(schemaVersion: 2),
            _ => TestModule(origin: "[0, 1, 0]"),
        });

        var catalog = ShipLoader.LoadAll(folder.Path);

        catalog.Ships.Select(s => s.Id).Should().Equal("hull_a");
        var problem = catalog.Problems.Should().ContainSingle().Which;
        problem.ShipId.Should().Be(problemId);
        problem.Message.Should().Contain("'test_module.json'");
    }

    // --- holoOffset (K5.3b, D63): the hologram's shift from its middle on the racks, in cells; nothing else moves ---

    private static string WithHoloOffset(string json, string offset) =>
        json.Replace("\"totalScu\":", $"\"holoOffset\": {offset},\n  \"totalScu\":", StringComparison.Ordinal);

    // A ship without the fields of D90, so it can take them; the fallback ship is there since LoadAll asks for it.
    private static string PlainShip() => File.ReadAllText(TestShips.PathOf("spike_uneven")).Replace("\"id\": \"spike_uneven\"", "\"id\": \"b_ship\"", StringComparison.Ordinal);

    [Fact]
    public void A_holo_offset_is_read_and_a_module_configuration_keeps_it()
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        folder.Write("b_ship", WithHoloOffset(PlainShip(), "[0, 0, 1]"));
        folder.WriteModule("test_module", TestModule(ships: "\"b_ship\""));

        var catalog = ShipLoader.LoadAll(folder.Path);

        catalog.Problems.Should().BeEmpty();
        catalog.Get("b_ship").HoloOffset.Should().Be(new ShipPoint(0, 0, 1));
        catalog.Get("b_ship_test_module").HoloOffset.Should().Be(new ShipPoint(0, 0, 1));
    }

    // --- rotation (F3, D91): a rack turned about its middle; Core only reads and checks it ---

    // The first rack gets the field, the second stays straight; schema as the case needs it.
    private static string WithRotation(string rotation, int schema = 6) => PlainShip()
        .Replace("\"schemaVersion\": 4", $"\"schemaVersion\": {schema}", StringComparison.Ordinal)
        .Replace("\"origin\": [0, 0, 0],", $"\"origin\": [0, 0, 0],\n      \"rotation\": {rotation},", StringComparison.Ordinal);

    [Fact]
    public void A_rotation_is_read_in_degrees_as_yaw_pitch_roll()
    {
        var racks = Catalog(WithRotation("[12.5, -40, 0.25]")).Get("b_ship").Racks;

        racks[0].Rotation.Should().Be(new RackRotation(12.5, -40, 0.25));
        racks[1].Rotation.Should().BeNull();
    }

    [Fact]
    public void A_rotation_of_nothing_is_no_rotation()
    {
        Catalog(WithRotation("[0, 0, 0]")).Get("b_ship").Racks[0].Rotation.Should().BeNull();
    }

    [Theory]
    [InlineData("[1, 2]", "*Rack 1*rack-0*rotation*3 values*")]
    [InlineData("[1, 2, 3, 4]", "*Rack 1*rack-0*rotation*3 values*")]
    [InlineData("[\"a\", 2, 3]", "*")]
    [InlineData("[null, 2, 3]", "*")]
    [InlineData("45", "*")]
    public void A_bad_rotation_names_the_problem(string rotation, string message)
    {
        var problem = Catalog(WithRotation(rotation)).Problems.Should().ContainSingle().Which;

        problem.Message.Should().Match(message);
        problem.Message.Should().Contain("b_ship");
    }

    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    public void A_rotation_before_schema_6_is_an_error(int schema)
    {
        Catalog(WithRotation("[10, 0, 0]", schema)).Problems.Should().ContainSingle()
            .Which.Message.Should().Match(FormattableString.Invariant($"*rotation is new in schema 6 (the file says {schema})*"));
    }

    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    public void An_older_file_without_a_rotation_loads_with_every_rack_straight(int schema)
    {
        var ship = PlainShip().Replace("\"schemaVersion\": 4", $"\"schemaVersion\": {schema}", StringComparison.Ordinal);

        Catalog(ship).Get("b_ship").Racks.Should().OnlyContain(r => r.Rotation == null);
    }

    // The second rack moves onto the first; a rotation is what makes that a question for the picture, not for the loader.
    private static string OnTheFirstRack(string json) => json.Replace("\"origin\": [5, 0, 0]", "\"origin\": [0, 0, 0]", StringComparison.Ordinal);

    [Fact]
    public void Racks_that_overlap_only_before_a_rotation_load()
    {
        var catalog = Catalog(OnTheFirstRack(WithRotation("[90, 0, 0]")));

        catalog.Problems.Should().BeEmpty();
        catalog.Get("b_ship").Racks.Should().HaveCount(2);
    }

    [Fact]
    public void Straight_racks_still_may_not_overlap()
    {
        var ship = OnTheFirstRack(PlainShip()).Replace("\"schemaVersion\": 4", "\"schemaVersion\": 6", StringComparison.Ordinal);

        Catalog(ship).Problems.Should().ContainSingle().Which.Message.Should().Contain("overlap");
    }

    [Fact]
    public void A_straight_rack_next_to_a_turned_pair_is_still_checked()
    {
        // On the straight second rack; the first rack, turned, is not what this overlap is about.
        const string third = """{ "id": "rack-2", "capacityScu": 75, "grid": { "length": 5, "width": 5, "stack": 3 }, "origin": [5, 0, 0], "stackAxis": "+z" },""";
        var ship = WithRotation("[90, 0, 0]")
            .Replace("\"racks\": [", $"\"racks\": [ {third}", StringComparison.Ordinal)
            .Replace("\"totalScu\": 150", "\"totalScu\": 225", StringComparison.Ordinal);

        Catalog(ship).Problems.Should().ContainSingle().Which.Message.Should().Contain("overlap");
    }

    [Fact]
    public void A_module_rack_takes_no_rotation()
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        folder.WriteModule("test_module", TestModule().Replace("\"maxCrateSize\": 2", "\"maxCrateSize\": 2, \"rotation\": [10, 0, 0]", StringComparison.Ordinal));

        var catalog = ShipLoader.LoadAll(folder.Path);

        catalog.Problems.Should().ContainSingle().Which.Message.Should().Match("*test_module*rotation*");
    }

    // --- holoOrigin, outlineOrigin, outlineScale (D90): hologram and outline placed in ship coordinates, not on the racks ---

    private static string WithField(string json, string name, string value) =>
        json.Replace("\"totalScu\":", $"\"{name}\": {value},\n  \"totalScu\":", StringComparison.Ordinal);

    private static ShipCatalog Catalog(string ship, string? module = null)
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        folder.Write("b_ship", ship);
        if (module is not null)
        {
            folder.WriteModule("test_module", module);
        }

        return ShipLoader.LoadAll(folder.Path);
    }

    [Fact]
    public void Hologram_and_outline_places_are_read_in_cells()
    {
        var json = WithField(WithField(WithField(PlainShip(), "holoOrigin", "[1.9994354248046875, -0.25, 0.125]"), "outlineOrigin", "[2, -0.5, -1.5]"), "outlineScale", "1.12");

        var ship = Catalog(json).Get("b_ship");

        ship.HoloOrigin.Should().Be(new ShipCoordinates(1.9994354248046875, -0.25, 0.125));
        ship.OutlineOrigin.Should().Be(new ShipCoordinates(2, -0.5, -1.5));
        ship.OutlineScale.Should().Be(1.12);
    }

    [Fact]
    public void Without_the_places_a_ship_keeps_the_rule_on_its_racks()
    {
        var ship = Catalog(PlainShip()).Get("b_ship");

        (ship.HoloOrigin, ship.OutlineOrigin, ship.OutlineScale).Should().Be(((ShipCoordinates?)null, (ShipCoordinates?)null, (double?)null));
    }

    [Theory]
    [InlineData("holoOrigin", "[0, 1]", "holoOrigin needs 3 values")]
    [InlineData("outlineOrigin", "[0, 1, 2, 3]", "outlineOrigin needs 3 values")]
    public void A_place_needs_three_values(string field, string value, string message)
    {
        var catalog = Catalog(WithField(PlainShip(), field, value));

        catalog.Problems.Should().ContainSingle().Which.Message.Should().Contain(message);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1.5")]
    public void An_outline_scale_must_be_positive(string scale)
    {
        var catalog = Catalog(WithField(WithField(PlainShip(), "outlineOrigin", "[0, 0, 0]"), "outlineScale", scale));

        catalog.Problems.Should().ContainSingle().Which.Message.Should().Contain("outlineScale must be greater than 0");
    }

    [Fact]
    public void An_outline_scale_needs_an_outline_origin()
    {
        var catalog = Catalog(WithField(PlainShip(), "outlineScale", "1.2"));

        catalog.Problems.Should().ContainSingle().Which.Message.Should().Contain("outlineScale needs outlineOrigin");
    }

    [Fact]
    public void Holo_offset_and_holo_origin_exclude_each_other()
    {
        var catalog = Catalog(WithField(WithHoloOffset(PlainShip(), "[0, 0, 1]"), "holoOrigin", "[0, 0, 0]"));

        catalog.Problems.Should().ContainSingle().Which.Message.Should().Contain("holoOffset and holoOrigin");
    }

    private static string AnchoredShip() => WithField(WithField(WithField(PlainShip(), "holoOrigin", "[1, 2, 3]"), "outlineOrigin", "[4, 5, 6]"), "outlineScale", "1.5");

    // A module adds racks, it doesn't move the ship: what the ship says holds for the configuration too.
    [Fact]
    public void A_module_configuration_takes_the_ships_places()
    {
        var catalog = Catalog(AnchoredShip(), TestModule(ships: "\"b_ship\""));

        var entry = catalog.Get("b_ship_test_module");
        (entry.HoloOrigin, entry.OutlineOrigin, entry.OutlineScale).Should().Be((new ShipCoordinates(1, 2, 3), new ShipCoordinates(4, 5, 6), 1.5));
    }

    private static string ModuleWith(string fields) =>
        TestModule(ships: "\"b_ship\"").Replace("\"racks\":", $"{fields},\n  \"racks\":", StringComparison.Ordinal);

    [Fact]
    public void A_module_can_say_its_own_places_and_the_ship_stays()
    {
        var catalog = Catalog(AnchoredShip(), ModuleWith("\"holoOrigin\": [7, 8, 9],\n  \"outlineOrigin\": [10, 11, 12],\n  \"outlineScale\": 2"));

        var entry = catalog.Get("b_ship_test_module");
        (entry.HoloOrigin, entry.OutlineOrigin, entry.OutlineScale).Should().Be((new ShipCoordinates(7, 8, 9), new ShipCoordinates(10, 11, 12), 2.0));
        catalog.Get("b_ship").HoloOrigin.Should().Be(new ShipCoordinates(1, 2, 3));
    }

    // Origin and scale belong together: the ship's factor is for the ship's place.
    [Fact]
    public void A_modules_outline_origin_without_a_scale_is_true_size()
    {
        var catalog = Catalog(AnchoredShip(), ModuleWith("\"outlineOrigin\": [10, 11, 12]"));

        catalog.Get("b_ship_test_module").OutlineScale.Should().BeNull();
    }

    [Fact]
    public void A_modules_outline_scale_needs_its_own_origin()
    {
        var catalog = Catalog(AnchoredShip(), ModuleWith("\"outlineScale\": 2"));

        catalog.Problems.Should().ContainSingle().Which.Message.Should().Contain("outlineScale needs outlineOrigin");
    }

    [Fact]
    public void Every_shipped_entry_says_where_hologram_and_outline_lie()
    {
        var catalog = ShipLoader.LoadAll();

        string[] missing = [.. catalog.Ships.Where(s => s.HoloOrigin is null || s.OutlineOrigin is null).Select(s => s.Id)];

        missing.Should().BeEmpty(
            "a shipped ship holds still when a rack is corrected (D90). For a new ship the pipeline writes them (sc-cargoplan-shipdata, D113), " +
            "or by hand as docs/ship-format.md says: x, y = the racks' middle, z = the racks' middle minus half the hull's height");
        catalog.Ships.Should().OnlyContain(s => s.HoloOffset == null);
    }

    [Fact]
    public void Without_a_holo_offset_there_is_none()
    {
        ShipLoader.Load("hull_a").HoloOffset.Should().BeNull();
    }

    [Fact]
    public void A_holo_offset_needs_three_values()
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        folder.Write("b_ship", WithHoloOffset(PlainShip(), "[0, 1]"));

        var catalog = ShipLoader.LoadAll(folder.Path);

        catalog.Problems.Should().ContainSingle().Which.Message.Should().Contain("holoOffset");
    }

    [Fact]
    public void Without_a_modules_folder_the_catalog_holds_the_ship_files_only()
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");

        ShipLoader.LoadAll(folder.Path).Ships.Select(s => s.Id).Should().Equal("hull_a");
    }

    [Fact]
    public void Catalog_Get_of_a_skipped_ship_throws_ShipNotFoundException_listing_loaded_ids()
    {
        using var folder = new ShipFolder();
        folder.AddFrozen("hull_a");
        folder.AddTestShip("malformed");

        var act = () => ShipLoader.LoadAll(folder.Path).Get("malformed");

        act.Should().Throw<ShipNotFoundException>().Which.AvailableShipIds.Should().Equal("hull_a");
    }

    /// <summary>A ships folder of its own per test, deleted afterwards; <see cref="ShipDuplicateTests"/> uses it too.</summary>
    internal sealed class ShipFolder : IDisposable
    {
        public string Path { get; } = Directory.CreateTempSubdirectory("cargoplan-ships-").FullName;

        public void AddTestShip(string shipId) => File.Copy(TestShips.PathOf(shipId), FileOf(shipId));

        public void AddFrozen(string shipId) => File.Copy(FrozenShips.PathOf(shipId), FileOf(shipId));

        // A copy of a test ship under another id; the id inside must match the file name.
        public void AddRenamed(string shipId, string newId) =>
            Write(newId, File.ReadAllText(TestShips.PathOf(shipId)).Replace($"\"id\": \"{shipId}\"", $"\"id\": \"{newId}\""));

        public void Write(string shipId, string json) => File.WriteAllText(FileOf(shipId), json);

        /// <summary>A cargo module file in modules/ (K5.3).</summary>
        public void WriteModule(string moduleId, string json)
        {
            var modules = Directory.CreateDirectory(System.IO.Path.Combine(Path, ShipLoader.ModulesFolderName)).FullName;
            File.WriteAllText(System.IO.Path.Combine(modules, moduleId + ".json"), json);
        }

        public void Dispose()
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }

        private string FileOf(string shipId) => System.IO.Path.Combine(Path, shipId + ".json");
    }

    // --- Test ships (TestShips/) ---

    [Theory]
    [InlineData("malformed")]               // not valid JSON
    [InlineData("sum_mismatch")]            // racks sum to 60, totalScu is 64
    [InlineData("zero_capacity_rack")]      // rack with 0 SCU
    [InlineData("unknown_property")]        // typo "capacitySCU"
    [InlineData("missing_property")]        // no "name"
    [InlineData("null_name")]               // "name": null
    [InlineData("id_mismatch")]             // "id" differs from file name
    [InlineData("unsupported_schema")]      // "schemaVersion": 7
    [InlineData("previous_schema")]         // "schemaVersion": 3, no "stackAxis"
    [InlineData("old_schema")]              // "schemaVersion": 2, no "origin"
    [InlineData("missing_schema")]          // no "schemaVersion"
    [InlineData("missing_origin")]          // v3 rack without "origin"
    [InlineData("origin_wrong_length")]     // "origin": [0, 0]
    [InlineData("missing_stack_axis")]      // v4 rack without "stackAxis"
    [InlineData("unknown_stack_axis")]      // "stackAxis": "up"
    [InlineData("overlapping_racks")]       // Hull A with Rack 4 on Rack 2's origin
    [InlineData("duplicate_rack_id")]       // two racks with the same id
    [InlineData("no_racks")]                // empty rack list
    [InlineData("grid_capacity_mismatch")]  // grid holds 16 cells, capacityScu is 12
    [InlineData("zero_grid_axis")]          // grid width 0
    [InlineData("unknown_side")]            // "side": "left"
    [InlineData("unknown_level")]           // "level": "middle"
    [InlineData("max_crate_size_invalid")]  // "maxCrateSize": 12
    [InlineData("min_crate_size_above_max")]   // "minCrateSize": 16, "maxCrateSize": 8
    [InlineData("min_crate_size_above_grid")]  // "minCrateSize": 16 on a 2x2x2 grid
    [InlineData("blank_manufacturer")]      // "manufacturer": " "
    public void Load_invalid_ship_throws_ShipFormatException_naming_the_file(string shipId)
    {
        var act = () => TestShips.Load(shipId);

        var ex = act.Should().Throw<ShipFormatException>().Which;
        ex.FileName.Should().Be($"{shipId}.json");
        ex.Message.Should().Contain($"'{shipId}.json'");
    }

    [Fact]
    public void Load_sum_mismatch_reports_the_rack_sum()
    {
        var act = () => TestShips.Load("sum_mismatch");

        act.Should().Throw<ShipFormatException>()
            .WithMessage("*60*64*")
            .WithInnerException<ArgumentException>();
    }

    [Fact]
    public void Load_unsupported_schema_names_the_version()
    {
        var act = () => TestShips.Load("unsupported_schema");

        act.Should().Throw<ShipFormatException>().WithMessage("*schemaVersion 7*expected 4 or 5 or 6*");
    }

    [Theory]
    [InlineData("previous_schema", "*schemaVersion 3*expected 4 or 5 or 6*")]
    [InlineData("old_schema", "*schemaVersion 2*expected 4 or 5 or 6*")]
    public void Load_old_schema_names_version_and_expected_version(string shipId, string expectedMessage)
    {
        var act = () => TestShips.Load(shipId);

        act.Should().Throw<ShipFormatException>().WithMessage(expectedMessage);
    }

    [Fact]
    public void Load_overlapping_racks_names_both_rack_numbers()
    {
        var act = () => TestShips.Load("overlapping_racks");

        act.Should().Throw<ShipFormatException>()
            .WithMessage("*Rack 2 ('rack-1')*[0, 1, 0]*Rack 4 ('rack-3')*[0, 1, 0]*overlap*")
            .WithInnerException<ArgumentException>();
    }

    [Theory]
    [InlineData("missing_origin", "*origin*")]              // required since schemaVersion 3
    [InlineData("origin_wrong_length", "*rack-0*origin*got 2*")]
    public void Load_bad_origin_names_the_field(string shipId, string expectedMessage)
    {
        var act = () => TestShips.Load(shipId);

        act.Should().Throw<ShipFormatException>().WithMessage(expectedMessage);
    }

    [Fact]
    public void Load_grid_capacity_mismatch_names_rack_and_numbers()
    {
        var act = () => TestShips.Load("grid_capacity_mismatch");

        act.Should().Throw<ShipFormatException>().WithMessage("*rack-0*4×2×2*16*12*");
    }

    [Fact]
    public void Load_zero_grid_axis_names_rack_and_axis()
    {
        var act = () => TestShips.Load("zero_grid_axis");

        act.Should().Throw<ShipFormatException>().WithMessage("*rack-0*width*");
    }

    [Fact]
    public void Load_unknown_side_names_rack_and_value()
    {
        var act = () => TestShips.Load("unknown_side");

        act.Should().Throw<ShipFormatException>().WithMessage("*rack-0*left*");
    }

    [Theory]
    [InlineData("missing_stack_axis", "*stackAxis*")]   // required since schemaVersion 4
    [InlineData("unknown_stack_axis", "*Rack 1 ('rack-0')*stackAxis 'up'*\"+x\"*")]
    public void Load_bad_stack_axis_names_the_field(string shipId, string expectedMessage)
    {
        var act = () => TestShips.Load(shipId);

        act.Should().Throw<ShipFormatException>().WithMessage(expectedMessage);
    }

    [Fact]
    public void Load_unknown_property_names_the_property()
    {
        var act = () => TestShips.Load("unknown_property");

        act.Should().Throw<ShipFormatException>().WithMessage("*capacitySCU*");
    }

    // --- Optional fields (D56): no schema bump, files without them load as before ---

    [Fact]
    public void Load_reads_max_crate_size_and_ship_metadata()
    {
        var ship = TestShips.Load("max_crate_size");

        ship.Racks.Select(r => r.MaxCrateSize).Should().Equal(CrateSize.Sixteen, null);
        (ship.Manufacturer, ship.ModelKey, ship.Source, ship.Notes)
            .Should().Be(("RSI", "test-ship", "Fleetyards", "Rack 1 takes crates up to 16 SCU."));
    }

    // Schema 5 (D70) marks maxCrateSize as a door limit; the field reads the same in both, so a schema 4 file needs no migration.
    [Fact]
    public void Schema_4_and_5_read_alike()
    {
        using var folder = new ShipFolder();
        folder.Write("max_crate_size", File.ReadAllText(TestShips.PathOf("max_crate_size")).Replace("\"schemaVersion\": 4", "\"schemaVersion\": 5"));

        var five = ShipLoader.Load(folder.Path, "max_crate_size");
        var four = TestShips.Load("max_crate_size");

        five.Racks.Should().Equal(four.Racks);
        five.Racks.Select(r => r.MaxCrateSize).Should().Equal(CrateSize.Sixteen, null);
    }

    // Ship drafts with a generated rack arrangement leave it out: a made-up "port lower" would show in the tooltip (T7.1b).
    [Fact]
    public void Load_reads_position_only_where_given()
    {
        var ship = TestShips.Load("max_crate_size");

        ship.Racks.Select(r => r.Position).Should().Equal(new RackPosition(RackSide.Port, RackLevel.Lower), null);
    }

    [Fact]
    public void Load_without_optional_fields_leaves_them_null()
    {
        var ship = TestShips.Load("spike_uneven");

        ship.Racks.Should().OnlyContain(r => r.MaxCrateSize == null);
        new[] { ship.Manufacturer, ship.ModelKey, ship.Source, ship.Notes }.Should().OnlyContain(v => v == null);
    }

    // --- modelKey (D94): fleetyardsSlug, its name before v0.3.0, stays readable for files written by hand ---

    [Fact]
    public void Load_reads_the_model_key()
    {
        var catalog = Catalog(WithField(PlainShip(), "modelKey", "\"test-model\""));

        catalog.Problems.Should().BeEmpty();
        catalog.Get("b_ship").ModelKey.Should().Be("test-model");
    }

    // max_crate_size.json (schema 4) keeps the old name on purpose: Load_reads_max_crate_size_and_ship_metadata reads it too.
    [Fact]
    public void Load_reads_fleetyards_slug_as_the_model_key()
    {
        var catalog = Catalog(WithField(PlainShip(), "fleetyardsSlug", "\"test-model\""));

        catalog.Problems.Should().BeEmpty();
        catalog.Get("b_ship").ModelKey.Should().Be("test-model");
    }

    [Fact]
    public void Model_key_and_fleetyards_slug_exclude_each_other()
    {
        var catalog = Catalog(WithField(WithField(PlainShip(), "modelKey", "\"test-model\""), "fleetyardsSlug", "\"test-model\""));

        catalog.Problems.Should().ContainSingle().Which.Message.Should().Contain("modelKey and fleetyardsSlug");
    }

    [Theory]
    [InlineData("modelKey")]
    [InlineData("fleetyardsSlug")]
    public void A_blank_model_key_names_its_field(string field)
    {
        var catalog = Catalog(WithField(PlainShip(), field, "\" \""));

        catalog.Problems.Should().ContainSingle().Which.Message.Should().Contain($"{field} is empty");
    }

    [Fact]
    public void No_shipped_file_uses_the_old_field_name()
    {
        ShipLoader.ListShips(ShipLoader.DefaultFolder)
            .Where(id => File.ReadAllText(System.IO.Path.Combine(ShipLoader.DefaultFolder, id + ".json")).Contains("\"fleetyardsSlug\"", StringComparison.Ordinal))
            .Should().BeEmpty();
    }

    // The 4×2×2 grid takes no crate above 16 SCU anyway; a limit would only repeat it (ship-format.md).
    [Fact]
    public void Load_hull_a_has_its_metadata_and_no_max_crate_size()
    {
        var ship = ShipLoader.Load("hull_a");

        (ship.Manufacturer, ship.ModelKey).Should().Be(("MISC", "misc-hull-a"));
        ship.Source.Should().StartWith("cryon.rocks (Motherlode) ", "the racks come from the game files (D92)");
        ship.Racks.Should().OnlyContain(r => r.MaxCrateSize == null);
    }

    [Theory]
    [InlineData("max_crate_size_invalid", "*Rack 1 ('rack-0')*maxCrateSize 12*1, 2, 4, 8, 16, 24, 32*")]
    [InlineData("blank_manufacturer", "*manufacturer*")]
    public void Load_bad_optional_field_names_the_field(string shipId, string expectedMessage)
    {
        var act = () => TestShips.Load(shipId);

        act.Should().Throw<ShipFormatException>().WithMessage(expectedMessage);
    }

    // --- DTO mapping ---

    [Fact]
    public void RackDto_with_zero_capacity_throws_on_mapping()
    {
        var dto = new RackDto("rack-0", 0, new GridDto(4, 2, 2), [0, 0, 0], "+z", Position: new PositionDto("port", "upper"));

        var act = () => dto.ToRack(0);

        act.Should().Throw<ArgumentOutOfRangeException>().WithMessage("*rack-0*");
    }

    [Theory]
    [InlineData("Port", "upper")]   // case-sensitive like every other field
    [InlineData("port", "1")]       // no numbers for enums
    public void PositionDto_rejects_unknown_values(string side, string level)
    {
        var act = () => new PositionDto(side, level).ToPosition("rack-0");

        act.Should().Throw<ArgumentException>().WithMessage("*rack-0*");
    }

    [Theory]
    [InlineData("+x", StackAxis.PlusX)]
    [InlineData("-x", StackAxis.MinusX)]
    [InlineData("+y", StackAxis.PlusY)]
    [InlineData("-y", StackAxis.MinusY)]
    [InlineData("+z", StackAxis.PlusZ)]
    [InlineData("-z", StackAxis.MinusZ)]
    public void RackDto_maps_every_stack_axis(string stackAxis, StackAxis expected)
    {
        var dto = new RackDto("rack-0", 16, new GridDto(4, 2, 2), [0, 0, 0], stackAxis, Position: new PositionDto("port", "upper"));

        dto.ToRack(0).StackAxis.Should().Be(expected);
    }

    [Theory]
    [InlineData("+Z")]   // case-sensitive like every other field
    [InlineData("z")]    // the sign is required
    [InlineData("4")]    // no numbers for enums
    public void RackDto_rejects_unknown_stack_axis(string stackAxis)
    {
        var dto = new RackDto("rack-0", 16, new GridDto(4, 2, 2), [0, 0, 0], stackAxis, Position: new PositionDto("port", "upper"));

        var act = () => dto.ToRack(0);

        act.Should().Throw<ArgumentException>().WithMessage($"*Rack 1 ('rack-0')*'{stackAxis}'*");
    }
}
