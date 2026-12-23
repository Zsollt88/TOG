using System.Collections.Immutable;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Randomness;

namespace TownsOfGyul.Domain.Game;

// The whole game at one moment; the engine turns one state into the next.
public sealed record GameState(
    int Seed,
    int Round,
    TurnPhase Phase,
    PlayerId StartingPlayer,
    PlayerId ActivePlayer,
    Player PlayerOne,
    Player PlayerTwo,
    ImmutableList<GameAction> Log,
    ImmutableList<ActiveEffect> ActiveEffects,
    GameOutcome? Outcome)
{
    public bool IsOver
    {
        get
        {
            return Outcome is not null;
        }
    }

    public Player GetPlayer(PlayerId id)
    {
        if (id == PlayerId.One)
        {
            return PlayerOne;
        }

        return PlayerTwo;
    }

    public GameState WithPlayer(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);
        if (player.Id == PlayerId.One)
        {
            return this with { PlayerOne = player };
        }

        return this with { PlayerTwo = player };
    }

    public IEnumerable<Player> Players
    {
        get
        {
            yield return PlayerOne;
            yield return PlayerTwo;
        }
    }

    // Randomness derived from the seed and the log, so replaying the log replays the game.
    public IRandomSource CreateRandom()
    {
        int derivedSeed = unchecked((Seed * 397) ^ Log.Count);
        return new SeededRandomSource(derivedSeed);
    }
}
