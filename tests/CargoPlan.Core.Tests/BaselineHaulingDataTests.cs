using CargoPlan.Core.Routing;
using CargoPlan.Core.ShipData;
using CargoPlan.Core.Text;

namespace CargoPlan.Core.Tests;

/// <summary>
/// Data tests of the pinned release's hauling files (T13.2): what the build laid next to this assembly. A pin bump can
/// fail them, which is their job (D113); the loader's mechanics are <see cref="HaulingFilesTests"/> (A10). Numbers of
/// ships-2026.11.2, T13.0a and design §7.3, §9.3.
/// </summary>
public sealed class BaselineHaulingDataTests
{
    private static readonly Lazy<HaulingLoad> Baseline = new(() => HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder)));

    private static HaulingData Data => Baseline.Value.Should().BeOfType<HaulingLoad.Loaded>().Which.Data;

    [Fact]
    public void The_pinned_release_loads_every_template_and_position_without_skipping_one()
    {
        var loaded = Baseline.Value.Should().BeOfType<HaulingLoad.Loaded>().Subject;

        loaded.Skipped.Should().BeEmpty();
        loaded.Data.Templates.Should().HaveCountGreaterThanOrEqualTo(587);
        loaded.Data.Positions.All.Should().HaveCount(157);
    }

    [Fact]
    public void Every_pool_name_has_a_position_in_the_templates_system()
    {
        foreach (var template in Data.Templates)
        {
            foreach (var place in template.PickupPool.Concat(template.DropoffPool))
            {
                (template.System is { } system ? Data.Positions.Find(system, place) is not null : Data.Positions.AnySystemHas(place))
                    .Should().BeTrue($"{template.Uuid} names '{place}'");
            }
        }
    }

    // E3 of T13.3a, Martin: matching, edges and routes.json take a scan's system from its contractor (ContractorSystems).
    // A template of a contractor in another system makes this fail; the interstellar ones have none (16 Covalex).
    [Fact]
    public void Every_template_with_a_system_lies_in_its_contractors()
    {
        var foreign = Data.Templates
            .Where(t => t.System is { } system && system != ContractorSystems.Of(t.Contractor))
            .Select(t => $"{t.Uuid} {t.Contractor} in {t.System}");

        foreign.Should().BeEmpty();
        Data.Templates.Where(t => t.System is null).Should().OnlyContain(t => t.MissionType == HaulMissionType.Interstellar);
    }

    [Fact]
    public void No_name_is_there_twice_in_one_system() =>
        Data.Positions.All.GroupBy(p => (p.System, p.Name)).Should().OnlyContain(g => g.Count() == 1);

    // T13.3, Martin: the full name, the name without L code, without code and "Station" (the B1 key drops it), and the
    // contract names – no B1 key names two places of one system, or a scan would resolve to none.
    [Fact]
    public void No_B1_key_names_two_places_of_one_system()
    {
        var shared = Data.Positions.All
            .SelectMany(p => new[] { p.Name, PlaceNames.WithoutCode(p.Name), PlaceNames.WithoutCode(p.Name).Replace(" Station", "", StringComparison.Ordinal) }
                .Concat(p.ContractNames)
                .Select(name => (p.System, Key: DestinationNames.Key(name), p.Name)))
            .GroupBy(k => (k.System, k.Key))
            .Where(g => g.Select(k => k.Name).Distinct().Count() > 1)
            .Select(g => $"{g.Key}: {string.Join(", ", g.Select(k => k.Name).Distinct())}");

        shared.Should().BeEmpty();
        Data.Positions.All.Should().OnlyContain(p => Data.Positions.Resolve(p.System, p.Name) == p);
    }

    [Theory]
    [InlineData("Green Glade Station", "HUR-L1 Green Glade Station")]
    [InlineData("Melodic Fieids", "HUR-L4 Melodic Fields Station")]
    [InlineData("Shallow Fields Station", "CRU-L4 Shallow Fields Station")]
    [InlineData("Everus Harbor", "Everus Harbor")]
    public void A_delivery_line_names_an_L_station_without_its_code(string scanned, string position) =>
        Data.Positions.Resolve(StarSystem.Stanton, scanned)!.Name.Should().Be(position);

    // B23, P4 (D140): the game's names of the four spaceports are the pin's contractNames, no alias list; read with where
    // they lie, as the parser keeps it, they resolve the same.
    [Theory]
    [InlineData("NB Int. Spaceport", "New Babbage")]
    [InlineData("Teasa Spaceport", "Lorville")]
    [InlineData("Riker Memorial Spaceport", "Area18")]
    [InlineData("August Dunlow Spaceport", "Orison")]
    [InlineData("NB Int. Spaceport on microTech", "New Babbage")]
    [InlineData("Teasa Spaceport in Lorville", "Lorville")]
    public void The_games_names_of_the_spaceports_resolve_to_their_city(string read, string city) =>
        PlaceMatch.One(StarSystem.Stanton, read, Data.Positions).Position!.Name.Should().Be(city);

    // Design §7.3 (T13.0a), T13.3 through Board.For: the boards as the terminal shows them to a Senior. Everus has 23
    // local templates, not the 22 of the T13.3 start prompt (Rookie 11, Junior 5, Member 2, Experienced 3, Senior 2);
    // Port Tressler was never scanned. K21a (D136): the area's planetary block on top, up to Senior (Hurston 62 of 63).
    // K21c (D138): the area's local block too, all of it up to Experienced (Hurston 16, microTech 12).
    [Theory]
    [InlineData("Stanton1", 92, 23, 62, 16)]
    [InlineData("Stanton2", 88, 19, 30, 0)]
    [InlineData("Stanton3", 91, 22, 26, 0)]
    [InlineData("Stanton4", 89, 20, 69, 12)]
    public void The_boards_count_their_templates(string areaKey, int count, int stellar, int planetary, int local)
    {
        var board = Board.For(Data.Templates, StarSystem.Stanton, areaKey, HaulRank.Senior, faction: null);

        board.Templates.Should().HaveCount(count + planetary + local);
        board.Block(HaulMissionType.Stellar).Should().HaveCount(stellar);
        board.Block(HaulMissionType.Planetary).Should().HaveCount(planetary);
        board.Block(HaulMissionType.Local).Should().HaveCount(local);
        board.Hub.Should().Be(BoardHubs.ByArea[areaKey]);
    }

    [Theory]
    [InlineData(HaulFaction.Hh, 31)]
    [InlineData(HaulFaction.Cfp, 31)]
    [InlineData(null, 62)]
    public void The_Pyro_board_counts_Solar_of_the_faction(HaulFaction? faction, int count) =>
        Board.For(Data.Templates, StarSystem.Pyro, Board.PyroSolar, HaulRank.Senior, faction).Templates.Should().HaveCount(count);

    // Design §9.3: the distances the design measured from starmap_positions.json.
    [Theory]
    [InlineData("HUR-L1 Green Glade Station", 1.3)]
    [InlineData("Baijini Point", 22.9)]
    public void Distances_from_Everus_Harbor_match_the_design(string place, double gm)
    {
        var everus = Data.Positions.Find(StarSystem.Stanton, "Everus Harbor")!;

        Positions.DistanceGm(everus, Data.Positions.Find(StarSystem.Stanton, place)!).Should().BeApproximately(gm, 0.1);
    }

    // D121: the hub table is hand-kept; a hub renamed by CIG fails here, not silently in the matrix.
    [Fact]
    public void Every_board_hub_is_a_station_of_Stanton() =>
        BoardHubs.ByArea.Values.Should().OnlyContain(hub => Data.Positions.Find(StarSystem.Stanton, hub) != null);

    // With the hubs, the local stellar blocks have both sides; only the system-wide ones stay without a place (T13.3).
    [Fact]
    public void Only_the_system_wide_stellar_templates_stay_without_a_place_in_Stanton()
    {
        var matrix = PortMatrix.Build(Data.Templates, RouteFilter.Default with { MissionType = HaulMissionType.Stellar });

        matrix.WithoutPlace.Should().Be(75);
        matrix.Pickups.Take(4).Should().Equal("Everus Harbor", "Seraphim Station", "Baijini Point", "Port Tressler");
        matrix.Dropoffs.Take(4).Should().Equal("Everus Harbor", "Seraphim Station", "Baijini Point", "Port Tressler");
        matrix.Dropoffs.Skip(4).First().Should().StartWith("HUR-L1 ", "the L stations follow the hubs, Hurston's first");
    }

    [Fact]
    public void Red_Wind_carries_no_reward_and_Covalex_always_one()
    {
        Data.Templates.Where(t => t.Contractor == HaulContractor.RedWind).Should().OnlyContain(t => t.Reward == null);
        Data.Templates.Where(t => t.Contractor == HaulContractor.Covalex).Should().OnlyContain(t => t.Reward > 0);
    }

    // K21a (D136): a Stanton board is its area's Covalex stellar block, the system-wide stellar ones and its area's
    // planetary block; the block of the recipe and the rings stays stellar. K21c (D138): and its area's local block.
    // Counts of ships-2026.11.2 (09.12.2026).
    [Theory]
    [InlineData("Stanton1", 23, 63, 16)]
    [InlineData("Stanton2", 19, 30, 0)]
    [InlineData("Stanton3", 22, 26, 0)]
    [InlineData("Stanton4", 21, 70, 12)]
    public void A_Stanton_board_holds_its_stellar_block_the_system_wide_and_its_planetary_and_local_block(string area, int stellar, int planetary, int local)
    {
        var board = Board.For(Data.Templates, StarSystem.Stanton, area, HaulRank.Master, null);

        board.Block(HaulMissionType.Stellar).Should().HaveCount(stellar).And.OnlyContain(t => t.MissionType == HaulMissionType.Stellar);
        board.Block(HaulMissionType.Planetary).Should().HaveCount(planetary).And.OnlyContain(t => t.MissionType == HaulMissionType.Planetary && t.AreaKey == area);
        board.Block(HaulMissionType.Local).Should().HaveCount(local).And.OnlyContain(t => t.MissionType == HaulMissionType.Local && t.AreaKey == area);
        board.Templates.Should().HaveCount(stellar + 75 + planetary + local);
    }

    // K21a (D122 addendum): a scan's area comes from its places. Every place a planetary or local (K21c) pool names lies in
    // its template's area, and every hub in its own: the rule (parent, moon, L code, else the nearest planet) holds for the
    // whole pin. 189 planetary, 28 local (Hurston 16, microTech 12).
    [Theory]
    [InlineData(HaulMissionType.Planetary, 189)]
    [InlineData(HaulMissionType.Local, 28)]
    public void Every_place_of_a_planetary_or_local_pool_lies_in_its_templates_area_and_every_hub_in_its_own(HaulMissionType type, int count)
    {
        var planetary = Data.Templates.Where(t => t.Contractor == HaulContractor.Covalex && t.MissionType == type && t.System == StarSystem.Stanton).ToList();
        var wrong = planetary
            .SelectMany(t => t.PickupPool.Concat(t.DropoffPool).Select(place => (t, place)))
            .Select(x => (x.t, x.place, Area: BoardHubs.AreaOf(Data.Positions.Find(StarSystem.Stanton, x.place)!, Data.Positions)))
            .Where(x => x.Area != x.t.AreaKey)
            .Select(x => $"{x.place} in {x.Area ?? "none"}, template {x.t.Uuid} in {x.t.AreaKey}");

        planetary.Should().HaveCount(count);
        wrong.Should().BeEmpty();
        BoardHubs.ByArea.Should().OnlyContain(h => BoardHubs.AreaOf(Data.Positions.Find(StarSystem.Stanton, h.Value)!, Data.Positions) == h.Key);
    }

    // K21c (D138): one key on two planets (Junior Direct Small Stims for 52,500, from HDPC-Cassillo on Hurston, from
    // microTech Logistics Depot S4LD13 on microTech); the places give each scan its area's template.
    [Theory]
    [InlineData("HDPC-Cassillo", "Lorville", "HaulCargo_AToB_Processed_Stims_Stanton1_SmallGrade2")]
    [InlineData("microTech Logistics Depot S4LD13", "New Babbage", "HaulCargo_AToB_Processed_Stims_Stanton4_SmallGrade3")]
    public void A_local_scan_is_the_one_local_template_of_its_places_area(string pickup, string destination, string debugName)
    {
        var key = new ObservationKey(HaulContractor.Covalex, HaulRank.Junior, HaulSize.Small, true, 52_500, ["Stims"]);
        var scan = new ObservedScan(key, null, [pickup], [new ObservedDelivery(destination, "Stims", 12)], new DateTime(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc));

        TemplateMatch.Find(Observation.Of(scan), Data.Templates, Data.Positions)
            .Should().BeOfType<MatchResult.Matched>().Which.Template.DebugName.Should().Be(debugName);
    }

    // K21c, A1 of the plan: with the commodities, no local key is a stellar or a planetary one; the precedence (D122
    // addendum) only guards. A pin bump that brings one fails here and is looked at.
    [Fact]
    public void No_local_key_is_a_stellar_or_planetary_key_of_the_pin()
    {
        static string Key(HaulTemplate t) =>
            $"{t.Rank}|{t.Size}|{t.Direct}|{t.Reward}|{string.Join(",", t.Legs.Select(l => OcrText.AnchorForm(l.Commodity)).Distinct().Order(StringComparer.Ordinal))}";
        var covalex = Data.Templates.Where(t => t.Contractor == HaulContractor.Covalex && t.System == StarSystem.Stanton).ToList();
        var local = covalex.Where(t => t.MissionType == HaulMissionType.Local).Select(Key).ToHashSet(StringComparer.Ordinal);

        covalex.Where(t => t.MissionType != HaulMissionType.Local && local.Contains(Key(t))).Select(t => t.DebugName).Should().BeEmpty();
    }
}
