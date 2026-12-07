using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Setup;

// Checks a deck: exactly 30 cards, all legal for the town; duplicates are fine (D3).
public sealed class DeckValidator
{
    public ValidationResult Validate(string townId, IReadOnlyList<CardDefinition> deck)
    {
        ArgumentNullException.ThrowIfNull(deck);
        TownLegalitySpecification legality = new TownLegalitySpecification(townId);
        List<string> errors = new List<string>();

        if (deck.Count != SetupRules.DeckSize)
        {
            errors.Add($"A deck needs {SetupRules.DeckSize} cards, found {deck.Count}.");
        }

        // One message per off-town card name, not per copy.
        IEnumerable<string> offTownNames = deck
            .Where(card => !legality.IsSatisfiedBy(card))
            .Select(card => card.Name)
            .Distinct(StringComparer.Ordinal);

        foreach (string name in offTownNames)
        {
            errors.Add($"'{name}' belongs to another town.");
        }

        return new ValidationResult(errors);
    }
}
