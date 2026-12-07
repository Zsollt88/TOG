using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Setup;

// D5: a card is legal for a town if it belongs to that town or is neutral.
public sealed class TownLegalitySpecification : ISpecification<CardDefinition>
{
    private readonly string _townId;

    public TownLegalitySpecification(string townId)
    {
        if (string.IsNullOrWhiteSpace(townId))
        {
            throw new ArgumentException("A town id is required.", nameof(townId));
        }

        _townId = townId;
    }

    public bool IsSatisfiedBy(CardDefinition candidate)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        if (candidate.IsNeutral)
        {
            return true;
        }

        return string.Equals(candidate.TownId, _townId, StringComparison.Ordinal);
    }
}
