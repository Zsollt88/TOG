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
        ProductionCalculator production = CreateProductionCalculator(catalog);
        EffectResolver effects = CreateEffectResolver(catalog, customEffects ?? Array.Empty<ICustomEffect>());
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

        return new GameEngine(handlers, new TurnFlow(catalog, effects));
    }

    // Production hook sources: continuous effects in play, then timed effects.
    public static ProductionCalculator CreateProductionCalculator(ICardCatalog catalog)
    {
        IModifierSource<ProductionQuery, ResourceAmount>[] sources = new IModifierSource<ProductionQuery, ResourceAmount>[]
        {
            new ContinuousProductionSource(catalog),
            new TimedProductionSource()
        };

        return new ProductionCalculator(sources);
    }

    // Scoring hook sources: the Blocked rule (rules question 3).
    public static ScoringCalculator CreateScoringCalculator()
    {
        IModifierSource<ScoringQuery, int>[] sources = new IModifierSource<ScoringQuery, int>[]
        {
            new BlockedSourceScoresNothing()
        };

        return new ScoringCalculator(sources);
    }

    public static EffectResolver CreateEffectResolver(ICardCatalog catalog, IEnumerable<ICustomEffect> customEffects)
    {
        ScoringCalculator scoring = CreateScoringCalculator();
        IEffectActionHandler[] handlers = new IEffectActionHandler[]
        {
            new GainResourceHandler(),
            new GainVictoryPointsHandler(scoring),
            new GainVictoryPointsPerCardHandler(catalog, scoring),
            new ModifyProductionHandler(),
            new SetStatusHandler(),
            new CustomEffectHandler(customEffects)
        };

        return new EffectResolver(handlers);
    }
}
