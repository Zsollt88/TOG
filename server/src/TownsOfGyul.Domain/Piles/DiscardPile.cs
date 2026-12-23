using System.Collections.Immutable;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Piles;

// Played, milled and replaced cards; kept in order so return-from-discard effects can use it.
public sealed class DiscardPile
{
    public static DiscardPile Empty { get; } = new DiscardPile(ImmutableList<CardInstance>.Empty);

    private readonly ImmutableList<CardInstance> _cards;

    private DiscardPile(ImmutableList<CardInstance> cards)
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

    public DiscardPile Add(IEnumerable<CardInstance> cards)
    {
        ArgumentNullException.ThrowIfNull(cards);
        IEnumerable<CardInstance> discarded = cards.Select(card => card with { Zone = Zone.Discard, IsUsed = false, Status = StatusFlags.None });
        return new DiscardPile(_cards.AddRange(discarded));
    }

    public DiscardPile Add(CardInstance card)
    {
        ArgumentNullException.ThrowIfNull(card);
        CardInstance[] single = new[] { card };
        return Add(single);
    }
}
