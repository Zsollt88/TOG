using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Handlers;

namespace TownsOfGyul.Domain.Game;

// The single entry point: (state, action) => result. An illegal action leaves the state unchanged.
public sealed class GameEngine
{
    private readonly Dictionary<Type, IGameActionHandler> _handlers;
    private readonly TurnFlow _turnFlow;

    public GameEngine(IEnumerable<IGameActionHandler> handlers, TurnFlow turnFlow)
    {
        ArgumentNullException.ThrowIfNull(handlers);
        ArgumentNullException.ThrowIfNull(turnFlow);
        _handlers = handlers.ToDictionary(handler => handler.ActionType);
        _turnFlow = turnFlow;
    }

    public ActionResult Apply(GameState state, GameAction action)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(action);

        if (state.IsOver)
        {
            return ActionResult.Reject(state, "The game is over.");
        }

        if (!_handlers.TryGetValue(action.GetType(), out IGameActionHandler? handler))
        {
            return ActionResult.Reject(state, $"Unknown action '{action.GetType().Name}'.");
        }

        string? problem = handler.Validate(state, action);
        if (problem is not null)
        {
            return ActionResult.Reject(state, problem);
        }

        GameState executed = handler.Execute(state, action);
        GameState logged = executed with { Log = executed.Log.Add(action) };
        GameState advanced = _turnFlow.Advance(logged, action);
        return ActionResult.Accept(advanced);
    }
}
