using CargoPlan.Core.Models;
using CargoPlan.Core.Routing;

namespace CargoPlan.App.Tests;

/// <summary>The log line of a scan's match (T13.3): a planetary (K21a) or local (K21c, D138) template names its area and type.</summary>
public sealed class MatchLogTextTests
{
    [Theory]
    [InlineData(HaulMissionType.Stellar, "Stanton1", "matched Haul_Test")]
    [InlineData(HaulMissionType.Planetary, "Stanton2", "matched Haul_Test · Stanton2 planetary")]
    [InlineData(HaulMissionType.Local, "Stanton1", "matched Haul_Test · Stanton1 local")]
    public void A_match_names_its_template_and_beyond_stellar_its_area(HaulMissionType type, string area, string line) =>
        App.Describe(new MatchResult.Matched(Template(type, area))).Should().Be(line);

    private static HaulTemplate Template(HaulMissionType type, string area) => new(
        "uuid", "Haul_Test", HaulContractor.Covalex, "Junior Rank - Direct Small Cargo Haul", HaulRank.Junior, HaulSize.Small, true,
        HaulShape.AToB, 1, StarSystem.Stanton, area, type, null, 52_500, [new HaulLeg("Stims", 8, 16, CrateSize.Four)], [], []);
}
