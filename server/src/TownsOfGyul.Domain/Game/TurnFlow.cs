using System.Collections.Immutable;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Game.Resolution;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Piles;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Game;

// Moves the game between phases (D2): alternate single actions, skip passed players,
// and once both passed run Scoring, check for a winner, then start the next round.
public sealed class TurnFlow
{
    private readonly ICardCatalog _catalog;
    private readonly EffectResolver _effects;
    private readonly TimedScoring _timedScoring;

    public TurnFlow(ICardCatalog catalog, EffectResolver effects, TimedScoring timedScoring)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(effects);
        _catalog = catalog;
        ArgumentNullException.ThrowIfNull(timedScoring);
        _effects = effects;
        _timedScoring = timedScoring;
    }

    // Called after every accepted action.
    public GameState Advance(GameState state, GameAction action)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(action);

        if (action is SetupAction)
        {
            return StartFirstRoundWhenReady(state);
        }

        if (action is ActivationAction)
        {
            return PassTurn(state, action.Player);
        }

        return state;
    }

    private GameState StartFirstRoundWhenReady(GameState state)
    {
        bool bothReady = state.PlayerOne.IsReady && state.PlayerTwo.IsReady;
        if (!bothReady)
        {
            return state;
        }

        return StartRound(state);
    }

    private GameState PassTurn(GameState state, PlayerId actor)
    {
        PlayerId opponent = actor.Opponent();

        // The opponent gets the next action unless they already passed.
        if (!state.GetPlayer(opponent).HasPassed)
        {
            return state with { ActivePlayer = opponent };
        }

        // The opponent is out, so the actor keeps acting until they pass too.
        if (!state.GetPlayer(actor).HasPassed)
        {
            return state with { ActivePlayer = actor };
        }

        return EndRound(state);
    }

    private GameState EndRound(GameState state)
    {
        GameState scoring = state with { Phase = TurnPhase.Scoring };
        GameState scored = Score(scoring);

        GameOutcome? outcome = WinConditions.CheckVictoryPoints(scored);
        if (outcome is not null)
        {
            return scored with { Phase = TurnPhase.GameOver, Outcome = outcome };
        }

        return StartRound(scored);
    }

    // Runs every OnScoring effect in play and this round's VP bonuses, starting player first.
    private GameState Score(GameState state)
    {
        GameState current = state;
        PlayerId[] order = new[] { state.StartingPlayer, state.StartingPlayer.Opponent() };

        foreach (PlayerId id in order)
        {
            // A snapshot, so cards changed by scoring effects are not scored twice.
            CardInstance[] sources = current.GetPlayer(id).ActiveCardsInPlay().ToArray();
            foreach (CardInstance source in sources)
            {
                CardDefinition definition = _catalog.Get(source.DefinitionId);
                current = _effects.Resolve(current, id, source.InstanceId, definition, EffectTrigger.OnScoring, 0, Array.Empty<Guid>());
            }

            current = _timedScoring.Score(current, id);
        }

        return current;
    }

    private GameState StartRound(GameState state)
    {
        int round = state.Round + 1;

        // Timed effects whose last round has passed are dropped.
        ImmutableList<ActiveEffect> stillRunning = state.ActiveEffects.RemoveAll(active => active.LastRound < round);
        GameState upkeep = state with { Phase = TurnPhase.Upkeep, Round = round, ActiveEffects = stillRunning };

        // Rules question 4: deck-out is judged here, before the Upkeep draw.
        GameOutcome? outcome = WinConditions.CheckDeckOut(upkeep);
        if (outcome is not null)
        {
            return upkeep with { Phase = TurnPhase.GameOver, Outcome = outcome };
        }

        foreach (PlayerId id in Enum.GetValues<PlayerId>())
        {
            Player refreshed = RunUpkeep(upkeep.GetPlayer(id));
            upkeep = upkeep.WithPlayer(refreshed);
        }

        return upkeep with { Phase = TurnPhase.Activation, ActivePlayer = upkeep.StartingPlayer };
    }

    // Untap every card, clear temporary status (rules question 3), draw one card.
    private static Player RunUpkeep(Player player)
    {
        BuildingZone buildings = player.Buildings.MapCards(Refresh);
        TownsfolkZone townsfolk = player.Townsfolk.MapCards(Refresh);

        DrawResult draw = player.Deck.Draw();
        Hand hand = player.Hand;
        if (draw.Card is not null)
        {
            hand = hand.Add(draw.Card);
        }

        return player with
        {
            Buildings = buildings,
            Townsfolk = townsfolk,
            Deck = draw.Deck,
            Hand = hand,
            HasPassed = false
        };
    }

    private static CardInstance Refresh(CardInstance card)
    {
        return card with { IsUsed = false, Status = StatusFlags.None };
    }
}
