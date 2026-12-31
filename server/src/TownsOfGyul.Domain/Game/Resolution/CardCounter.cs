using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// "For each ...": how many of a player's cards on the table fit a filter.
public static class CardCounter
{
    public static int Count(Player player, TargetFilter filter, ICardCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentNullException.ThrowIfNull(catalog);
        return player.Buildings.Buildings
            .Select(building => building.Card)
            .Concat(player.Townsfolk.Entries.Select(entry => entry.Card))
            .Count(card => TargetFilterMatcher.Matches(filter, card, catalog.Get(card.DefinitionId)));
    }
}
