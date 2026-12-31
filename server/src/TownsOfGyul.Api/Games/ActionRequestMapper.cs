using TownsOfGyul.Api.Contracts.Games;
using TownsOfGyul.Domain.Game.Actions;

namespace TownsOfGyul.Api.Games;

// Request DTO -> Domain command; the engine does all the rule checking.
public static class ActionRequestMapper
{
    public static GameAction ToAction(ActionRequest request)
    {
        switch (request)
        {
            case KeepHandRequest keep:
                return new KeepHandAction(keep.Player);
            case MulliganRequest mulligan:
                return new MulliganAction(mulligan.Player, mulligan.ReturnedCardIds ?? Array.Empty<Guid>());
            case PassRequest pass:
                return new PassAction(pass.Player);
            case AddOrReplaceBuildingRequest add:
                return new AddOrReplaceBuildingAction(add.Player, add.HandCardId, add.ReplacedBuildingId);
            case RevealBuildingRequest reveal:
                return new RevealBuildingAction(reveal.Player, reveal.BuildingId);
            case ActivateCardRequest activate:
                return new ActivateCardAction(activate.Player, activate.CardId, activate.ChosenOption, activate.X, activate.TargetIds);
            case PlayCardRequest play:
                return new PlayCardAction(play.Player, play.HandCardId, play.X, play.TargetIds, play.ChosenOption);
            default:
                throw new ArgumentException($"Unknown action request '{request?.GetType().Name}'.", nameof(request));
        }
    }
}
