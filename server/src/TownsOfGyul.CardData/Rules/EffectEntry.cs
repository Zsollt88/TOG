using TownsOfGyul.CardData.Text;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.CardData.Rules;

// Seed form of an EffectDefinition.
public sealed record EffectEntry(
    EffectTrigger Trigger,
    EffectDuration Duration,
    ActionEntry Action,
    CostText? ActivationCost = null,
    TargetEntry? Target = null);
