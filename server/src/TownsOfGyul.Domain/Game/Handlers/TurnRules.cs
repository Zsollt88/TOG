namespace TownsOfGyul.Domain.Game.Handlers;

// Shared precondition checks used by several handlers.
public static class TurnRules
{
    // Null when it is this player's turn in the Activation phase.
    public static string? CheckCanAct(GameState state, PlayerId player)
    {
        if (state.Phase != TurnPhase.Activation)
        {
            return "Actions can only be taken in the Activation phase.";
        }

        if (state.ActivePlayer != player)
        {
            return "It is not your turn.";
        }

        if (state.GetPlayer(player).HasPassed)
        {
            return "You already passed this round.";
        }

        return null;
    }

    public static string? CheckSetup(GameState state, PlayerId player)
    {
        if (state.Phase != TurnPhase.Setup)
        {
            return "The opening hand can only be changed before the first round.";
        }

        if (state.GetPlayer(player).IsReady)
        {
            return "You already kept your opening hand.";
        }

        return null;
    }
}
