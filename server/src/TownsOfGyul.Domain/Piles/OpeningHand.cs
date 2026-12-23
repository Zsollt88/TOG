using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Randomness;
using TownsOfGyul.Domain.Setup;

namespace TownsOfGyul.Domain.Piles;

// A player's deck and hand before the first turn, and whether the one-time mulligan was used.
public sealed record OpeningHand(Deck Deck, Hand Hand, bool MulliganUsed)
{
    // Draws the six opening cards from an already shuffled deck.
    public static OpeningHand Deal(Deck shuffledDeck)
    {
        ArgumentNullException.ThrowIfNull(shuffledDeck);
        Deck deck = shuffledDeck;
        Hand hand = Hand.Empty;

        for (int drawn = 0; drawn < SetupRules.OpeningHandSize; drawn++)
        {
            DrawResult result = deck.Draw();
            deck = result.Deck;
            if (result.Card is not null)
            {
                hand = hand.Add(result.Card);
            }
        }

        return new OpeningHand(deck, hand, MulliganUsed: false);
    }

    // Rules.md: set the cards aside, draw that many, then shuffle the set-aside cards into the deck.
    public OpeningHand Mulligan(IReadOnlyList<Guid> returnedIds, IRandomSource random)
    {
        ArgumentNullException.ThrowIfNull(returnedIds);
        ArgumentNullException.ThrowIfNull(random);
        if (MulliganUsed)
        {
            throw new InvalidOperationException("The mulligan can be used only once per game.");
        }

        if (returnedIds.Distinct().Count() != returnedIds.Count)
        {
            throw new ArgumentException("A card can be returned only once.", nameof(returnedIds));
        }

        Hand hand = Hand;
        List<CardInstance> setAside = new List<CardInstance>();
        foreach (Guid id in returnedIds)
        {
            setAside.Add(hand.Get(id));
            hand = hand.Remove(id);
        }

        Deck deck = Deck;
        for (int drawn = 0; drawn < setAside.Count; drawn++)
        {
            DrawResult result = deck.Draw();
            deck = result.Deck;
            if (result.Card is not null)
            {
                hand = hand.Add(result.Card);
            }
        }

        Deck reshuffled = deck.AddToBottom(setAside).Shuffle(random);
        return new OpeningHand(reshuffled, hand, MulliganUsed: true);
    }
}
