using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

public sealed class GainResourceHandler : EffectActionHandler<GainResource>
{
    protected override GameState Apply(EffectContext context, GainResource action)
    {
        Player receiver = context.State.GetPlayer(context.Resolve(action.Recipient));
        Player richer = receiver with { Resources = receiver.Resources + action.Amount };
        return context.State.WithPlayer(richer);
    }
}
