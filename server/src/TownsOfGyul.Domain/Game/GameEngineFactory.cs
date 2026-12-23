using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Costs;
using TownsOfGyul.Domain.Game.Handlers;

namespace TownsOfGyul.Domain.Game;

// Composition root for the engine: every handler wired with the printed-rule services.
public static class GameEngineFactory
{
    public static GameEngine CreateStandard(ICardCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        IBuildingCostCalculator costs = new BuildingCostCalculator();

        List<IGameActionHandler> handlers = new List<IGameActionHandler>
        {
            new KeepHandHandler(),
            new MulliganHandler(),
            new PassHandler(),
            new AddOrReplaceBuildingHandler(catalog, costs),
            new RevealBuildingHandler(catalog, costs)
        };

        return new GameEngine(handlers, new TurnFlow());
    }
}
