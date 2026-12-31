using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Effects;

// "Gain X gold", X being what the player paid (Export dominance).
public sealed record GainResourcePerX(ResourceAmount PerX) : EffectAction
{
    public ResourceAmount PerX { get; } = EnsureNotNull(PerX);

    private static ResourceAmount EnsureNotNull(ResourceAmount amount)
    {
        ArgumentNullException.ThrowIfNull(amount, nameof(PerX));
        return amount;
    }
}
