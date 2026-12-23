using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Zones;

// The printed rule: each face-up building gives capacity equal to its level (1 / 2 / 3).
public sealed class CapacityCalculator : ICapacityCalculator
{
    public int Calculate(BuildingZone buildings)
    {
        ArgumentNullException.ThrowIfNull(buildings);
        int capacity = 0;
        foreach (PlacedBuilding building in buildings.Buildings)
        {
            // Face-down buildings take a slot but give no capacity.
            if (building.Card.IsFaceUp)
            {
                capacity += (int)building.Level;
            }
        }

        return capacity;
    }
}
