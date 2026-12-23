using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Costs;

// The printed cost rules from Rules.md, with no card overrides applied.
public sealed class BuildingCostCalculator : IBuildingCostCalculator
{
    public ResourceAmount RevealCost(BuildingZone buildings, BuildingLevel level)
    {
        ArgumentNullException.ThrowIfNull(buildings);

        // Every face-up building of the same level makes the next reveal pricier.
        int faceUpAtLevel = buildings.CountFaceUpAtLevel(level);
        int steps = 1 + faceUpAtLevel;

        switch (level)
        {
            case BuildingLevel.I:
                return new ResourceAmount(Common: steps);
            case BuildingLevel.II:
                return new ResourceAmount(Gold: steps, Common: steps);
            case BuildingLevel.III:
                return new ResourceAmount(Gold: 2, Common: 2, Rare: 2);
            default:
                throw new ArgumentOutOfRangeException(nameof(level), level, "Unknown building level.");
        }
    }

    public ResourceAmount PlacementCost(BuildingLevel level)
    {
        // Flat gold price; face-up or face-down does not matter here.
        switch (level)
        {
            case BuildingLevel.I:
                return new ResourceAmount(Gold: 1);
            case BuildingLevel.II:
                return new ResourceAmount(Gold: 3);
            case BuildingLevel.III:
                return new ResourceAmount(Gold: 6);
            default:
                throw new ArgumentOutOfRangeException(nameof(level), level, "Unknown building level.");
        }
    }
}
