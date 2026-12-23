namespace TownsOfGyul.CardData.Rules;

// The hand-authored half of a card (D4): how its text behaves, keyed by card id.
// Pending marks a card whose ability is not authored yet (Phase 4); it plays as if it had none.
public sealed record CardRules(
    IReadOnlyList<string>? Prerequisites = null,
    IReadOnlyList<RestrictionEntry>? Restrictions = null,
    IReadOnlyList<EffectEntry>? Effects = null,
    bool Pending = false)
{
    public IReadOnlyList<string> Prerequisites { get; } = Prerequisites ?? Array.Empty<string>();

    public IReadOnlyList<RestrictionEntry> Restrictions { get; } = Restrictions ?? Array.Empty<RestrictionEntry>();

    public IReadOnlyList<EffectEntry> Effects { get; } = Effects ?? Array.Empty<EffectEntry>();
}
