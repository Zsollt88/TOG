using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Game.Costs;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Game.Handlers;

// Pays the escalating reveal cost (after cost modifiers) and turns a face-down building face-up.
public sealed class RevealBuildingHandler : GameActionHandler<RevealBuildingAction>
{
    private readonly ICardCatalog _catalog;
    private readonly BuildingCostService _costs;

    public RevealBuildingHandler(ICardCatalog catalog, BuildingCostService costs)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(costs);
        _catalog = catalog;
        _costs = costs;
    }

    protected override string? Validate(GameState state, RevealBuildingAction action)
    {
        string? turnProblem = TurnRules.CheckCanAct(state, action.Player);
        if (turnProblem is not null)
        {
            return turnProblem;
        }

        Player player = state.GetPlayer(action.Player);
        if (!player.Buildings.Contains(action.BuildingId))
        {
            return "That building is not in your building zone.";
        }

        PlacedBuilding building = player.Buildings.Get(action.BuildingId);
        if (building.Card.IsFaceUp)
        {
            return "That building is already face-up.";
        }

        CardDefinition definition = _catalog.Get(building.Card.DefinitionId);
        string? missing = Prerequisites.FindMissing(definition, player, _catalog);
        if (missing is not null)
        {
            return missing;
        }

        ResourceAmount cost = _costs.RevealCost(state, action.Player, building);
        if (!player.Resources.Covers(cost))
        {
            return "You can not pay to reveal this building.";
        }

        return null;
    }

    protected override GameState Execute(GameState state, RevealBuildingAction action)
    {
        Player player = state.GetPlayer(action.Player);
        PlacedBuilding building = player.Buildings.Get(action.BuildingId);

        // The price is read before the reveal, so this building doesn't count itself.
        ResourceAmount cost = _costs.RevealCost(state, action.Player, building);
        CardInstance revealed = building.Card with { IsFaceUp = true };

        Player changed = player with
        {
            Resources = player.Resources - cost,
            Buildings = player.Buildings.WithCard(revealed)
        };

        return state.WithPlayer(changed);
    }
}
