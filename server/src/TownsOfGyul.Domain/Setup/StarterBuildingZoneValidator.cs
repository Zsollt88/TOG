using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Setup;

// Checks a starting building zone: 6 / 3 / 1 per level, exactly three level I face-up, all town-legal.
public sealed class StarterBuildingZoneValidator
{
    public ValidationResult Validate(string townId, IReadOnlyList<StarterBuilding> buildings)
    {
        ArgumentNullException.ThrowIfNull(buildings);
        TownLegalitySpecification legality = new TownLegalitySpecification(townId);
        List<string> errors = new List<string>();

        foreach (BuildingLevel level in Enum.GetValues<BuildingLevel>())
        {
            int expected = SetupRules.StarterCountFor(level);
            int actual = buildings.Count(building => building.Definition.Level == level);
            if (actual != expected)
            {
                errors.Add($"The building zone needs {expected} level {level} buildings, found {actual}.");
            }
        }

        int faceUp = buildings.Count(building => building.FaceUp);
        if (faceUp != SetupRules.StarterFaceUpCount)
        {
            errors.Add($"Exactly {SetupRules.StarterFaceUpCount} buildings start face-up, found {faceUp}.");
        }

        bool faceUpAboveLevelOne = buildings.Any(building => building.FaceUp && building.Definition.Level != SetupRules.StarterFaceUpLevel);
        if (faceUpAboveLevelOne)
        {
            errors.Add("Only level I buildings may start face-up.");
        }

        foreach (StarterBuilding building in buildings)
        {
            if (!legality.IsSatisfiedBy(building.Definition))
            {
                errors.Add($"'{building.Definition.Name}' belongs to another town.");
            }
        }

        return new ValidationResult(errors);
    }
}
