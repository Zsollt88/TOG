using System.Collections.Immutable;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Randomness;

namespace TownsOfGyul.Domain.Piles;

// A player's draw pile; index 0 is the top. Immutable, so every change returns a new deck.
public sealed class Deck
{
    public static Deck Empty { get; } = new Deck(ImmutableList<CardInstance>.Empty);

    private readonly ImmutableList<CardInstance> _cards;

    private Deck(ImmutableList<CardInstance> cards)
    {
        _cards = cards;
    }

    public static Deck From(IEnumerable<CardInstance> cards)
    {
        ArgumentNullException.ThrowIfNull(cards);
        IEnumerable<CardInstance> inDeck = cards.Select(card => card with { Zone = Zone.Deck, IsFaceUp = false, IsUsed = false });
        return new Deck(inDeck.ToImmutableList());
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

    public bool IsEmpty
    {
        get
        {
            return _cards.IsEmpty;
        }
    }

    // Fisher-Yates shuffle driven by the injected random source.
    public Deck Shuffle(IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(random);
        CardInstance[] cards = _cards.ToArray();
        for (int last = cards.Length - 1; last > 0; last--)
        {
            int swapWith = random.Next(last + 1);
            (cards[last], cards[swapWith]) = (cards[swapWith], cards[last]);
        }

        return new Deck(cards.ToImmutableList());
    }

    // An empty deck is not an error here: the loss is checked at the start of Upkeep.
    public DrawResult Draw()
    {
        if (IsEmpty)
        {
            return new DrawResult(this, null);
        }

        CardInstance top = _cards[0];
        CardInstance inHand = top with { Zone = Zone.Hand };
        return new DrawResult(new Deck(_cards.RemoveAt(0)), inHand);
    }

    // Moves up to count cards from the top to the discard pile.
    public MillResult Mill(int count)
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, "Can not mill a negative number of cards.");
        }

        int milledCount = Math.Min(count, _cards.Count);
        IEnumerable<CardInstance> milled = _cards.Take(milledCount).Select(card => card with { Zone = Zone.Discard });
        Deck remaining = new Deck(_cards.RemoveRange(0, milledCount));
        return new MillResult(remaining, milled.ToArray());
    }

    public Deck AddToBottom(IEnumerable<CardInstance> cards)
    {
        ArgumentNullException.ThrowIfNull(cards);
        IEnumerable<CardInstance> inDeck = cards.Select(card => card with { Zone = Zone.Deck, IsFaceUp = false, IsUsed = false });
        return new Deck(_cards.AddRange(inDeck));
    }
}
