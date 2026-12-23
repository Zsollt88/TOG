namespace TownsOfGyul.Domain.Effects;

// Changes what matching cards of one player produce; lives as a ProductionCalculation modifier.
public sealed record ModifyProduction(
    EffectRecipient Owner,
    TargetFilter Filter,
    ProductionModification Modification,
    int Amount = 0) : EffectAction
{
    public TargetFilter Filter { get; } = EnsureNotNull(Filter);

    public int Amount { get; } = EnsureNotNegative(Amount);

    private static TargetFilter EnsureNotNull(TargetFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter, nameof(Filter));
        return filter;
    }

    private static int EnsureNotNegative(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Amount), amount, "Amount can not be negative.");
        }

        return amount;
    }
}
