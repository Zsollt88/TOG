using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Stores the discount with its targets and X; the CostCalculation hook reads it.
public sealed class ModifyCostHandler : EffectActionHandler<ModifyCost>
{
    protected override GameState Apply(EffectContext context, ModifyCost action)
    {
        ActiveEffect active = ActiveEffect.Start(context.SourceId, context.Controller, context.Effect, context.State.Round, context.TargetIds, context.X);
        return context.State with { ActiveEffects = context.State.ActiveEffects.Add(active) };
    }
}
