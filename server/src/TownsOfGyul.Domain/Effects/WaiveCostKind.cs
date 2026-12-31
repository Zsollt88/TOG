namespace TownsOfGyul.Domain.Effects;

// The targeted building costs none of one resource; the player names it as the chosen option.
public sealed record WaiveCostKind : EffectAction;
