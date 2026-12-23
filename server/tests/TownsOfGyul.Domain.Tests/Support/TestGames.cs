using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Handlers;
using TownsOfGyul.Domain.Setup;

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

    public static GameFactory Factory()
    {
        return new GameFactory(new CardInstanceFactory(), new StarterBuildingZoneValidator(), new DeckValidator());
    }

    public static GameEngine Engine(params IGameActionHandler[] extraHandlers)
    {
        List<IGameActionHandler> handlers = new List<IGameActionHandler>
        {
            new PassHandler(),
            new KeepHandHandler(),
            new MulliganHandler()
        };
        handlers.AddRange(extraHandlers);
        return new GameEngine(handlers, new TurnFlow());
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
