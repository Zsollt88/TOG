using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Setup;
using TownsOfGyul.Domain.Tests.Support;

namespace TownsOfGyul.Domain.Tests.Setup;

public sealed class StarterBuildingZoneValidatorTests
{
    private readonly StarterBuildingZoneValidator _validator = new StarterBuildingZoneValidator();

    // A legal starting zone: 6 L1 (three face-up), 3 L2, 1 L3.
    private static List<StarterBuilding> LegalZone(string townId = "8th")
    {
        List<StarterBuilding> zone = new List<StarterBuilding>();
        for (int index = 0; index < 6; index++)
        {
            bool faceUp = index < 3;
            zone.Add(new StarterBuilding(TestDefinitions.Building("furnace", BuildingLevel.I, townId), faceUp));
        }

        for (int index = 0; index < 3; index++)
        {
            zone.Add(new StarterBuilding(TestDefinitions.Building("alloy", BuildingLevel.II, townId), false));
        }

        zone.Add(new StarterBuilding(TestDefinitions.Building("forge", BuildingLevel.III, townId), false));
        return zone;
    }

    [Fact]
    public void LegalZone_IsValid()
    {
        ValidationResult result = _validator.Validate("8th", LegalZone());

        Assert.True(result.IsValid);
    }

    [Fact]
    public void BothPlayersMayPickTheSameTown()
    {
        ValidationResult first = _validator.Validate("8th", LegalZone());
        ValidationResult second = _validator.Validate("8th", LegalZone());

        Assert.True(first.IsValid);
        Assert.True(second.IsValid);
    }

    [Fact]
    public void WrongLevelComposition_IsRejected()
    {
        List<StarterBuilding> zone = LegalZone();
        zone.RemoveAt(zone.Count - 1);

        ValidationResult result = _validator.Validate("8th", zone);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void WrongFaceUpCount_IsRejected()
    {
        List<StarterBuilding> zone = LegalZone();
        zone[3] = zone[3] with { FaceUp = true };

        ValidationResult result = _validator.Validate("8th", zone);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void FaceUpHigherLevel_IsRejected()
    {
        List<StarterBuilding> zone = LegalZone();
        zone[0] = zone[0] with { FaceUp = false };
        zone[6] = zone[6] with { FaceUp = true };

        ValidationResult result = _validator.Validate("8th", zone);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.Contains("level I"));
    }

    [Fact]
    public void OffTownBuilding_IsRejected()
    {
        List<StarterBuilding> zone = LegalZone();
        zone[9] = new StarterBuilding(TestDefinitions.Building("ice palace", BuildingLevel.III, "Ice Tusk"), false);

        ValidationResult result = _validator.Validate("8th", zone);

        Assert.False(result.IsValid);
    }
}
