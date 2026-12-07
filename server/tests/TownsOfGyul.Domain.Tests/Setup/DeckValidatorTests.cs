using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Setup;
using TownsOfGyul.Domain.Tests.Support;

namespace TownsOfGyul.Domain.Tests.Setup;

public sealed class DeckValidatorTests
{
    private readonly DeckValidator _validator = new DeckValidator();

    private static List<CardDefinition> DeckOf(int size, CardDefinition card)
    {
        return Enumerable.Repeat(card, size).ToList();
    }

    [Fact]
    public void ThirtyCopiesOfOneCard_IsLegal()
    {
        ValidationResult result = _validator.Validate("8th", DeckOf(30, TestDefinitions.Person("miner")));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(29)]
    [InlineData(31)]
    public void WrongDeckSize_IsRejected(int size)
    {
        ValidationResult result = _validator.Validate("8th", DeckOf(size, TestDefinitions.Person("miner")));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void OffTownCard_IsRejectedOnce()
    {
        List<CardDefinition> deck = DeckOf(28, TestDefinitions.Person("miner"));
        deck.Add(TestDefinitions.Person("snow whisperer", townId: "Ice Tusk"));
        deck.Add(TestDefinitions.Person("snow whisperer", townId: "Ice Tusk"));

        ValidationResult result = _validator.Validate("8th", deck);

        Assert.Single(result.Errors);
    }

    [Fact]
    public void NeutralCards_AreAccepted()
    {
        List<CardDefinition> deck = DeckOf(29, TestDefinitions.Person("miner"));
        deck.Add(TestDefinitions.Event("market day", townId: null));

        ValidationResult result = _validator.Validate("8th", deck);

        Assert.True(result.IsValid);
    }
}
