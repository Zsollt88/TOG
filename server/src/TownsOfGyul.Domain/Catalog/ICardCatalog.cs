using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Catalog;

// Read-only lookup of every card definition and the towns they belong to (Repository).
public interface ICardCatalog
{
    // Distinct town ids; neutral cards add no town.
    IReadOnlyList<string> Towns { get; }

    IReadOnlyList<CardDefinition> All { get; }

    bool TryGet(string definitionId, out CardDefinition definition);

    CardDefinition Get(string definitionId);
}
