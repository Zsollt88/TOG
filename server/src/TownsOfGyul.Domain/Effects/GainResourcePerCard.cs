using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Effects;

// "+1 gold for each active Merchant townfolk": a one-off gain, not a card's production.
public sealed record GainResourcePerCard(
    ResourceAmount PerCard,
    TargetFilter Filter) : EffectAction
{
    public ResourceAmount PerCard { get; } = EnsureNotNull(PerCard, nameof(PerCard));

    public TargetFilter Filter { get; } = EnsureNotNull(Filter, nameof(Filter));

    private static T EnsureNotNull<T>(T value, string name)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(value, name);
        return value;
    }
}
