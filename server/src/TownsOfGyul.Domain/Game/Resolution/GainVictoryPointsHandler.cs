using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

public sealed class GainVictoryPointsHandler : EffectActionHandler<GainVictoryPoints>
{
    protected override GameState Apply(EffectContext context, GainVictoryPoints action)
    {
        Player receiver = context.State.GetPlayer(context.Resolve(action.Recipient));
        Player scored = receiver with { VictoryPoints = receiver.VictoryPoints + action.Amount };
        return context.State.WithPlayer(scored);
    }
}
