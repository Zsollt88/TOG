using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Piles;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Game;

// Everything one player owns; immutable, changed through "with".
public sealed record Player(
    PlayerId Id,
    string TownId,
    ResourceAmount Resources,
    int VictoryPoints,
    Deck Deck,
    Hand Hand,
    DiscardPile Discard,
    BuildingZone Buildings,
    TownsfolkZone Townsfolk,
    bool HasPassed,
    bool MulliganUsed,
    bool IsReady)
{
    // Finds a card on the table (building or townsfolk zone).
    public CardInstance? FindInPlay(Guid instanceId)
    {
        if (Buildings.Contains(instanceId))
        {
            return Buildings.Get(instanceId).Card;
        }

        if (Townsfolk.Contains(instanceId))
        {
            return Townsfolk.Get(instanceId).Card;
        }

        return null;
    }

    // Stores a changed copy back into whichever zone holds it.
    public Player WithCardInPlay(CardInstance updated)
    {
        ArgumentNullException.ThrowIfNull(updated);
        if (Buildings.Contains(updated.InstanceId))
        {
            return this with { Buildings = Buildings.WithCard(updated) };
        }

        if (Townsfolk.Contains(updated.InstanceId))
        {
            return this with { Townsfolk = Townsfolk.WithCard(updated) };
        }

        throw new InvalidOperationException("That card is not in play.");
    }
}
