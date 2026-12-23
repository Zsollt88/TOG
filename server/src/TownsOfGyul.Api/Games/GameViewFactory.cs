using TownsOfGyul.Api.Contracts.Games;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Api.Games;

// GameState -> GameView redaction. The only place that decides what a seat may see:
// its own hand and face-down buildings, never the other seat's, and nobody's deck order.
public static class GameViewFactory
{
    public static GameView Create(Guid gameId, GameState state, PlayerId? viewer)
    {
        ArgumentNullException.ThrowIfNull(state);
        PlayerView[] players = state.Players.Select(player => ToPlayerView(player, viewer)).ToArray();
        return new GameView(
            gameId,
            viewer,
            state.Round,
            state.Phase,
            state.StartingPlayer,
            state.ActivePlayer,
            ToOutcome(state.Outcome),
            players);
    }

    private static OutcomeView? ToOutcome(GameOutcome? outcome)
    {
        if (outcome is null)
        {
            return null;
        }

        return new OutcomeView(outcome.Winner, outcome.Reason, outcome.IsDraw);
    }

    private static PlayerView ToPlayerView(Player player, PlayerId? viewer)
    {
        bool isOwner = viewer == player.Id;
        IReadOnlyList<CardView>? hand = null;
        if (isOwner)
        {
            hand = player.Hand.Cards.Select(ToCardView).ToArray();
        }

        return new PlayerView(
            player.Id,
            player.TownId,
            ToResources(player.Resources),
            player.VictoryPoints,
            player.Deck.Count,
            player.Hand.Count,
            hand,
            player.Discard.Cards.Select(ToCardView).ToArray(),
            player.Buildings.Buildings.Select(building => ToBuildingView(building, isOwner)).ToArray(),
            player.Townsfolk.Entries.Select(entry => ToCardView(entry.Card)).ToArray(),
            player.HasPassed,
            player.MulliganUsed,
            player.IsReady);
    }

    public static ResourceView ToResources(ResourceAmount amount)
    {
        ArgumentNullException.ThrowIfNull(amount);
        return new ResourceView(amount.Gold, amount.Common, amount.Rare);
    }

    private static CardView ToCardView(CardInstance card)
    {
        bool blocked = card.Status.HasFlag(StatusFlags.Blocked);
        return new CardView(card.InstanceId, card.DefinitionId, card.IsUsed, blocked);
    }

    // A face-down building keeps its id (it can be targeted) but hides what it is from the opponent.
    private static BuildingView ToBuildingView(PlacedBuilding building, bool isOwner)
    {
        CardInstance card = building.Card;
        string? definitionId = card.DefinitionId;
        if (!card.IsFaceUp && !isOwner)
        {
            definitionId = null;
        }

        bool blocked = card.Status.HasFlag(StatusFlags.Blocked);
        return new BuildingView(card.InstanceId, definitionId, building.Level, card.IsFaceUp, card.IsUsed, blocked);
    }
}
