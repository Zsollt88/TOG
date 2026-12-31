using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game.Actions;

namespace TownsOfGyul.Domain.Game.Options;

// One thing a seat could do now, and whether the engine would accept it.
// Probe is the action the engine dry-ran: X = 0, option 0, the first legal targets.
// Cost is the fixed part; X (if any) is paid on top in XResource, up to MaxX.
public sealed record ActionOption(
    ActionKind Kind,
    Guid? CardId,
    Guid? ReplacedBuildingId,
    ResourceAmount Cost,
    ResourceKind? XResource,
    int MaxX,
    int ProductionOptionCount,
    TargetChoice? Targets,
    GameAction Probe,
    bool IsAvailable = false,
    string? Reason = null)
{
    // The resources the player may name (ChosenOption is the index); empty when there is no such choice.
    public IReadOnlyList<ResourceKind> ResourceChoices { get; init; } = Array.Empty<ResourceKind>();
}
