using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Zones;

// A person or ongoing event in the townsfolk zone, with the capacity it takes up.
public sealed record TownsfolkEntry(CardInstance Card, int CapacityCost)
{
    public CardInstance Card { get; } = EnsureInTownsfolkZone(Card);

    public int CapacityCost { get; } = EnsureNotNegative(CapacityCost);

    private static CardInstance EnsureInTownsfolkZone(CardInstance card)
    {
        ArgumentNullException.ThrowIfNull(card, nameof(Card));
        if (card.Zone != Zone.Townsfolk)
        {
            throw new ArgumentException("A townsfolk entry must be in the townsfolk zone.", nameof(Card));
        }

        return card;
    }

    private static int EnsureNotNegative(int capacityCost)
    {
        if (capacityCost < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(CapacityCost), capacityCost, "Capacity cost can not be negative.");
        }

        return capacityCost;
    }
}
