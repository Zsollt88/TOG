namespace TownsOfGyul.Domain.Effects;

// "+1 VP per your active Religious building": counts matching cards of CountedOwner.
public sealed record GainVictoryPointsPerCard(
    int PerCard,
    TargetFilter Filter,
    EffectRecipient CountedOwner = EffectRecipient.Self,
    EffectRecipient Recipient = EffectRecipient.Self) : EffectAction
{
    public int PerCard { get; } = EnsureNotNegative(PerCard);

    public TargetFilter Filter { get; } = EnsureNotNull(Filter);

    private static TargetFilter EnsureNotNull(TargetFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter, nameof(Filter));
        return filter;
    }

    private static int EnsureNotNegative(int perCard)
    {
        if (perCard < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PerCard), perCard, "VP per card can not be negative.");
        }

        return perCard;
    }
}
