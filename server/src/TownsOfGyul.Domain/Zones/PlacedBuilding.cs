using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Zones;

// A building copy in the zone, paired with its level so the zone never needs the catalog.
public sealed record PlacedBuilding(CardInstance Card, BuildingLevel Level)
{
    public CardInstance Card { get; } = EnsureInBuildingZone(Card);

    private static CardInstance EnsureInBuildingZone(CardInstance card)
    {
        ArgumentNullException.ThrowIfNull(card, nameof(Card));
        if (card.Zone != Zone.Building)
        {
            throw new ArgumentException("A placed building must be in the building zone.", nameof(Card));
        }

        return card;
    }
}
