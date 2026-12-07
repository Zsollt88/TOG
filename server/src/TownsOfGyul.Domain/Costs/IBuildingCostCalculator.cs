using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Costs;

// Building costs depend on the town, not on the card; the CostCalculation hook wraps this later.
public interface IBuildingCostCalculator
{
    // Cost to turn a face-down building of this level face-up.
    ResourceAmount RevealCost(BuildingZone buildings, BuildingLevel level);

    // Cost to add a building from hand, or to replace one, at this level.
    ResourceAmount PlacementCost(BuildingLevel level);
}
