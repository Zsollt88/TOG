using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Tests.Support;

// Minimal card definitions for tests; only the fields a test cares about are parameters.
public static class TestDefinitions
{
    public static BuildingDefinition Building(string id, BuildingLevel level, string? townId = "8th", Production? production = null, IReadOnlyList<EffectDefinition>? effects = null, IReadOnlyList<string>? prerequisites = null, Faction faction = Faction.Worker)
    {
        return new BuildingDefinition(
            level,
            id,
            id,
            townId,
            faction,
            production,
            prerequisites ?? Array.Empty<string>(),
            Array.Empty<PlayRestriction>(),
            string.Empty,
            effects ?? Array.Empty<EffectDefinition>());
    }

    public static PersonDefinition Person(string id, int capacityCost = 1, string? townId = "8th", CardCost? playCost = null, Faction faction = Faction.Worker, IReadOnlyList<EffectDefinition>? effects = null, IReadOnlyList<PlayRestriction>? restrictions = null, Production? production = null)
    {
        return new PersonDefinition(
            capacityCost,
            playCost ?? CardCost.None,
            id,
            id,
            townId,
            faction,
            production,
            Array.Empty<string>(),
            restrictions ?? Array.Empty<PlayRestriction>(),
            string.Empty,
            effects ?? Array.Empty<EffectDefinition>());
    }

    public static EventDefinition Event(string id, string? townId = "8th", CardCost? playCost = null, IReadOnlyList<EffectDefinition>? effects = null)
    {
        return new EventDefinition(
            playCost ?? CardCost.None,
            id,
            id,
            townId,
            null,
            null,
            Array.Empty<string>(),
            Array.Empty<PlayRestriction>(),
            string.Empty,
            effects ?? Array.Empty<EffectDefinition>());
    }
}
