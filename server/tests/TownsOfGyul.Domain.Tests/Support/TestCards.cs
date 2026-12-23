using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Zones;
using TownsOfGyul.Domain.Piles;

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

    // A deck of distinct copies, ids "card-0", "card-1", ... from top to bottom.
    public static Deck DeckOf(int size)
    {
        List<CardInstance> cards = new List<CardInstance>();
        for (int index = 0; index < size; index++)
        {
            cards.Add(Factory.Create($"card-{index}", Zone.Deck));
        }

        return Deck.From(cards);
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
