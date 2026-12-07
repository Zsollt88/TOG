namespace TownsOfGyul.Domain.Effects;

// "You gain those resources which that building can produce" (Trading burrow).
public sealed record GainTargetProduction(EffectRecipient Recipient = EffectRecipient.Self) : EffectAction;
