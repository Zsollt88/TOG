using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Setup;

// The fixed numbers of the setup section in Rules.md.
public static class SetupRules
{
    public const int DeckSize = 30;

    public const int StarterFaceUpCount = 3;

    public const BuildingLevel StarterFaceUpLevel = BuildingLevel.I;

    public const int OpeningHandSize = 6;

    // How many starting buildings of each level go into the building zone (6 + 3 + 1).
    public static int StarterCountFor(BuildingLevel level)
    {
        switch (level)
        {
            case BuildingLevel.I:
                return 6;
            case BuildingLevel.II:
                return 3;
            case BuildingLevel.III:
                return 1;
            default:
                throw new ArgumentOutOfRangeException(nameof(level), level, "Unknown building level.");
        }
    }
}
