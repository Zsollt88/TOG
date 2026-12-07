using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Piles;
using TownsOfGyul.Domain.Tests.Support;

namespace TownsOfGyul.Domain.Tests.Game;

public sealed class WinConditionTests
{
    private readonly GameEngine _engine = TestGames.Engine();

    private GameState EndRound(GameState state)
    {
        state = TestGames.MustApply(_engine, state, new PassAction(PlayerId.One));
        return TestGames.MustApply(_engine, state, new PassAction(PlayerId.Two));
    }

    private GameState WithVictoryPoints(GameState state, int one, int two)
    {
        state = state.WithPlayer(state.PlayerOne with { VictoryPoints = one });
        return state.WithPlayer(state.PlayerTwo with { VictoryPoints = two });
    }

    private GameState WithDeckSize(GameState state, PlayerId id, int size)
    {
        Player player = state.GetPlayer(id);
        Deck smaller = Deck.From(player.Deck.Cards.Take(size));
        return state.WithPlayer(player with { Deck = smaller });
    }

    [Fact]
    public void FiftyVictoryPoints_WinsAtScoring()
    {
        GameState state = WithVictoryPoints(TestGames.InActivation(_engine), 50, 10);

        GameState over = EndRound(state);

        Assert.Equal(TurnPhase.GameOver, over.Phase);
        Assert.Equal(new GameOutcome(PlayerId.One, GameEndReason.VictoryPoints), over.Outcome);
    }

    [Fact]
    public void VictoryPoints_AreNotCheckedMidRound()
    {
        GameState state = WithVictoryPoints(TestGames.InActivation(_engine), 50, 10);

        GameState afterOnePass = TestGames.MustApply(_engine, state, new PassAction(PlayerId.One));

        Assert.False(afterOnePass.IsOver);
    }

    [Fact]
    public void BothOverFifty_HigherTotalWins()
    {
        GameState state = WithVictoryPoints(TestGames.InActivation(_engine), 52, 55);

        GameState over = EndRound(state);

        Assert.Equal(PlayerId.Two, over.Outcome!.Winner);
    }

    [Fact]
    public void BothOverFiftyWithEqualTotals_IsADraw()
    {
        GameState state = WithVictoryPoints(TestGames.InActivation(_engine), 51, 51);

        GameState over = EndRound(state);

        Assert.True(over.Outcome!.IsDraw);
    }

    [Fact]
    public void EmptyDeck_LosesAtTheStartOfUpkeep()
    {
        GameState state = WithDeckSize(TestGames.InActivation(_engine), PlayerId.Two, 0);

        // Still playing until the next Upkeep (rules question 4).
        Assert.False(state.IsOver);
        GameState over = EndRound(state);

        Assert.Equal(new GameOutcome(PlayerId.One, GameEndReason.DeckOut), over.Outcome);
    }

    [Fact]
    public void BothDecksEmptyAtUpkeep_IsADraw()
    {
        GameState state = TestGames.InActivation(_engine);
        state = WithDeckSize(state, PlayerId.One, 0);
        state = WithDeckSize(state, PlayerId.Two, 0);

        GameState over = EndRound(state);

        Assert.True(over.Outcome!.IsDraw);
        Assert.Equal(GameEndReason.DeckOut, over.Outcome.Reason);
    }

    [Fact]
    public void VictoryAtScoring_BeatsAnEmptyDeck()
    {
        GameState state = WithVictoryPoints(TestGames.InActivation(_engine), 50, 0);
        state = WithDeckSize(state, PlayerId.One, 0);

        GameState over = EndRound(state);

        Assert.Equal(new GameOutcome(PlayerId.One, GameEndReason.VictoryPoints), over.Outcome);
    }

    [Fact]
    public void OneCardLeft_IsDrawnAndThePlayerSurvives()
    {
        GameState state = WithDeckSize(TestGames.InActivation(_engine), PlayerId.Two, 1);

        GameState next = EndRound(state);

        Assert.False(next.IsOver);
        Assert.True(next.PlayerTwo.Deck.IsEmpty);
    }

    [Fact]
    public void ActionsAfterGameOver_AreRejected()
    {
        GameState over = EndRound(WithVictoryPoints(TestGames.InActivation(_engine), 50, 0));

        ActionResult result = _engine.Apply(over, new PassAction(over.ActivePlayer));

        Assert.False(result.Accepted);
    }
}
