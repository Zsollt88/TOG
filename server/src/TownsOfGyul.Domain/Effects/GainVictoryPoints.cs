namespace TownsOfGyul.Domain.Effects;

// "Your opponent gains 1 VP" or "Produce 2 VP in the Scoring phase".
public sealed record GainVictoryPoints(int Amount, EffectRecipient Recipient = EffectRecipient.Self) : EffectAction
{
    public int Amount { get; } = EnsureNotNegative(Amount);

    private static int EnsureNotNegative(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(Amount), amount, "A VP gain can not be negative.");
        }

        return amount;
    }
}
