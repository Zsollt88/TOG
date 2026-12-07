using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Catalog;

// A catalog built from a list of definitions; the JSON loader and tests both feed it.
public sealed class InMemoryCardCatalog : ICardCatalog
{
    private readonly Dictionary<string, CardDefinition> _byId;
    private readonly CardDefinition[] _all;
    private readonly string[] _towns;

    public InMemoryCardCatalog(IEnumerable<CardDefinition> definitions)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        _all = definitions.ToArray();
        _byId = new Dictionary<string, CardDefinition>(StringComparer.Ordinal);

        foreach (CardDefinition definition in _all)
        {
            if (!_byId.TryAdd(definition.Id, definition))
            {
                throw new ArgumentException($"Duplicate card id '{definition.Id}'.", nameof(definitions));
            }
        }

        _towns = CollectTowns(_all);
    }

    public IReadOnlyList<string> Towns
    {
        get
        {
            return _towns;
        }
    }

    public IReadOnlyList<CardDefinition> All
    {
        get
        {
            return _all;
        }
    }

    public bool TryGet(string definitionId, out CardDefinition definition)
    {
        bool found = _byId.TryGetValue(definitionId, out CardDefinition? match);
        definition = match!;
        return found;
    }

    public CardDefinition Get(string definitionId)
    {
        if (!TryGet(definitionId, out CardDefinition definition))
        {
            throw new KeyNotFoundException($"No card with id '{definitionId}'.");
        }

        return definition;
    }

    private static string[] CollectTowns(IEnumerable<CardDefinition> definitions)
    {
        IEnumerable<string> townIds = definitions
            .Where(definition => definition.TownId is not null)
            .Select(definition => definition.TownId!);

        return townIds.Distinct(StringComparer.Ordinal).OrderBy(town => town, StringComparer.Ordinal).ToArray();
    }
}
