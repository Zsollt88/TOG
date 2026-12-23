using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Tests.Support;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Tests.Zones;

public sealed class CapacityTests
{
    private readonly CapacityCalculator _calculator = new CapacityCalculator();

    [Fact]
    public void RulesExample_ThreeLevelOneAndOneLevelTwo_GiveFive()
    {
        BuildingZone zone = TestCards.ZoneWith(
            TestCards.Building(BuildingLevel.I, faceUp: true),
            TestCards.Building(BuildingLevel.I, faceUp: true),
            TestCards.Building(BuildingLevel.I, faceUp: true),
            TestCards.Building(BuildingLevel.II, faceUp: true));

        Assert.Equal(5, _calculator.Calculate(zone));
    }

    [Fact]
    public void FaceDownBuildings_GiveNoCapacity()
    {
        BuildingZone zone = TestCards.ZoneWith(
            TestCards.Building(BuildingLevel.I, faceUp: true),
            TestCards.Building(BuildingLevel.II, faceUp: false),
            TestCards.Building(BuildingLevel.III, faceUp: false));

        Assert.Equal(1, _calculator.Calculate(zone));
    }

    [Fact]
    public void LevelThreeBuilding_GivesThree()
    {
        BuildingZone zone = TestCards.ZoneWith(TestCards.Building(BuildingLevel.III, faceUp: true));

        Assert.Equal(3, _calculator.Calculate(zone));
    }
}
