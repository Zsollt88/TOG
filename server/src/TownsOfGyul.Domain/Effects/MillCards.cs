namespace TownsOfGyul.Domain.Effects;

// "Throws 2 cards from the top of his deck": moves cards from a deck to its discard pile.
public sealed record MillCards(int Count, EffectRecipient Recipient = EffectRecipient.Opponent) : EffectAction
{
    public int Count { get; } = EnsurePositive(Count);

    private static int EnsurePositive(int count)
    {
        if (count < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(Count), count, "Mill at least one card.");
        }

        return count;
    }
}
