using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

public sealed class GainResourcePerXHandler : EffectActionHandler<GainResourcePerX>
{
    protected override GameState Apply(EffectContext context, GainResourcePerX action)
    {
        Player receiver = context.State.GetPlayer(context.Controller);
        Player richer = receiver with { Resources = receiver.Resources + action.PerX.Times(context.X) };
        return context.State.WithPlayer(richer);
    }
}
