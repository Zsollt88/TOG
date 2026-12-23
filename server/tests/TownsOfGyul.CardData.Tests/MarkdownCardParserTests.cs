using TownsOfGyul.CardData.Markdown;
using TownsOfGyul.CardData.Text;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.CardData.Tests;

public sealed class MarkdownCardParserTests
{
    [Fact]
    public void Building_reads_level_faction_and_or_production()
    {
        string markdown = "##Drill house##\nLevel: II,\nFaction: Worker,\nAbility: -,\nProduce: 2 common resources + 1 gold/ 1 rare resource + 1 gold,\n";

        CardText card = Assert.Single(MarkdownCardParser.Parse(markdown, "8th", CardCategory.Building, "test"));

        Assert.Equal("drill house", card.Id);
        Assert.Equal("Drill house", card.Name);
        Assert.Equal(BuildingLevel.II, card.Level);
        Assert.Equal(Faction.Worker, card.Faction);
        Assert.Equal(string.Empty, card.AbilityText);
        Assert.Equal(new[] { new ResourceText(Gold: 1, Common: 2), new ResourceText(Gold: 1, Rare: 1) }, card.Production);
    }

    [Fact]
    public void Person_reads_capacity_cost_and_variable_x()
    {
        string markdown = "##Spy##\nCapacity cost: 2,\nGold: X,\nRare resource: 1,\nFaction: Leader,\nAbility: Look, then act,\nProduce: -,\n";

        CardText card = Assert.Single(MarkdownCardParser.Parse(markdown, "8th", CardCategory.Person, "test"));

        Assert.Equal(2, card.CapacityCost);
        Assert.Equal(new CostText(Rare: 1, Variable: ResourceKind.Gold), card.Cost);
        Assert.Equal("Look, then act", card.AbilityText);
        Assert.Null(card.Production);
    }

    [Fact]
    public void Production_decided_by_ability_is_left_to_the_effects()
    {
        string markdown = "##Furnace operator##\nCapacity cost: 1,\nFaction: Worker,\nAbility: Count them,\nProduce: X common resource,\n";

        CardText card = Assert.Single(MarkdownCardParser.Parse(markdown, "8th", CardCategory.Person, "test"));

        Assert.Null(card.Production);
    }

    [Fact]
    public void Windows_line_endings_and_several_cards_are_read()
    {
        string markdown = "##A##\r\nLevel: I,\r\nFaction: Worker,\r\n\r\n##B##\r\nLevel: III,\r\nFaction: Leader,\r\n";

        IReadOnlyList<CardText> cards = MarkdownCardParser.Parse(markdown, "8th", CardCategory.Building, "test");

        Assert.Equal(new[] { "a", "b" }, cards.Select(card => card.Id));
    }

    [Fact]
    public void Event_without_faction_is_allowed()
    {
        string markdown = "##Boom##\nGold: 2,\nAbility: Gain 3 rare resources.,\n";

        CardText card = Assert.Single(MarkdownCardParser.Parse(markdown, null, CardCategory.Event, "test"));

        Assert.Null(card.Faction);
        Assert.Null(card.TownId);
        Assert.Equal("Gain 3 rare resources.", card.AbilityText);
    }

    [Theory]
    [InlineData("##A##\nLevel: I,\nGold cost: 1,\n", "unknown field")]
    [InlineData("##A##\nLevel: I,\nGold: 1,\n", "can't print a cost")]
    [InlineData("##A##\nLevel: IV,\n", "unknown level")]
    [InlineData("##A##\nFaction: Worker,\n", "missing 'Level'")]
    [InlineData("##A##\nLevel: I,\nFaction: Scientiest,\n", "unknown faction")]
    [InlineData("##A##\nLevel: I,\nProduce: 1 diamond,\n", "can't be read")]
    [InlineData("##A##\nLevel: I,\nLevel: II,\n", "repeats")]
    [InlineData("Level: I,\n", "before the first card header")]
    [InlineData("##A##\nLevel: I,\njust some words\n", "without 'Field:'")]
    public void Building_drift_is_rejected(string markdown, string expectedMessage)
    {
        CardParseException error = Assert.Throws<CardParseException>(() => MarkdownCardParser.Parse(markdown, "8th", CardCategory.Building, "test"));

        Assert.Contains(expectedMessage, error.Message);
    }

    [Theory]
    [InlineData("##A##\nFaction: Worker,\n", "missing 'Capacity cost'")]
    [InlineData("##A##\nCapacity cost: one,\n", "capacity cost")]
    [InlineData("##A##\nCapacity cost: 1,\nGold: X,\nRare resource: X,\n", "more than one X")]
    [InlineData("##A##\nCapacity cost: 1,\nGold: -1,\n", "unreadable 'Gold'")]
    public void Person_drift_is_rejected(string markdown, string expectedMessage)
    {
        CardParseException error = Assert.Throws<CardParseException>(() => MarkdownCardParser.Parse(markdown, "8th", CardCategory.Person, "test"));

        Assert.Contains(expectedMessage, error.Message);
    }

    [Fact]
    public void Ids_are_lower_case_names()
    {
        Assert.Equal("hunter's lodge", CardIds.FromName(" Hunter's lodge "));
    }
}
