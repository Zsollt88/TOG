using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Adds a status flag to each targeted card in play; Upkeep clears it.
public sealed class SetStatusHandler : EffectActionHandler<SetStatus>
{
    protected override GameState Apply(EffectContext context, SetStatus action)
    {
        GameState current = context.State;
        foreach (Guid targetId in context.TargetIds)
        {
            current = MarkCard(current, targetId, action.Status);
        }

        return current;
    }

    private static GameState MarkCard(GameState state, Guid targetId, StatusFlags status)
    {
        foreach (Player player in state.Players)
        {
            CardInstance? card = player.FindInPlay(targetId);
            if (card is not null)
            {
                CardInstance marked = card with { Status = card.Status | status };
                return state.WithPlayer(player.WithCardInPlay(marked));
            }
        }

        throw new InvalidOperationException("The status target is not in play.");
    }
}
