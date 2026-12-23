using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Setup;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Tests.Support;

namespace TownsOfGyul.Domain.Tests.Game;

public sealed class GameFactoryTests
{
    [Fact]
    public void NewGame_StartsInSetupWithSixCardHands()
    {
        GameState state = TestGames.NewGame();

        Assert.Equal(TurnPhase.Setup, state.Phase);
        Assert.Equal(0, state.Round);
        Assert.All(state.Players, player => Assert.Equal(6, player.Hand.Count));
        Assert.All(state.Players, player => Assert.Equal(24, player.Deck.Count));
    }

    [Fact]
    public void NewGame_HasThreeFaceUpBuildings()
    {
        GameState state = TestGames.NewGame();

        Assert.All(state.Players, player => Assert.Equal(10, player.Buildings.Buildings.Count));
        Assert.All(state.Players, player => Assert.Equal(3, player.Buildings.Buildings.Count(building => building.Card.IsFaceUp)));
    }

    [Fact]
    public void NewGame_GivesBothPlayersFiveGold_ByDefault()
    {
        GameState state = TestGames.StandardFactory().Create(TestGames.Setup(), TestGames.Setup(), PlayerId.One, 1);

        Assert.Equal(new ResourceAmount(Gold: 5), SetupRules.StartingResources);
        Assert.All(state.Players, player => Assert.Equal(new ResourceAmount(Gold: 5), player.Resources));
        Assert.All(state.Players, player => Assert.Equal(0, player.VictoryPoints));
    }

    [Fact]
    public void NewGame_UsesTheGivenStartingResources()
    {
        GameState state = TestGames.Factory().Create(TestGames.Setup(), TestGames.Setup(), PlayerId.One, 1);

        Assert.All(state.Players, player => Assert.True(player.Resources.IsEmpty));
    }

    [Fact]
    public void BothPlayersMayUseTheSameTown()
    {
        GameState state = TestGames.NewGame();

        Assert.Equal(state.PlayerOne.TownId, state.PlayerTwo.TownId);
    }

    [Fact]
    public void IllegalSetup_IsRejected()
    {
        PlayerSetup legal = TestGames.Setup();
        PlayerSetup shortDeck = legal with { Deck = legal.Deck.Take(10).ToList() };

        Assert.Throws<ArgumentException>(() => TestGames.Factory().Create(legal, shortDeck, PlayerId.One, 1));
        Assert.False(TestGames.Factory().Validate(legal, shortDeck).IsValid);
    }

    [Fact]
    public void SameSeed_DealsTheSameHands()
    {
        GameState first = TestGames.NewGame(seed: 9);
        GameState second = TestGames.NewGame(seed: 9);

        Assert.Equal(first.PlayerOne.Hand.Count, second.PlayerOne.Hand.Count);
        Assert.Equal(first.PlayerOne.Deck.Cards.Select(card => card.DefinitionId), second.PlayerOne.Deck.Cards.Select(card => card.DefinitionId));
    }
}
