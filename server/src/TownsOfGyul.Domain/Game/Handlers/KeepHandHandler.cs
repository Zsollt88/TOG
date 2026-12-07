using TownsOfGyul.Domain.Game.Actions;

namespace TownsOfGyul.Domain.Game.Handlers;

public sealed class KeepHandHandler : GameActionHandler<KeepHandAction>
{
    protected override string? Validate(GameState state, KeepHandAction action)
    {
        return TurnRules.CheckSetup(state, action.Player);
    }

    protected override GameState Execute(GameState state, KeepHandAction action)
    {
        Player ready = state.GetPlayer(action.Player) with { IsReady = true };
        return state.WithPlayer(ready);
    }
}
