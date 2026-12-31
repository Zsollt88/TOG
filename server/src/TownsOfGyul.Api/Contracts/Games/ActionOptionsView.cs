using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Options;

namespace TownsOfGyul.Api.Contracts.Games;

// GET /api/games/{id}/options?seat=: what that seat could do now, already dry-run by the engine.
public sealed record ActionOptionsView(Guid GameId, PlayerId Seat, IReadOnlyList<ActionOptionView> Options);

// cardId is the hand card (Place, Play), the card in play (Activate) or the building (Reveal).
// cost is the fixed part; X is paid on top in xResource, from 0 up to maxX.
// productionOptionCount above 1 means the player picks one option (chosenOption).
// resourceChoices is non-empty when the player names one resource (chosenOption is its index).
// reason is the engine's own refusal when available is false.
public sealed record ActionOptionView(
    ActionKind Kind,
    Guid? CardId,
    Guid? ReplacedBuildingId,
    ResourceView Cost,
    ResourceKind? XResource,
    int MaxX,
    int ProductionOptionCount,
    IReadOnlyList<ResourceKind> ResourceChoices,
    TargetChoiceView? Targets,
    bool Available,
    string? Reason);

// countKind Exactly: pick exactly count cards; EqualsX: pick as many as the chosen X; UpTo: 0 to count.
public sealed record TargetChoiceView(TargetCountKind CountKind, int Count, EffectRecipient Owner, IReadOnlyList<Guid> LegalTargetIds);
