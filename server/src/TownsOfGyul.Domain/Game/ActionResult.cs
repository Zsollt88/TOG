namespace TownsOfGyul.Domain.Game;

// What the engine answers: the new state, or the unchanged state and why it refused.
public sealed record ActionResult(GameState State, bool Accepted, string? RejectionReason)
{
    public static ActionResult Accept(GameState state)
    {
        return new ActionResult(state, true, null);
    }

    public static ActionResult Reject(GameState unchanged, string reason)
    {
        return new ActionResult(unchanged, false, reason);
    }
}
