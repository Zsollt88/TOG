namespace TownsOfGyul.Domain.Game.Actions;

// Tap a face-up, unused card for its production and activated abilities.
// ChosenOption picks an OR-production; X and TargetIds feed the abilities (targets arrive in 1.11).
public sealed record ActivateCardAction(
    PlayerId Player,
    Guid CardId,
    int ChosenOption = 0,
    int X = 0,
    IReadOnlyList<Guid>? TargetIds = null) : ActivationAction(Player)
{
    public IReadOnlyList<Guid> TargetIds { get; } = TargetIds ?? Array.Empty<Guid>();
}
