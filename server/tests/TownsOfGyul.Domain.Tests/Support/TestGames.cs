using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Setup;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Tests.Support;

// Builds legal games and an engine so turn-flow tests can start from a real state.
public static class TestGames
{
    public static List<StarterBuilding> StarterZone(string townId = "8th")
    {
        List<StarterBuilding> zone = new List<StarterBuilding>();
        for (int index = 0; index < 6; index++)
        {
            zone.Add(new StarterBuilding(TestDefinitions.Building("furnace", BuildingLevel.I, townId), index < 3));
        }

        for (int index = 0; index < 3; index++)
        {
            zone.Add(new StarterBuilding(TestDefinitions.Building("alloy", BuildingLevel.II, townId), false));
        }

        zone.Add(new StarterBuilding(TestDefinitions.Building("forge", BuildingLevel.III, townId), false));
        return zone;
    }

    public static PlayerSetup Setup(string townId = "8th")
    {
        List<CardDefinition> deck = Enumerable.Repeat<CardDefinition>(TestDefinitions.Person("miner", townId: townId), SetupRules.DeckSize).ToList();
        return new PlayerSetup(townId, StarterZone(townId), deck);
    }

    // Rule tests count from an empty purse, so every amount they assert is what the action gave.
    // The 5-gold house rule itself is covered in GameFactoryTests.
    public static GameFactory Factory()
    {
        return new GameFactory(new CardInstanceFactory(), new StarterBuildingZoneValidator(), new DeckValidator(), ResourceAmount.None);
    }

    public static GameFactory StandardFactory()
    {
        return new GameFactory(new CardInstanceFactory(), new StarterBuildingZoneValidator(), new DeckValidator());
    }

    // Every card the test games use, looked up by the engine.
    public static InMemoryCardCatalog Catalog()
    {
        CardDefinition[] cards = new CardDefinition[]
        {
            SliceCards.Furnace(),
            SliceCards.Alloy(),
            SliceCards.DrillingDown(),
            SliceCards.DrillHouse(),
            TestDefinitions.Building("workshop", BuildingLevel.I),
            TestDefinitions.Building("forge", BuildingLevel.III),
            TestDefinitions.Person("miner"),
            TestDefinitions.Person("chief engineer", capacityCost: 2),
            TestDefinitions.Person("hunter", restrictions: new PlayRestriction[] { new MaxCopiesInPlay(2) }),
            SliceCards.LanternFestival(),
            SliceCards.LavaSpinner(),
            SliceCards.FisherOfDeadFish(),
            SliceCards.DelayedCargo(),
            SliceCards.TradingBurrow(),
            SliceCards.Engineer(),
            SliceCards.HuntersCall(),
            SliceCards.Strike(),
            TestDefinitions.Building("chapel", BuildingLevel.I, faction: Faction.Religious),
            TestDefinitions.Person("fisher", production: Production.Single(new ResourceAmount(Common: 1))),
            TestDefinitions.Building("deep world", BuildingLevel.III, prerequisites: new[] { "chief engineer", "chief engineer" })
        };

        return new InMemoryCardCatalog(cards);
    }

    public static GameEngine Engine()
    {
        return GameEngineFactory.CreateStandard(Catalog());
    }

    public static GameState GiveResources(GameState state, PlayerId id, ResourceAmount amount)
    {
        Player player = state.GetPlayer(id);
        return state.WithPlayer(player with { Resources = player.Resources + amount });
    }

    // Puts a fresh copy of a card into a player's hand and returns its id.
    public static (GameState State, Guid CardId) PutInHand(GameState state, PlayerId id, string definitionId)
    {
        CardInstance card = new CardInstanceFactory().Create(definitionId, Zone.Hand);
        Player player = state.GetPlayer(id);
        GameState changed = state.WithPlayer(player with { Hand = player.Hand.Add(card) });
        return (changed, card.InstanceId);
    }

    // Puts a card straight into the townsfolk zone, ignoring capacity.
    public static GameState PutInTownsfolk(GameState state, PlayerId id, string definitionId, int capacityCost = 0)
    {
        CardInstance card = new CardInstanceFactory().Create(definitionId, Zone.Townsfolk) with { IsFaceUp = true };
        Player player = state.GetPlayer(id);
        TownsfolkZone townsfolk = player.Townsfolk.Add(new TownsfolkEntry(card, capacityCost), int.MaxValue);
        return state.WithPlayer(player with { Townsfolk = townsfolk });
    }

    public static GameState NewGame(int seed = 1, PlayerId startingPlayer = PlayerId.One)
    {
        return Factory().Create(Setup(), Setup(), startingPlayer, seed);
    }

    // Both players keep their hands, so round 1 is in its Activation phase.
    public static GameState InActivation(GameEngine engine, int seed = 1, PlayerId startingPlayer = PlayerId.One)
    {
        GameState state = NewGame(seed, startingPlayer);
        state = MustApply(engine, state, new KeepHandAction(PlayerId.One));
        state = MustApply(engine, state, new KeepHandAction(PlayerId.Two));
        return state;
    }

    public static GameState MustApply(GameEngine engine, GameState state, GameAction action)
    {
        ActionResult result = engine.Apply(state, action);
        Assert.True(result.Accepted, result.RejectionReason);
        return result.State;
    }
}
