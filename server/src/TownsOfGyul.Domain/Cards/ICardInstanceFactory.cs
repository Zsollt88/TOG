namespace TownsOfGyul.Domain.Cards;

// Creates in-play copies of a catalog card.
public interface ICardInstanceFactory
{
    CardInstance Create(string definitionId, Zone zone);
}
