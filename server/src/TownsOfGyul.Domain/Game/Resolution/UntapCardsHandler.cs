using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Game.Resolution;

public sealed class UntapCardsHandler : EffectActionHandler<UntapCards>
{
    protected override GameState Apply(EffectContext context, UntapCards action)
    {
        GameState current = context.State;
        foreach (Player player in context.State.Players)
        {
            Player refreshed = player;
            foreach (Guid targetId in context.TargetIds)
            {
                CardInstance? card = refreshed.FindInPlay(targetId);
                if (card is not null)
                {
                    refreshed = refreshed.WithCardInPlay(card with { IsUsed = false });
                }
            }

            current = current.WithPlayer(refreshed);
        }

        return current;
    }
}
