using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;

namespace TownsOfGyul.Domain.Game;

// "Only if X is in play": each listed name needs its own copy among townsfolk and face-up buildings.
public static class Prerequisites
{
    // Null when met, otherwise which card is missing.
    public static string? FindMissing(CardDefinition card, Player player, ICardCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(catalog);

        Dictionary<string, int> inPlay = CountNamesInPlay(player, catalog);
        IEnumerable<IGrouping<string, string>> required = card.Prerequisites.GroupBy(name => name, StringComparer.OrdinalIgnoreCase);

        foreach (IGrouping<string, string> group in required)
        {
            int needed = group.Count();
            inPlay.TryGetValue(group.Key, out int available);
            if (available < needed)
            {
                return $"'{card.Name}' needs {needed} '{group.Key}' in play.";
            }
        }

        return null;
    }

    private static Dictionary<string, int> CountNamesInPlay(Player player, ICardCatalog catalog)
    {
        IEnumerable<CardInstance> townsfolk = player.Townsfolk.Entries.Select(entry => entry.Card);
        IEnumerable<CardInstance> faceUpBuildings = player.Buildings.Buildings
            .Where(building => building.Card.IsFaceUp)
            .Select(building => building.Card);

        Dictionary<string, int> counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (CardInstance card in townsfolk.Concat(faceUpBuildings))
        {
            string name = catalog.Get(card.DefinitionId).Name;
            counts.TryGetValue(name, out int current);
            counts[name] = current + 1;
        }

        return counts;
    }
}
