using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Tests.Support;

// Small builders so tests read as game situations, not constructor calls.
public static class TestCards
{
    private static readonly CardInstanceFactory Factory = new CardInstanceFactory();

    public static PlacedBuilding Building(BuildingLevel level, bool faceUp, string definitionId = "furnace")
    {
        CardInstance card = Factory.Create(definitionId, Zone.Building);
        CardInstance placed = card with { IsFaceUp = faceUp };
        return new PlacedBuilding(placed, level);
    }

    public static TownsfolkEntry Person(int capacityCost, string definitionId = "miner")
    {
        CardInstance card = Factory.Create(definitionId, Zone.Townsfolk);
        CardInstance placed = card with { IsFaceUp = true };
        return new TownsfolkEntry(placed, capacityCost);
    }

    public static BuildingZone ZoneWith(params PlacedBuilding[] buildings)
    {
        BuildingZone zone = BuildingZone.Empty;
        foreach (PlacedBuilding building in buildings)
        {
            zone = zone.Add(building);
        }

        return zone;
    }
}
