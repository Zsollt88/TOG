using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Stores a timed effect with its targets, X and option; a hook or the Scoring phase reads it later.
public sealed class TimedEffectHandler<TAction> : EffectActionHandler<TAction>
    where TAction : EffectAction
{
    protected override GameState Apply(EffectContext context, TAction action)
    {
        ActiveEffect active = ActiveEffect.Start(
            context.SourceId,
            context.Controller,
            context.Effect,
            context.State.Round,
            context.TargetIds,
            context.X,
            context.ChosenOption);
        return context.State with { ActiveEffects = context.State.ActiveEffects.Add(active) };
    }
}
