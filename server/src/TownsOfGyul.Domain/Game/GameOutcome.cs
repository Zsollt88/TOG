namespace TownsOfGyul.Domain.Game;

// How the game ended; a null Winner means a draw.
public sealed record GameOutcome(PlayerId? Winner, GameEndReason Reason)
{
    public bool IsDraw
    {
        get
        {
            return Winner is null;
        }
    }
}
