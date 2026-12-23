namespace TownsOfGyul.Domain.Cards;

// Every new copy starts with a fresh id, face-down, unused and without status.
public sealed class CardInstanceFactory : ICardInstanceFactory
{
    public CardInstance Create(string definitionId, Zone zone)
    {
        Guid instanceId = Guid.NewGuid();
        return new CardInstance(instanceId, definitionId, zone, IsFaceUp: false, IsUsed: false, StatusFlags.None);
    }
}
