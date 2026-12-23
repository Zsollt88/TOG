using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Piles;

// The deck after milling, and the cards that went to the discard pile.
public sealed record MillResult(Deck Deck, IReadOnlyList<CardInstance> Milled);
