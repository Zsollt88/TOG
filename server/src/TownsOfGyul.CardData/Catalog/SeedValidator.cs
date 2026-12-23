using TownsOfGyul.CardData.Rules;
using TownsOfGyul.CardData.Text;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.CardData.Catalog;

// Cross-checks the two seed files and builds the definitions, collecting every problem it finds.
public sealed class SeedValidator
{
    private readonly List<string> _errors = new List<string>();

    public IReadOnlyList<string> Errors
    {
        get
        {
            return _errors;
        }
    }

    public IReadOnlyList<CardDefinition> BuildDefinitions(IReadOnlyList<CardText> texts, IReadOnlyDictionary<string, CardRules> rules)
    {
        ArgumentNullException.ThrowIfNull(texts);
        ArgumentNullException.ThrowIfNull(rules);
        CheckDuplicateIds(texts);
        CheckOrphanRules(texts, rules);

        List<CardDefinition> definitions = new List<CardDefinition>();
        foreach (CardText text in texts)
        {
            if (!rules.TryGetValue(text.Id, out CardRules? cardRules))
            {
                _errors.Add($"'{text.Id}' has no entry in cards.effects.json.");
                continue;
            }

            CheckAuthoringState(text, cardRules);
            CardDefinition? definition = TryBuild(text, cardRules);
            if (definition is not null)
            {
                definitions.Add(definition);
            }
        }

        CheckReferences(definitions);
        return definitions;
    }

    private void CheckDuplicateIds(IReadOnlyList<CardText> texts)
    {
        IEnumerable<string> duplicates = texts
            .GroupBy(text => text.Id, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);
        foreach (string id in duplicates)
        {
            _errors.Add($"'{id}' is printed more than once.");
        }
    }

    private void CheckOrphanRules(IReadOnlyList<CardText> texts, IReadOnlyDictionary<string, CardRules> rules)
    {
        HashSet<string> printed = texts.Select(text => text.Id).ToHashSet(StringComparer.Ordinal);
        foreach (string id in rules.Keys.Where(id => !printed.Contains(id)))
        {
            _errors.Add($"cards.effects.json has '{id}', but no card in Cards/ has that id.");
        }
    }

    // A printed ability must either be authored or be honestly marked as pending.
    private void CheckAuthoringState(CardText text, CardRules rules)
    {
        bool hasAbility = text.AbilityText.Length > 0;
        if (hasAbility && rules.Effects.Count == 0 && !rules.Pending)
        {
            _errors.Add($"'{text.Id}' has ability text but no effects; author them or mark it pending.");
        }

        if (!hasAbility && rules.Pending)
        {
            _errors.Add($"'{text.Id}' is marked pending but prints no ability.");
        }
    }

    private CardDefinition? TryBuild(CardText text, CardRules rules)
    {
        try
        {
            return CardDefinitionBuilder.Build(text, rules);
        }
        catch (ArgumentException exception)
        {
            _errors.Add($"'{text.Id}' can't be built: {exception.Message}");
            return null;
        }
    }

    // Prerequisites name cards; filters name card ids. Both must exist.
    private void CheckReferences(IReadOnlyList<CardDefinition> definitions)
    {
        HashSet<string> names = definitions.Select(definition => definition.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        HashSet<string> ids = definitions.Select(definition => definition.Id).ToHashSet(StringComparer.Ordinal);
        foreach (CardDefinition definition in definitions)
        {
            foreach (string prerequisite in definition.Prerequisites.Where(name => !names.Contains(name)))
            {
                _errors.Add($"'{definition.Id}' requires '{prerequisite}', which is not a card.");
            }

            foreach (string referenced in FilterReferences.DefinitionIds(definition).Where(id => !ids.Contains(id)))
            {
                _errors.Add($"'{definition.Id}' targets card id '{referenced}', which does not exist.");
            }
        }
    }
}
