using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Options;

// The pick a choice-bearing card asks for: how many, whose cards, and which ones are legal now.
public sealed record TargetChoice(
    TargetCountKind CountKind,
    int Count,
    EffectRecipient Owner,
    IReadOnlyList<Guid> LegalTargetIds);
