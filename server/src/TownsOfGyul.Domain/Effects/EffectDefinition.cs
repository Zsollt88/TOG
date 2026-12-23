using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Effects;

// One printed ability: when, how long, what it costs, which cards it touches and what it does.
// A null Target means the effect touches no card.
public sealed record EffectDefinition(
    EffectTrigger Trigger,
    EffectDuration Duration,
    EffectAction Action,
    CardCost? ActivationCost = null,
    TargetSpec? Target = null)
{
    public EffectAction Action { get; } = EnsureNotNull(Action);

    public CardCost? ActivationCost { get; } = EnsureCostFitsTrigger(ActivationCost, Trigger);

    private static EffectAction EnsureNotNull(EffectAction action)
    {
        ArgumentNullException.ThrowIfNull(action, nameof(Action));
        return action;
    }

    // Only an activated ability can ask for a payment.
    private static CardCost? EnsureCostFitsTrigger(CardCost? cost, EffectTrigger trigger)
    {
        if (cost is not null && trigger != EffectTrigger.OnActivate)
        {
            throw new ArgumentException("Only OnActivate effects can have an activation cost.", nameof(ActivationCost));
        }

        return cost;
    }
}
