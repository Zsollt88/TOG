using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// A played or activated ModifyProduction is timed: store it so the hook sees it in its rounds.
public sealed class ModifyProductionHandler : EffectActionHandler<ModifyProduction>
{
    protected override GameState Apply(EffectContext context, ModifyProduction action)
    {
        ActiveEffect active = ActiveEffect.Start(context.SourceId, context.Controller, context.Effect, context.State.Round, context.TargetIds, context.X);
        return context.State with { ActiveEffects = context.State.ActiveEffects.Add(active) };
    }
}
