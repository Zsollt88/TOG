namespace TownsOfGyul.Domain.Game;

// The two ways a game ends, checked at the moments Rules.md names.
public static class WinConditions
{
    public const int VictoryPointGoal = 50;

    // Checked after Scoring. Both at 50+: higher VP wins, a tie is a draw (rules question 1).
    public static GameOutcome? CheckVictoryPoints(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        bool oneReached = state.PlayerOne.VictoryPoints >= VictoryPointGoal;
        bool twoReached = state.PlayerTwo.VictoryPoints >= VictoryPointGoal;

        if (!oneReached && !twoReached)
        {
            return null;
        }

        if (oneReached && twoReached)
        {
            return HigherVictoryPoints(state);
        }

        PlayerId winner = PlayerId.Two;
        if (oneReached)
        {
            winner = PlayerId.One;
        }

        return new GameOutcome(winner, GameEndReason.VictoryPoints);
    }

    // Checked at the start of Upkeep only (rules question 4). Both empty: a draw.
    public static GameOutcome? CheckDeckOut(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        bool oneEmpty = state.PlayerOne.Deck.IsEmpty;
        bool twoEmpty = state.PlayerTwo.Deck.IsEmpty;

        if (oneEmpty && twoEmpty)
        {
            return new GameOutcome(null, GameEndReason.DeckOut);
        }

        if (oneEmpty)
        {
            return new GameOutcome(PlayerId.Two, GameEndReason.DeckOut);
        }

        if (twoEmpty)
        {
            return new GameOutcome(PlayerId.One, GameEndReason.DeckOut);
        }

        return null;
    }

    private static GameOutcome HigherVictoryPoints(GameState state)
    {
        int one = state.PlayerOne.VictoryPoints;
        int two = state.PlayerTwo.VictoryPoints;
        if (one == two)
        {
            return new GameOutcome(null, GameEndReason.VictoryPoints);
        }

        PlayerId winner = PlayerId.Two;
        if (one > two)
        {
            winner = PlayerId.One;
        }

        return new GameOutcome(winner, GameEndReason.VictoryPoints);
    }
}
