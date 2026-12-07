using TownsOfGyul.Domain.Game.Actions;

namespace TownsOfGyul.Domain.Game.Handlers;

// Validates and carries out one kind of action (one handler per Command type).
public interface IGameActionHandler
{
    Type ActionType { get; }

    // Null when the action is legal, otherwise the reason it is not.
    string? Validate(GameState state, GameAction action);

    GameState Execute(GameState state, GameAction action);
}
