using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.CardData.Rules;

// Seed form of a TargetSpec.
public sealed record TargetEntry(
    EffectRecipient Owner,
    FilterEntry Filter,
    TargetSelection Selection,
    CountEntry Count);

// Seed form of a TargetCount: Exactly(Number), UpTo(Number), EqualsX or All.
public sealed record CountEntry(TargetCountKind Kind, int Number = 0);
