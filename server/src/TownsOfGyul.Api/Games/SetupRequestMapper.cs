using TownsOfGyul.Api.Contracts.Games;
using TownsOfGyul.CardData.Catalog;
using TownsOfGyul.CardData.Presets;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Setup;

namespace TownsOfGyul.Api.Games;

// Request -> PlayerSetup. Resolves card ids; town legality and zone/deck rules stay in the Domain.
public sealed class SetupRequestMapper
{
    private readonly SeedCardCatalog _catalog;

    public SetupRequestMapper(SeedCardCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _catalog = catalog;
    }

    // Null when the request can't be turned into a setup; the reasons are added to errors.
    public PlayerSetup? ToSetup(PlayerSetupRequest? request, string label, List<string> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        if (request is null || string.IsNullOrWhiteSpace(request.TownId))
        {
            errors.Add($"{label}: a town is required.");
            return null;
        }

        if (!_catalog.Towns.Contains(request.TownId))
        {
            errors.Add($"{label}: unknown town '{request.TownId}'. Known towns: {string.Join(", ", _catalog.Towns)}.");
            return null;
        }

        bool usesPreset = request.StarterBuildings is null && request.Deck is null;
        if (usesPreset)
        {
            return StarterPresets.ForTown(_catalog, request.TownId);
        }

        if (request.StarterBuildings is null || request.Deck is null)
        {
            errors.Add($"{label}: give both starterBuildings and deck, or neither to use the town preset.");
            return null;
        }

        int errorsBefore = errors.Count;
        List<StarterBuilding> zone = ResolveZone(request.StarterBuildings, label, errors);
        List<CardDefinition> deck = ResolveDeck(request.Deck, label, errors);
        if (errors.Count > errorsBefore)
        {
            return null;
        }

        return new PlayerSetup(request.TownId, zone, deck);
    }

    private List<StarterBuilding> ResolveZone(IReadOnlyList<StarterBuildingRequest> requested, string label, List<string> errors)
    {
        List<StarterBuilding> zone = new List<StarterBuilding>();
        foreach (StarterBuildingRequest entry in requested)
        {
            if (!_catalog.TryGet(entry.CardId ?? string.Empty, out CardDefinition definition))
            {
                errors.Add($"{label}: unknown card '{entry.CardId}' in starterBuildings.");
                continue;
            }

            if (definition is not BuildingDefinition building)
            {
                errors.Add($"{label}: '{definition.Name}' is not a building.");
                continue;
            }

            zone.Add(new StarterBuilding(building, entry.FaceUp));
        }

        return zone;
    }

    private List<CardDefinition> ResolveDeck(IReadOnlyList<string> requested, string label, List<string> errors)
    {
        List<CardDefinition> deck = new List<CardDefinition>();
        IEnumerable<string> unknown = requested.Where(id => !_catalog.TryGet(id ?? string.Empty, out _)).Distinct(StringComparer.Ordinal);
        foreach (string id in unknown)
        {
            errors.Add($"{label}: unknown card '{id}' in deck.");
        }

        foreach (string id in requested)
        {
            if (_catalog.TryGet(id ?? string.Empty, out CardDefinition definition))
            {
                deck.Add(definition);
            }
        }

        return deck;
    }
}
