using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Tests.Cards;

public sealed class CardDefinitionTests
{
    private static readonly string[] NoPrerequisites = Array.Empty<string>();
    private static readonly PlayRestriction[] NoRestrictions = Array.Empty<PlayRestriction>();
    private static readonly EffectDefinition[] NoEffects = Array.Empty<EffectDefinition>();

    [Fact]
    public void Building_ReportsBuildingCategoryAndLevel()
    {
        BuildingDefinition furnace = CreateBuilding("8th");

        Assert.Equal(CardCategory.Building, furnace.Category);
        Assert.Equal(BuildingLevel.I, furnace.Level);
    }

    [Fact]
    public void Person_ReportsPersonCategoryAndCosts()
    {
        CardCost playCost = new CardCost(new ResourceAmount(Common: 1));

        PersonDefinition hunter = CreatePerson(1, playCost);

        Assert.Equal(CardCategory.Person, hunter.Category);
        Assert.Equal(1, hunter.CapacityCost);
        Assert.Equal(playCost, hunter.PlayCost);
    }

    [Fact]
    public void Event_ReportsEventCategoryAndCost()
    {
        CardCost playCost = new CardCost(new ResourceAmount(Gold: 2));

        EventDefinition drillingDown = new EventDefinition(
            playCost,
            "drilling-down",
            "Drilling down",
            "8th",
            Faction.Worker,
            null,
            NoPrerequisites,
            NoRestrictions,
            string.Empty,
            NoEffects);

        Assert.Equal(CardCategory.Event, drillingDown.Category);
        Assert.Equal(playCost, drillingDown.PlayCost);
    }

    [Fact]
    public void TownCard_IsNotNeutral()
    {
        BuildingDefinition townCard = CreateBuilding("Ice Tusk");

        Assert.False(townCard.IsNeutral);
    }

    [Fact]
    public void NullTown_IsNeutral()
    {
        BuildingDefinition neutralCard = CreateBuilding(null);

        Assert.True(neutralCard.IsNeutral);
    }

    [Fact]
    public void Prerequisites_AreCopiedFromCaller()
    {
        List<string> prerequisites = new List<string> { "Chief Engineer" };
        BuildingDefinition building = CreateBuilding("8th", prerequisites);

        prerequisites.Add("Hunter");

        Assert.Single(building.Prerequisites);
    }

    [Fact]
    public void RepeatedPrerequisite_IsKept()
    {
        string[] prerequisites = new[] { "Chief Engineer", "Chief Engineer" };

        BuildingDefinition building = CreateBuilding("8th", prerequisites);

        Assert.Equal(2, building.Prerequisites.Count);
    }

    [Fact]
    public void BlankName_Throws()
    {
        Assert.Throws<ArgumentException>(() => new BuildingDefinition(
            BuildingLevel.I,
            "furnace",
            " ",
            "8th",
            Faction.Worker,
            null,
            NoPrerequisites,
            NoRestrictions,
            string.Empty,
            NoEffects));
    }

    [Fact]
    public void NegativeCapacityCost_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreatePerson(-1, CardCost.None));
    }

    [Fact]
    public void NullPlayCost_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => CreatePerson(1, null!));
    }

    private static BuildingDefinition CreateBuilding(string? townId)
    {
        return CreateBuilding(townId, NoPrerequisites);
    }

    private static BuildingDefinition CreateBuilding(string? townId, IReadOnlyList<string> prerequisites)
    {
        return new BuildingDefinition(
            BuildingLevel.I,
            "furnace",
            "Furnace",
            townId,
            Faction.Worker,
            Production.Single(new ResourceAmount(Common: 1)),
            prerequisites,
            NoRestrictions,
            string.Empty,
            NoEffects);
    }

    private static PersonDefinition CreatePerson(int capacityCost, CardCost playCost)
    {
        return new PersonDefinition(
            capacityCost,
            playCost,
            "hunter",
            "Hunter",
            "Ice Tusk",
            Faction.Worker,
            null,
            NoPrerequisites,
            NoRestrictions,
            string.Empty,
            NoEffects);
    }
}
