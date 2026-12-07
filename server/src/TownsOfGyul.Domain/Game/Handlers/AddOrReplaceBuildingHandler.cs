using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Costs;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Game.Handlers;

// Pays the flat 1 / 3 / 6 gold and places the building face-down (rules question 9).
public sealed class AddOrReplaceBuildingHandler : GameActionHandler<AddOrReplaceBuildingAction>
{
    private readonly ICardCatalog _catalog;
    private readonly IBuildingCostCalculator _costs;

    public AddOrReplaceBuildingHandler(ICardCatalog catalog, IBuildingCostCalculator costs)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(costs);
        _catalog = catalog;
        _costs = costs;
    }

    protected override string? Validate(GameState state, AddOrReplaceBuildingAction action)
    {
        string? turnProblem = TurnRules.CheckCanAct(state, action.Player);
        if (turnProblem is not null)
        {
            return turnProblem;
        }

        Player player = state.GetPlayer(action.Player);
        if (!player.Hand.Contains(action.HandCardId))
        {
            return "That card is not in your hand.";
        }

        if (_catalog.Get(player.Hand.Get(action.HandCardId).DefinitionId) is not BuildingDefinition building)
        {
            return "Only a building can be placed in the building zone.";
        }

        string? placementProblem = CheckPlacement(player.Buildings, building.Level, action.ReplacedBuildingId);
        if (placementProblem is not null)
        {
            return placementProblem;
        }

        ResourceAmount cost = _costs.PlacementCost(building.Level);
        if (!player.Resources.Covers(cost))
        {
            return "You can not pay for this building.";
        }

        return null;
    }

    protected override GameState Execute(GameState state, AddOrReplaceBuildingAction action)
    {
        Player player = state.GetPlayer(action.Player);
        CardInstance fromHand = player.Hand.Get(action.HandCardId);
        BuildingDefinition building = (BuildingDefinition)_catalog.Get(fromHand.DefinitionId);

        CardInstance placedCard = fromHand with { Zone = Zone.Building, IsFaceUp = false, IsUsed = false };
        PlacedBuilding placed = new PlacedBuilding(placedCard, building.Level);

        Player changed = player with
        {
            Hand = player.Hand.Remove(action.HandCardId),
            Resources = player.Resources - _costs.PlacementCost(building.Level)
        };

        if (action.ReplacedBuildingId is Guid replacedId)
        {
            CardInstance replaced = player.Buildings.Get(replacedId).Card;
            changed = changed with
            {
                Buildings = player.Buildings.Replace(replacedId, placed),
                Discard = player.Discard.Add(replaced)
            };
        }
        else
        {
            changed = changed with { Buildings = player.Buildings.Add(placed) };
        }

        return state.WithPlayer(changed);
    }

    private static string? CheckPlacement(BuildingZone zone, BuildingLevel level, Guid? replacedId)
    {
        if (replacedId is Guid id)
        {
            if (!zone.Contains(id))
            {
                return "The building to replace is not in your building zone.";
            }

            if (zone.Get(id).Level != level)
            {
                return "A building can only be replaced by one of the same level.";
            }

            return null;
        }

        if (!zone.CanAdd(level))
        {
            return $"Your building zone is full at level {level}.";
        }

        return null;
    }
}
