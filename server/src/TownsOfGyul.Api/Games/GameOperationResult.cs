using TownsOfGyul.Api.Contracts.Games;

namespace TownsOfGyul.Api.Games;

// What the service answers; the controller turns each case into an HTTP status.
public abstract record GameOperationResult
{
    private GameOperationResult()
    {
    }

    public sealed record Created(Guid GameId) : GameOperationResult;

    public sealed record Invalid(IReadOnlyList<string> Errors) : GameOperationResult;

    public sealed record NotFound(Guid GameId) : GameOperationResult;

    public sealed record Rejected(string Reason) : GameOperationResult;

    public sealed record Accepted(GameView View) : GameOperationResult;

    public sealed record OptionsListed(ActionOptionsView Options) : GameOperationResult;
}
