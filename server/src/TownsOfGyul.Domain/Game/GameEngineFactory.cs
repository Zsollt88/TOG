using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Costs;
using TownsOfGyul.Domain.Game.Handlers;
using TownsOfGyul.Domain.Game.Resolution;
using TownsOfGyul.Domain.Game.Restrictions;
using TownsOfGyul.Domain.Hooks;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Game;

// Composition root for the engine: every handler wired with the printed-rule services.
public static class GameEngineFactory
{
    public static GameEngine CreateStandard(ICardCatalog catalog, IEnumerable<ICustomEffect>? customEffects = null)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        IBuildingCostCalculator costs = new BuildingCostCalculator();
        ICapacityCalculator capacity = new CapacityCalculator();
        ProductionCalculator production = new ProductionCalculator(Array.Empty<IModifierSource<ProductionQuery, ResourceAmount>>());
        EffectResolver effects = CreateEffectResolver(customEffects ?? Array.Empty<ICustomEffect>());
        PlayRestrictionChecker restrictions = new PlayRestrictionChecker(new IPlayRestrictionEvaluator[] { new MaxCopiesInPlayEvaluator() });

        List<IGameActionHandler> handlers = new List<IGameActionHandler>
        {
            new KeepHandHandler(),
            new MulliganHandler(),
            new PassHandler(),
            new AddOrReplaceBuildingHandler(catalog, costs),
            new RevealBuildingHandler(catalog, costs),
            new ActivateCardHandler(catalog, production, effects),
            new PlayCardHandler(catalog, capacity, restrictions, effects)
        };

        return new GameEngine(handlers, new TurnFlow());
    }

    public static EffectResolver CreateEffectResolver(IEnumerable<ICustomEffect> customEffects)
    {
        IEffectActionHandler[] handlers = new IEffectActionHandler[]
        {
            new GainResourceHandler(),
            new GainVictoryPointsHandler(),
            new CustomEffectHandler(customEffects)
        };

        return new EffectResolver(handlers);
    }
}
