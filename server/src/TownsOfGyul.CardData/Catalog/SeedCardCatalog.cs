using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;

namespace TownsOfGyul.CardData.Catalog;

// The catalog built from the seed files; also knows which abilities are still pending (Decorator).
public sealed class SeedCardCatalog : ICardCatalog
{
    private readonly InMemoryCardCatalog _inner;
    private readonly HashSet<string> _pending;

    public SeedCardCatalog(IEnumerable<CardDefinition> definitions, IEnumerable<string> pendingIds)
    {
        ArgumentNullException.ThrowIfNull(pendingIds);
        _inner = new InMemoryCardCatalog(definitions);
        _pending = pendingIds.ToHashSet(StringComparer.Ordinal);
    }

    public IReadOnlyList<string> Towns
    {
        get
        {
            return _inner.Towns;
        }
    }

    public IReadOnlyList<CardDefinition> All
    {
        get
        {
            return _inner.All;
        }
    }

    public bool TryGet(string definitionId, out CardDefinition definition)
    {
        return _inner.TryGet(definitionId, out definition);
    }

    public CardDefinition Get(string definitionId)
    {
        return _inner.Get(definitionId);
    }

    // True when the card's printed ability is not wired up yet, so the UI can say so.
    public bool IsPending(string definitionId)
    {
        return _pending.Contains(definitionId);
    }
}
