using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Piles;

namespace TownsOfGyul.Domain.Game.Resolution;

public sealed class DrawCardsHandler : EffectActionHandler<DrawCards>
{
    protected override GameState Apply(EffectContext context, DrawCards action)
    {
        Player drawer = context.State.GetPlayer(context.Resolve(action.Recipient));
        for (int drawn = 0; drawn < action.Count; drawn++)
        {
            DrawResult result = drawer.Deck.Draw();
            if (result.Card is null)
            {
                break;
            }

            drawer = drawer with { Deck = result.Deck, Hand = drawer.Hand.Add(result.Card) };
        }

        return context.State.WithPlayer(drawer);
    }
}
