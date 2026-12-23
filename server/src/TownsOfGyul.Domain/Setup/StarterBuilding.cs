using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Setup;

// One building a player picked for the starting building zone, and whether it starts face-up.
public sealed record StarterBuilding(BuildingDefinition Definition, bool FaceUp)
{
    public BuildingDefinition Definition { get; } = EnsureNotNull(Definition);

    private static BuildingDefinition EnsureNotNull(BuildingDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition, nameof(Definition));
        return definition;
    }
}
