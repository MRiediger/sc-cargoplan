using CargoPlan.Core.Routing;
using CargoPlan.Core.ShipData;
using CargoPlan.Import.Contracts;

namespace CargoPlan.Import.Tests;

/// <summary>
/// Data test (T13.3): every place the RawText fixtures name, as the parser reads it, against the positions of the pinned
/// release (D113), resolved as the matching does (<see cref="PlaceMatch"/>, B23, D140). A pin bump or a parser change
/// can fail it, which is its job. Places torn past any start of a place stay unresolved; they are listed here, not guessed.
/// </summary>
public sealed class FixturePlacesTests
{
    private static readonly Lazy<Positions> Pinned = new(() =>
        HaulingFiles.Load(ActiveShipData.ReadBaseline(ActiveShipData.BaselineFolder)).Should().BeOfType<HaulingLoad.Loaded>().Which.Data.Positions);

    // Fixture → places the pin can't resolve, as read: names torn by the capture past any start of a place (B23, D140).
    private static readonly Dictionary<string, string[]> Unresolved = new(StringComparer.Ordinal)
    {
        [ImportFixtures.WasteTornAbov] = ["HuR-L5 High Course St", "HUR-L1 Green Gle", "HUR-L3 Thundg"],
    };

    [Theory]
    [MemberData(nameof(ContractTextParserTests.AllRawTextFixtures), MemberType = typeof(ContractTextParserTests))]
    public void Every_place_of_a_fixture_resolves_or_is_listed_as_torn(string fixture)
    {
        var scanned = ScannedContract.Read(ImportFixtures.RawText(fixture));
        var system = scanned.Title?.Contractor == HaulContractor.RedWind ? StarSystem.Pyro : StarSystem.Stanton;
        string[] stops = [.. scanned.Stops.Select(s => s.Destination).Distinct(StringComparer.Ordinal)];

        var (pickups, destinations) = PlaceMatch.Of(system, scanned.Pickups, stops, Pinned.Value);
        PlaceHit[] hits = [.. pickups.Concat(destinations).DistinctBy(h => h.Read, StringComparer.Ordinal)];

        string[] unresolved = [.. hits.Where(h => h.Position is null).Select(h => h.Read)];

        unresolved.Should().BeEquivalentTo(Unresolved.GetValueOrDefault(fixture, []),
            $"{fixture} reads {string.Join(" | ", hits.Select(h => $"{h.Read} → {h.Position?.Name ?? "-"} ({h.Step})"))}");
    }
}
