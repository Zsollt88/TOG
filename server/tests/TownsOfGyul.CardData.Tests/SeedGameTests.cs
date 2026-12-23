using TownsOfGyul.CardData.Catalog;
using TownsOfGyul.CardData.Presets;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Setup;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.CardData.Tests;

// The real catalog drives the Phase 1 engine end to end.
public sealed class SeedGameTests
{
    private readonly SeedCardCatalog _catalog = CardCatalogLoader.LoadEmbedded();

    [Theory]
    [InlineData("8th")]
    [InlineData("Ice Tusk")]
    public void Preset_setups_are_legal(string townId)
    {
        PlayerSetup setup = StarterPresets.ForTown(_catalog, townId);

        Assert.True(Factory().Validate(setup, setup).IsValid);
        Assert.Equal(SetupRules.DeckSize, setup.Deck.Count);
        Assert.Equal(3, setup.StarterBuildings.Count(building => building.FaceUp));
    }

    [Fact]
    public void Unknown_town_has_no_preset()
    {
        Assert.Throws<ArgumentException>(() => StarterPresets.ForTown(_catalog, "Atlantis"));
    }

    [Fact]
    public void A_mirror_and_a_cross_town_game_both_play_a_round()
    {
        GameEngine engine = GameEngineFactory.CreateStandard(_catalog);
        GameState state = Factory().Create(StarterPresets.ForTown(_catalog, "8th"), StarterPresets.ForTown(_catalog, "Ice Tusk"), PlayerId.One, seed: 7);

        state = Apply(engine, state, new KeepHandAction(PlayerId.One));
        state = Apply(engine, state, new KeepHandAction(PlayerId.Two));
        Assert.Equal(TurnPhase.Activation, state.Phase);

        PlacedBuilding furnace = state.PlayerOne.Buildings.Buildings.First(building => building.Card.IsFaceUp);
        state = Apply(engine, state, new ActivateCardAction(PlayerId.One, furnace.Card.InstanceId));
        // The 5 starting gold plus the furnace's 1 common.
        Assert.Equal(new ResourceAmount(Gold: 5, Common: 1), state.PlayerOne.Resources);

        state = Apply(engine, state, new PassAction(PlayerId.Two));
        state = Apply(engine, state, new PassAction(PlayerId.One));
        Assert.Equal(2, state.Round);
        Assert.Equal(TurnPhase.Activation, state.Phase);
    }

    private static GameFactory Factory()
    {
        return new GameFactory(new CardInstanceFactory(), new StarterBuildingZoneValidator(), new DeckValidator());
    }

    private static GameState Apply(GameEngine engine, GameState state, GameAction action)
    {
        ActionResult result = engine.Apply(state, action);
        Assert.True(result.Accepted, result.RejectionReason);
        return result.State;
    }
}
