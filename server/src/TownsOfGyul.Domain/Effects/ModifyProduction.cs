using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Effects;

// Changes what matching cards of one player produce; lives as a ProductionCalculation modifier.
public sealed record ModifyProduction(
    EffectRecipient Owner,
    TargetFilter Filter,
    ProductionModification Modification,
    int Amount = 0,
    ResourceAmount? Bonus = null) : EffectAction
{
    public TargetFilter Filter { get; } = EnsureNotNull(Filter);

    public int Amount { get; } = EnsureNotNegative(Amount);

    public ResourceAmount? Bonus { get; } = EnsureBonusFits(Bonus, Modification);

    private static TargetFilter EnsureNotNull(TargetFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter, nameof(Filter));
        return filter;
    }

    // The bonus changes need their bonus, and no other change may carry one.
    private static ResourceAmount? EnsureBonusFits(ResourceAmount? bonus, ProductionModification modification)
    {
        bool needsBonus = modification == ProductionModification.AddBonus || modification == ProductionModification.AddBonusPerOtherMatch;
        bool hasBonus = bonus is not null;
        if (needsBonus != hasBonus)
        {
            throw new ArgumentException("Exactly the bonus changes take a bonus.", nameof(Bonus));
        }

        return bonus;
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
