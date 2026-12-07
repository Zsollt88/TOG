using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Game.Restrictions;

// Checks one kind of PlayRestriction against the player's table.
public interface IPlayRestrictionEvaluator
{
    Type RestrictionType { get; }

    // Null when the card may be played, otherwise why not.
    string? Check(PlayRestriction restriction, CardDefinition card, Player player);
}
