using System.Text.Json;
using TownsOfGyul.CardData.Catalog;
using TownsOfGyul.CardData.Json;
using TownsOfGyul.CardData.Markdown;
using TownsOfGyul.CardData.Rules;
using TownsOfGyul.CardData.Text;
using TownsOfGyul.CardData.Tests.Support;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.CardData.Tests;

// The shipped seed: loads, is complete, and matches the Markdown it was generated from.
public sealed class CatalogIntegrityTests
{
    [Fact]
    public void Shipped_seed_loads_every_card_of_both_towns()
    {
        SeedCardCatalog catalog = CardCatalogLoader.LoadEmbedded();

        Assert.Equal(45, catalog.All.Count);
        Assert.Equal(new[] { "8th", "Ice Tusk" }, catalog.Towns);
        Assert.Equal(22, catalog.All.Count(card => card.TownId == "8th"));
        Assert.Equal(23, catalog.All.Count(card => card.TownId == "Ice Tusk"));
    }

    [Fact]
    public void Every_printed_card_has_a_rules_entry_and_every_entry_a_card()
    {
        string textJson = CardCatalogLoader.ReadResource(CardCatalogLoader.TextResource);
        string rulesJson = CardCatalogLoader.ReadResource(CardCatalogLoader.RulesResource);
        List<CardText> texts = JsonSerializer.Deserialize<List<CardText>>(textJson, SeedJson.Options)!;
        Dictionary<string, CardRules> rules = JsonSerializer.Deserialize<Dictionary<string, CardRules>>(rulesJson, SeedJson.Options)!;

        IEnumerable<string> printed = texts.Select(text => text.Id).OrderBy(id => id, StringComparer.Ordinal);
        IEnumerable<string> authored = rules.Keys.OrderBy(id => id, StringComparer.Ordinal);
        Assert.Equal(printed, authored);
    }

    // Fails when someone edits Cards/ and forgets to run the converter.
    [Fact]
    public void Committed_card_text_matches_the_markdown()
    {
        IReadOnlyList<CardText> fromMarkdown = CardFolderReader.ReadAll(RepoPaths.Cards());
        string expected = CardTextSerializer.Serialize(fromMarkdown);
        string committed = CardCatalogLoader.ReadResource(CardCatalogLoader.TextResource).Replace("\r\n", "\n");

        Assert.True(expected == committed, "cards.text.json is stale: run `dotnet run --project server/tools/TownsOfGyul.CardConverter`.");
    }

    [Fact]
    public void Each_town_has_the_level_one_building_a_legal_starting_zone_needs()
    {
        SeedCardCatalog catalog = CardCatalogLoader.LoadEmbedded();

        foreach (string town in catalog.Towns)
        {
            IEnumerable<BuildingDefinition> buildings = catalog.All.OfType<BuildingDefinition>().Where(card => card.TownId == town);
            Assert.Contains(buildings, building => building.Level == BuildingLevel.I);
            Assert.Contains(buildings, building => building.Level == BuildingLevel.II);
            Assert.Contains(buildings, building => building.Level == BuildingLevel.III);
        }
    }

    [Fact]
    public void Cards_with_printed_ability_are_authored_or_marked_pending()
    {
        SeedCardCatalog catalog = CardCatalogLoader.LoadEmbedded();

        IEnumerable<CardDefinition> silent = catalog.All.Where(card => card.RawAbilityText.Length > 0 && card.Effects.Count == 0);
        Assert.All(silent, card => Assert.True(catalog.IsPending(card.Id), $"'{card.Id}' is silently unauthored."));
    }

    [Fact]
    public void Expressible_prerequisites_and_restrictions_are_wired_even_while_pending()
    {
        SeedCardCatalog catalog = CardCatalogLoader.LoadEmbedded();

        Assert.Equal(new[] { "Chief Engineer", "Chief Engineer" }, catalog.Get("enterance of the deep world").Prerequisites);
        Assert.Equal(new[] { "Father of the Machine City" }, catalog.Get("voice of the father").Prerequisites);
        Assert.Equal(new[] { "Fisher of dead fish" }, catalog.Get("chapel of the ice").Prerequisites);
        Assert.Equal(new PlayRestriction[] { new MaxCopiesInPlay(2) }, catalog.Get("hunter").Restrictions);
    }
}
