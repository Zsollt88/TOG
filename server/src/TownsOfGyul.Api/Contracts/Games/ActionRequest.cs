using System.Text.Json.Serialization;
using TownsOfGyul.Domain.Game;

namespace TownsOfGyul.Api.Contracts.Games;

// Body of POST /api/games/{id}/actions; "type" names the action. One subtype per Domain action.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(KeepHandRequest), "KeepHand")]
[JsonDerivedType(typeof(MulliganRequest), "Mulligan")]
[JsonDerivedType(typeof(PassRequest), "Pass")]
[JsonDerivedType(typeof(AddOrReplaceBuildingRequest), "AddOrReplaceBuilding")]
[JsonDerivedType(typeof(RevealBuildingRequest), "RevealBuilding")]
[JsonDerivedType(typeof(ActivateCardRequest), "ActivateCard")]
[JsonDerivedType(typeof(PlayCardRequest), "PlayCard")]
public abstract record ActionRequest(PlayerId Player);

public sealed record KeepHandRequest(PlayerId Player) : ActionRequest(Player);

public sealed record MulliganRequest(PlayerId Player, IReadOnlyList<Guid> ReturnedCardIds) : ActionRequest(Player);

public sealed record PassRequest(PlayerId Player) : ActionRequest(Player);

public sealed record AddOrReplaceBuildingRequest(PlayerId Player, Guid HandCardId, Guid? ReplacedBuildingId = null) : ActionRequest(Player);

public sealed record RevealBuildingRequest(PlayerId Player, Guid BuildingId) : ActionRequest(Player);

public sealed record ActivateCardRequest(
    PlayerId Player,
    Guid CardId,
    int ChosenOption = 0,
    int X = 0,
    IReadOnlyList<Guid>? TargetIds = null) : ActionRequest(Player);

public sealed record PlayCardRequest(
    PlayerId Player,
    Guid HandCardId,
    int X = 0,
    IReadOnlyList<Guid>? TargetIds = null,
    int ChosenOption = 0) : ActionRequest(Player);
