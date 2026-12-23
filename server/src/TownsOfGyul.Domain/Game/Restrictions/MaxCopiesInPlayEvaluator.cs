using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Game.Restrictions;

// Hunter: counts this player's copies on the table (rules question 6: a third can't be played).
public sealed class MaxCopiesInPlayEvaluator : IPlayRestrictionEvaluator
{
    public Type RestrictionType
    {
        get
        {
            return typeof(MaxCopiesInPlay);
        }
    }

    public string? Check(PlayRestriction restriction, CardDefinition card, Player player)
    {
        MaxCopiesInPlay limit = (MaxCopiesInPlay)restriction;
        int townsfolkCopies = player.Townsfolk.CountOf(card.Id);
        int buildingCopies = player.Buildings.Buildings.Count(building => building.Card.DefinitionId == card.Id);

        if (limit.AllowsPlaying(townsfolkCopies + buildingCopies))
        {
            return null;
        }

        return $"You can not have more than {limit.Limit} '{card.Name}' in play.";
    }
}
