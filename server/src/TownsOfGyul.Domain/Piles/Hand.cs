using System.Collections.Immutable;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Piles;

// A player's hidden hand; immutable, so every change returns a new hand.
public sealed class Hand
{
    public static Hand Empty { get; } = new Hand(ImmutableList<CardInstance>.Empty);

    private readonly ImmutableList<CardInstance> _cards;

    private Hand(ImmutableList<CardInstance> cards)
    {
        _cards = cards;
    }

    public IReadOnlyList<CardInstance> Cards
    {
        get
        {
            return _cards;
        }
    }

    public int Count
    {
        get
        {
            return _cards.Count;
        }
    }

    public Hand Add(CardInstance card)
    {
        ArgumentNullException.ThrowIfNull(card);
        if (Contains(card.InstanceId))
        {
            throw new InvalidOperationException("That card is already in the hand.");
        }

        CardInstance inHand = card with { Zone = Zone.Hand };
        return new Hand(_cards.Add(inHand));
    }

    public Hand Remove(Guid instanceId)
    {
        CardInstance card = Get(instanceId);
        return new Hand(_cards.Remove(card));
    }

    public bool Contains(Guid instanceId)
    {
        return _cards.Any(card => card.InstanceId == instanceId);
    }

    public CardInstance Get(Guid instanceId)
    {
        CardInstance? found = _cards.FirstOrDefault(card => card.InstanceId == instanceId);
        if (found is null)
        {
            throw new InvalidOperationException("That card is not in the hand.");
        }

        return found;
    }
}
