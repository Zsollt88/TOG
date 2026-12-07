using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Piles;
using TownsOfGyul.Domain.Randomness;
using TownsOfGyul.Domain.Tests.Support;

namespace TownsOfGyul.Domain.Tests.Piles;

public sealed class OpeningHandTests
{
    [Fact]
    public void Deal_DrawsSixCards()
    {
        OpeningHand opening = OpeningHand.Deal(TestCards.DeckOf(30));

        Assert.Equal(6, opening.Hand.Count);
        Assert.Equal(24, opening.Deck.Count);
        Assert.False(opening.MulliganUsed);
    }

    [Fact]
    public void Mulligan_KeepsHandSizeAndDeckSize()
    {
        OpeningHand opening = OpeningHand.Deal(TestCards.DeckOf(30));
        Guid[] returned = opening.Hand.Cards.Take(2).Select(card => card.InstanceId).ToArray();

        OpeningHand after = opening.Mulligan(returned, new SeededRandomSource(1));

        Assert.Equal(6, after.Hand.Count);
        Assert.Equal(24, after.Deck.Count);
        Assert.True(after.MulliganUsed);
    }

    [Fact]
    public void Mulligan_NeverRedrawsTheReturnedCards()
    {
        OpeningHand opening = OpeningHand.Deal(TestCards.DeckOf(30));
        Guid[] returned = opening.Hand.Cards.Take(3).Select(card => card.InstanceId).ToArray();

        OpeningHand after = opening.Mulligan(returned, new SeededRandomSource(1));

        foreach (Guid id in returned)
        {
            Assert.False(after.Hand.Contains(id));
            Assert.Contains(after.Deck.Cards, card => card.InstanceId == id);
        }

        // The replacements are the next three cards from the top.
        Assert.Contains(after.Hand.Cards, card => card.DefinitionId == "card-6");
        Assert.Contains(after.Hand.Cards, card => card.DefinitionId == "card-8");
    }

    [Fact]
    public void SecondMulligan_IsRejected()
    {
        OpeningHand opening = OpeningHand.Deal(TestCards.DeckOf(30));
        OpeningHand after = opening.Mulligan(Array.Empty<Guid>(), new SeededRandomSource(1));

        Assert.Throws<InvalidOperationException>(() => after.Mulligan(Array.Empty<Guid>(), new SeededRandomSource(1)));
    }

    [Fact]
    public void ReturningACardNotInHand_IsRejected()
    {
        OpeningHand opening = OpeningHand.Deal(TestCards.DeckOf(30));
        Guid[] stranger = new[] { Guid.NewGuid() };

        Assert.Throws<InvalidOperationException>(() => opening.Mulligan(stranger, new SeededRandomSource(1)));
    }

    [Fact]
    public void ReturnedCards_GoBackFaceDownIntoTheDeckZone()
    {
        OpeningHand opening = OpeningHand.Deal(TestCards.DeckOf(30));
        Guid returned = opening.Hand.Cards[0].InstanceId;

        OpeningHand after = opening.Mulligan(new[] { returned }, new SeededRandomSource(3));

        CardInstance back = after.Deck.Cards.Single(card => card.InstanceId == returned);
        Assert.Equal(Zone.Deck, back.Zone);
    }
}
