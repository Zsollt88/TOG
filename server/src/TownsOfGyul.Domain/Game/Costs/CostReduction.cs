using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Hooks;

namespace TownsOfGyul.Domain.Game.Costs;

// Takes resources off a cost: gold first, then common, then rare (rules question 11).
public sealed class CostReduction : IModifier<CostQuery, ResourceAmount>
{
    private readonly int _amount;

    public CostReduction(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "A reduction can not be negative.");
        }

        _amount = amount;
    }

    public ResourceAmount Modify(CostQuery query, ResourceAmount current)
    {
        int left = _amount;
        int gold = TakeFrom(current.Gold, ref left);
        int common = TakeFrom(current.Common, ref left);
        int rare = TakeFrom(current.Rare, ref left);
        return new ResourceAmount(gold, common, rare);
    }

    private static int TakeFrom(int available, ref int left)
    {
        int taken = Math.Min(available, left);
        left -= taken;
        return available - taken;
    }
}
