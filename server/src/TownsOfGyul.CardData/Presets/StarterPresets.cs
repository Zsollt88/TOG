using TownsOfGyul.CardData.Catalog;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Setup;

namespace TownsOfGyul.CardData.Presets;

// A ready-made legal setup for a town, so a game can start without building a deck by hand.
// Cards whose abilities are already authored are preferred over pending ones.
public static class StarterPresets
{
    public static PlayerSetup ForTown(SeedCardCatalog catalog, string townId)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        if (!catalog.Towns.Contains(townId))
        {
            throw new ArgumentException($"Unknown town '{townId}'.", nameof(townId));
        }

        List<CardDefinition> townCards = AuthoredFirst(catalog, townId);
        return new PlayerSetup(townId, StarterZone(townCards), Deck(townCards));
    }

    private static List<CardDefinition> AuthoredFirst(SeedCardCatalog catalog, string townId)
    {
        IEnumerable<CardDefinition> legal = catalog.All.Where(card => card.TownId == townId || card.IsNeutral);
        return legal.OrderBy(card => catalog.IsPending(card.Id)).ToList();
    }

    // 6 level I (the first three face-up), 3 level II, 1 level III, cycling when a level has few cards.
    private static IReadOnlyList<StarterBuilding> StarterZone(List<CardDefinition> townCards)
    {
        List<StarterBuilding> zone = new List<StarterBuilding>();
        foreach (BuildingLevel level in Enum.GetValues<BuildingLevel>())
        {
            BuildingDefinition[] candidates = townCards.OfType<BuildingDefinition>().Where(card => card.Level == level).ToArray();
            int needed = SetupRules.StarterCountFor(level);
            if (candidates.Length == 0)
            {
                throw new InvalidOperationException($"The town has no level {level} building.");
            }

            for (int index = 0; index < needed; index++)
            {
                bool faceUp = level == SetupRules.StarterFaceUpLevel && index < SetupRules.StarterFaceUpCount;
                zone.Add(new StarterBuilding(candidates[index % candidates.Length], faceUp));
            }
        }

        return zone;
    }

    // 30 cards cycling through the authored cards; pending ones only fill in if nothing else exists.
    private static IReadOnlyList<CardDefinition> Deck(List<CardDefinition> townCards)
    {
        List<CardDefinition> pool = townCards.Where(card => card.Effects.Count > 0 || card.RawAbilityText.Length == 0).ToList();
        if (pool.Count == 0)
        {
            pool = townCards;
        }

        List<CardDefinition> deck = new List<CardDefinition>();
        for (int index = 0; index < SetupRules.DeckSize; index++)
        {
            deck.Add(pool[index % pool.Count]);
        }

        return deck;
    }
}
