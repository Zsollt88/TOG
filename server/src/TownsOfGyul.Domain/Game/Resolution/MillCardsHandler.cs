using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Piles;

namespace TownsOfGyul.Domain.Game.Resolution;

// Never ends the game by itself: deck-out is judged at Upkeep (rules question 4).
public sealed class MillCardsHandler : EffectActionHandler<MillCards>
{
    protected override GameState Apply(EffectContext context, MillCards action)
    {
        Player loser = context.State.GetPlayer(context.Resolve(action.Recipient));
        MillResult result = loser.Deck.Mill(action.Count);
        Player milled = loser with { Deck = result.Deck, Discard = loser.Discard.Add(result.Milled) };
        return context.State.WithPlayer(milled);
    }
}
