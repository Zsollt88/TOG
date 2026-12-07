using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Costs;
using TownsOfGyul.Domain.Tests.Support;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Tests.Costs;

public sealed class BuildingCostCalculatorTests
{
    private readonly BuildingCostCalculator _calculator = new BuildingCostCalculator();

    [Fact]
    public void RevealLevelOne_WithNoFaceUp_CostsOneCommon()
    {
        ResourceAmount cost = _calculator.RevealCost(BuildingZone.Empty, BuildingLevel.I);

        Assert.Equal(new ResourceAmount(Common: 1), cost);
    }

    [Fact]
    public void RevealLevelOne_GrowsWithEachFaceUpLevelOne()
    {
        BuildingZone zone = TestCards.ZoneWith(
            TestCards.Building(BuildingLevel.I, faceUp: true),
            TestCards.Building(BuildingLevel.I, faceUp: true),
            TestCards.Building(BuildingLevel.I, faceUp: true),
            TestCards.Building(BuildingLevel.I, faceUp: false));

        ResourceAmount cost = _calculator.RevealCost(zone, BuildingLevel.I);

        Assert.Equal(new ResourceAmount(Common: 4), cost);
    }

    [Fact]
    public void RevealLevelTwo_GrowsByGoldAndCommonPerFaceUpLevelTwo()
    {
        BuildingZone zone = TestCards.ZoneWith(
            TestCards.Building(BuildingLevel.II, faceUp: true),
            TestCards.Building(BuildingLevel.I, faceUp: true));

        ResourceAmount cost = _calculator.RevealCost(zone, BuildingLevel.II);

        Assert.Equal(new ResourceAmount(Gold: 2, Common: 2), cost);
    }

    [Fact]
    public void RevealLevelThree_IsFlat()
    {
        ResourceAmount cost = _calculator.RevealCost(BuildingZone.Empty, BuildingLevel.III);

        Assert.Equal(new ResourceAmount(Gold: 2, Common: 2, Rare: 2), cost);
    }

    [Theory]
    [InlineData(BuildingLevel.I, 1)]
    [InlineData(BuildingLevel.II, 3)]
    [InlineData(BuildingLevel.III, 6)]
    public void PlacementCost_IsFlatGoldPerLevel(BuildingLevel level, int gold)
    {
        ResourceAmount cost = _calculator.PlacementCost(level);

        Assert.Equal(new ResourceAmount(Gold: gold), cost);
    }

    [Fact]
    public void RevealCost_IgnoresOtherLevels()
    {
        BuildingZone zone = TestCards.ZoneWith(
            TestCards.Building(BuildingLevel.II, faceUp: true),
            TestCards.Building(BuildingLevel.II, faceUp: true));

        ResourceAmount cost = _calculator.RevealCost(zone, BuildingLevel.I);

        Assert.Equal(new ResourceAmount(Common: 1), cost);
    }
}
