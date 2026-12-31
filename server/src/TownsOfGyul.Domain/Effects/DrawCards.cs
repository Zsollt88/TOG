namespace TownsOfGyul.Domain.Effects;

// "Your opponent draws 1 card"; drawing from an empty deck does nothing.
public sealed record DrawCards(int Count, EffectRecipient Recipient = EffectRecipient.Self) : EffectAction
{
    public int Count { get; } = EnsurePositive(Count);

    private static int EnsurePositive(int count)
    {
        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(Count), count, "Draw at least one card.");
        }

        return count;
    }
}
