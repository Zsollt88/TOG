using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Game.Resolution;

namespace TownsOfGyul.Domain.Game.Restrictions;

// Irritating polution and Enhanced furnace: some matching card must be on your table.
public sealed class RequiresInPlayEvaluator : IPlayRestrictionEvaluator
{
    private readonly ICardCatalog _catalog;

    public RequiresInPlayEvaluator(ICardCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _catalog = catalog;
    }

    public Type RestrictionType
    {
        get
        {
            return typeof(RequiresInPlay);
        }
    }

    public string? Check(PlayRestriction restriction, CardDefinition card, Player player)
    {
        RequiresInPlay required = (RequiresInPlay)restriction;
        if (CardCounter.Count(player, required.Filter, _catalog) > 0)
        {
            return null;
        }

        return $"'{card.Name}' needs a {Describe(required.Filter)} in play.";
    }

    // "Scientist person with capacity cost 4 or higher"
    private static string Describe(TargetFilter filter)
    {
        string text = "card";
        if (filter.Category is CardCategory category)
        {
            text = category.ToString().ToLowerInvariant();
        }

        if (filter.Faction is Faction faction)
        {
            text = $"{faction} {text}";
        }

        if (filter.NameContains is string word)
        {
            text = $"{text} with '{word}' in its name";
        }

        if (filter.MinCapacityCost is int minimum)
        {
            text = $"{text} with capacity cost {minimum} or higher";
        }

        return text;
    }
}
