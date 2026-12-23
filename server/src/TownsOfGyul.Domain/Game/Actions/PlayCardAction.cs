namespace TownsOfGyul.Domain.Game.Actions;

// Play a person or event from hand, paying its printed cost (X when the cost has one).
public sealed record PlayCardAction(
    PlayerId Player,
    Guid HandCardId,
    int X = 0,
    IReadOnlyList<Guid>? TargetIds = null) : ActivationAction(Player)
{
    public IReadOnlyList<Guid> TargetIds { get; } = TargetIds ?? Array.Empty<Guid>();
}
