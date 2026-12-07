using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Tests.Support;

namespace TownsOfGyul.Domain.Tests.Catalog;

public sealed class InMemoryCardCatalogTests
{
    [Fact]
    public void Towns_AreDistinctAndExcludeNeutral()
    {
        InMemoryCardCatalog catalog = new InMemoryCardCatalog(new CardDefinition[]
        {
            TestDefinitions.Building("furnace", BuildingLevel.I, "8th"),
            TestDefinitions.Person("miner", townId: "8th"),
            TestDefinitions.Person("hunter", townId: "Ice Tusk"),
            TestDefinitions.Event("market day", townId: null),
        });

        Assert.Equal(new[] { "8th", "Ice Tusk" }, catalog.Towns);
    }

    [Fact]
    public void DuplicateId_Throws()
    {
        CardDefinition[] cards = new CardDefinition[]
        {
            TestDefinitions.Person("miner"),
            TestDefinitions.Person("miner"),
        };

        Assert.Throws<ArgumentException>(() => new InMemoryCardCatalog(cards));
    }

    [Fact]
    public void Get_UnknownId_Throws()
    {
        InMemoryCardCatalog catalog = new InMemoryCardCatalog(Array.Empty<CardDefinition>());

        Assert.Throws<KeyNotFoundException>(() => catalog.Get("nope"));
        Assert.False(catalog.TryGet("nope", out _));
    }
}
