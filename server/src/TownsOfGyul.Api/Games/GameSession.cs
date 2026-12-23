using TownsOfGyul.Domain.Game;

namespace TownsOfGyul.Api.Games;

// One running game. Actions on it are applied one at a time, so two requests never race.
public sealed class GameSession
{
    private readonly object _gate = new object();
    private GameState _state;

    public GameSession(Guid id, GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        Id = id;
        _state = state;
    }

    public Guid Id { get; }

    public GameState State
    {
        get
        {
            lock (_gate)
            {
                return _state;
            }
        }
    }

    // Runs the engine against the current state and keeps the result only if it was accepted.
    public ActionResult Apply(Func<GameState, ActionResult> engineStep)
    {
        ArgumentNullException.ThrowIfNull(engineStep);
        lock (_gate)
        {
            ActionResult result = engineStep(_state);
            if (result.Accepted)
            {
                _state = result.State;
            }

            return result;
        }
    }
}
