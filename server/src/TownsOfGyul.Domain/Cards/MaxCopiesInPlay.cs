namespace TownsOfGyul.Domain.Cards;

// A cap on one player's copies of a card in play, e.g. Hunter's limit of two.
public sealed record MaxCopiesInPlay(int Limit) : PlayRestriction
{
    public int Limit { get; } = EnsurePositive(Limit);

    // copiesInPlay is how many copies the player has in play before this one enters.
    public bool AllowsPlaying(int copiesInPlay)
    {
        // A negative count means the caller miscounted, so fail loudly.
        if (copiesInPlay < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(copiesInPlay), copiesInPlay, "A copy count can not be negative.");
        }

        if (copiesInPlay < Limit)
        {
            return true;
        }

        return false;
    }

    private static int EnsurePositive(int limit)
    {
        if (limit < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(Limit), limit, "A copy limit must be at least 1.");
        }

        return limit;
    }
}
