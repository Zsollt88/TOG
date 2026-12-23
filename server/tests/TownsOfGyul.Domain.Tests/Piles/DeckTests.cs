using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Piles;
using TownsOfGyul.Domain.Randomness;
using TownsOfGyul.Domain.Tests.Support;

namespace TownsOfGyul.Domain.Tests.Piles;

public sealed class DeckTests
{
    private static IEnumerable<string> Order(Deck deck)
    {
        return deck.Cards.Select(card => card.DefinitionId);
    }

    [Fact]
    public void SameSeed_GivesSameOrder()
    {
        Deck deck = TestCards.DeckOf(30);

        Deck first = deck.Shuffle(new SeededRandomSource(42));
        Deck second = deck.Shuffle(new SeededRandomSource(42));

        Assert.Equal(Order(first), Order(second));
    }

    [Fact]
    public void Shuffle_KeepsEveryCard()
    {
        Deck deck = TestCards.DeckOf(30);

        Deck shuffled = deck.Shuffle(new SeededRandomSource(7));

        Assert.Equal(Order(deck).OrderBy(id => id), Order(shuffled).OrderBy(id => id));
        Assert.NotEqual(Order(deck).ToList(), Order(shuffled).ToList());
    }

    [Fact]
    public void Draw_TakesTheTopCardIntoTheHandZone()
    {
        Deck deck = TestCards.DeckOf(3);

        DrawResult result = deck.Draw();

        Assert.Equal("card-0", result.Card!.DefinitionId);
        Assert.Equal(Zone.Hand, result.Card.Zone);
        Assert.Equal(2, result.Deck.Count);
    }

    [Fact]
    public void DrawFromEmptyDeck_DoesNotThrow()
    {
        DrawResult result = Deck.Empty.Draw();

        Assert.False(result.DrewCard);
        Assert.True(result.Deck.IsEmpty);
    }

    [Fact]
    public void Mill_MovesTopCardsToDiscard()
    {
        MillResult result = TestCards.DeckOf(5).Mill(2);

        Assert.Equal(3, result.Deck.Count);
        Assert.Equal(new[] { "card-0", "card-1" }, result.Milled.Select(card => card.DefinitionId));
        Assert.All(result.Milled, card => Assert.Equal(Zone.Discard, card.Zone));
    }

    [Fact]
    public void MillingMoreThanTheDeck_MillsWhatIsThere()
    {
        MillResult result = TestCards.DeckOf(2).Mill(20);

        Assert.True(result.Deck.IsEmpty);
        Assert.Equal(2, result.Milled.Count);
    }

    [Fact]
    public void MillFromEmptyDeck_DoesNotThrow()
    {
        MillResult result = Deck.Empty.Mill(3);

        Assert.Empty(result.Milled);
    }
}
