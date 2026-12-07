using TownsOfGyul.Domain.Game.Actions;

namespace TownsOfGyul.Domain.Game.Handlers;

public sealed class PassHandler : GameActionHandler<PassAction>
{
    protected override string? Validate(GameState state, PassAction action)
    {
        return TurnRules.CheckCanAct(state, action.Player);
    }

    protected override GameState Execute(GameState state, PassAction action)
    {
        Player passed = state.GetPlayer(action.Player) with { HasPassed = true };
        return state.WithPlayer(passed);
    }
}
