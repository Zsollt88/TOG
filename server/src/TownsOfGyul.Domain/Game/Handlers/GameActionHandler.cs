using TownsOfGyul.Domain.Game.Actions;

namespace TownsOfGyul.Domain.Game.Handlers;

// Typed base: subclasses work with their own action type instead of casting.
public abstract class GameActionHandler<TAction> : IGameActionHandler
    where TAction : GameAction
{
    public Type ActionType
    {
        get
        {
            return typeof(TAction);
        }
    }

    public string? Validate(GameState state, GameAction action)
    {
        return Validate(state, (TAction)action);
    }

    public GameState Execute(GameState state, GameAction action)
    {
        return Execute(state, (TAction)action);
    }

    protected abstract string? Validate(GameState state, TAction action);

    protected abstract GameState Execute(GameState state, TAction action);
}
