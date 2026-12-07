namespace TownsOfGyul.Domain.Game;

public static class PlayerIdExtensions
{
    // The other seat.
    public static PlayerId Opponent(this PlayerId player)
    {
        if (player == PlayerId.One)
        {
            return PlayerId.Two;
        }

        return PlayerId.One;
    }
}
