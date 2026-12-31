using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Cards;

// "Only if you have such a card in play", for conditions a card name can't express (rules question 7).
public sealed record RequiresInPlay(TargetFilter Filter) : PlayRestriction
{
    public TargetFilter Filter { get; } = EnsureNotNull(Filter);

    private static TargetFilter EnsureNotNull(TargetFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter, nameof(Filter));
        return filter;
    }
}
