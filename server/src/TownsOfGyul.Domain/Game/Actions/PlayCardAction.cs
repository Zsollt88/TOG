namespace TownsOfGyul.Domain.Game.Actions;

// Play a person or event from hand, paying its printed cost (X when the cost has one).
// ChosenOption names the resource for a card that waives one (Alternative building process).
public sealed record PlayCardAction(
    PlayerId Player,
    Guid HandCardId,
    int X = 0,
    IReadOnlyList<Guid>? TargetIds = null,
    int ChosenOption = 0) : ActivationAction(Player)
{
    public IReadOnlyList<Guid> TargetIds { get; } = TargetIds ?? Array.Empty<Guid>();
}
