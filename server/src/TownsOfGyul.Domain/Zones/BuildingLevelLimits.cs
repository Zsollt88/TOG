using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Zones;

// How many buildings of each level fit in a building zone (Rules.md: 9 / 3 / 1).
public static class BuildingLevelLimits
{
    public static int For(BuildingLevel level)
    {
        switch (level)
        {
            case BuildingLevel.I:
                return 9;
            case BuildingLevel.II:
                return 3;
            case BuildingLevel.III:
                return 1;
            default:
                throw new ArgumentOutOfRangeException(nameof(level), level, "Unknown building level.");
        }
    }
}
