using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Piles;

namespace TownsOfGyul.Domain.Game.Handlers;

// Reuses OpeningHand so the mulligan rule lives in one place.
public sealed class MulliganHandler : GameActionHandler<MulliganAction>
{
    protected override string? Validate(GameState state, MulliganAction action)
    {
        string? setupProblem = TurnRules.CheckSetup(state, action.Player);
        if (setupProblem is not null)
        {
            return setupProblem;
        }

        Player player = state.GetPlayer(action.Player);
        if (player.MulliganUsed)
        {
            return "The mulligan can be used only once per game.";
        }

        if (action.ReturnedCardIds.Distinct().Count() != action.ReturnedCardIds.Count)
        {
            return "A card can be returned only once.";
        }

        bool allInHand = action.ReturnedCardIds.All(id => player.Hand.Contains(id));
        if (!allInHand)
        {
            return "Only cards in your hand can be returned.";
        }

        return null;
    }

    protected override GameState Execute(GameState state, MulliganAction action)
    {
        Player player = state.GetPlayer(action.Player);
        OpeningHand before = new OpeningHand(player.Deck, player.Hand, player.MulliganUsed);
        OpeningHand after = before.Mulligan(action.ReturnedCardIds, state.CreateRandom());

        // The mulligan can't be repeated, so the player is done with setup.
        Player changed = player with
        {
            Deck = after.Deck,
            Hand = after.Hand,
            MulliganUsed = true,
            IsReady = true
        };

        return state.WithPlayer(changed);
    }
}
