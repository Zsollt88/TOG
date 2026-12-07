using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Effects;

// "Gain 3 rare resources."
public sealed record GainResource(ResourceAmount Amount, EffectRecipient Recipient = EffectRecipient.Self) : EffectAction
{
    public ResourceAmount Amount { get; } = EnsureNotNull(Amount);

    private static ResourceAmount EnsureNotNull(ResourceAmount amount)
    {
        ArgumentNullException.ThrowIfNull(amount, nameof(Amount));
        return amount;
    }
}
