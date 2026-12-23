using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Costs;
using TownsOfGyul.Domain.Hooks;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Game.Costs;

// The printed building price (1.4, unchanged) passed through the CostCalculation hook.
public sealed class BuildingCostService
{
    private readonly IBuildingCostCalculator _printed;
    private readonly ModifierPipeline<CostQuery, ResourceAmount> _pipeline;

    public BuildingCostService(IBuildingCostCalculator printed, IEnumerable<IModifierSource<CostQuery, ResourceAmount>> sources)
    {
        ArgumentNullException.ThrowIfNull(printed);
        _printed = printed;
        _pipeline = new ModifierPipeline<CostQuery, ResourceAmount>(sources);
    }

    public ResourceAmount RevealCost(GameState state, PlayerId owner, PlacedBuilding building)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(building);
        ResourceAmount printed = _printed.RevealCost(state.GetPlayer(owner).Buildings, building.Level);
        CostQuery query = new CostQuery(state, owner, building.Card.InstanceId, building.Level);
        return _pipeline.Run(query, printed);
    }

    public ResourceAmount PlacementCost(BuildingLevel level)
    {
        return _printed.PlacementCost(level);
    }
}
