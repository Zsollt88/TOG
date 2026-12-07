using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Game.Handlers;

// Shared checks for costs that may contain X.
public static class PaymentRules
{
    // Null when X fits the cost (no X on the cost means X must be 0).
    public static string? CheckX(CardCost cost, int x)
    {
        ArgumentNullException.ThrowIfNull(cost);
        if (x < 0)
        {
            return "X can not be negative.";
        }

        if (!cost.HasVariableX && x != 0)
        {
            return "This cost has no X.";
        }

        return null;
    }

    public static string? CheckAffordable(Player player, ResourceAmount cost)
    {
        if (player.Resources.Covers(cost))
        {
            return null;
        }

        return "You can not pay this cost.";
    }
}
