using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Costs;
using TownsOfGyul.Domain.Game.Costs;
using TownsOfGyul.Domain.Game.Handlers;
using TownsOfGyul.Domain.Game.Options;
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
        BuildingCostService hookedCosts = CreateBuildingCostService(costs);
        ICapacityCalculator capacity = new CapacityCalculator();
        ProductionCalculator production = CreateProductionCalculator(catalog);
        EffectResolver effects = CreateEffectResolver(catalog, production, customEffects ?? Array.Empty<ICustomEffect>());
        PlayRestrictionChecker restrictions = new PlayRestrictionChecker(new IPlayRestrictionEvaluator[]
        {
            new MaxCopiesInPlayEvaluator(),
            new RequiresInPlayEvaluator(catalog)
        });

        List<IGameActionHandler> handlers = new List<IGameActionHandler>
        {
            new KeepHandHandler(),
            new MulliganHandler(),
            new PassHandler(),
            new AddOrReplaceBuildingHandler(catalog, costs),
            new RevealBuildingHandler(catalog, hookedCosts),
            new ActivateCardHandler(catalog, production, effects),
            new PlayCardHandler(catalog, capacity, restrictions, effects)
        };

        TimedScoring timedScoring = new TimedScoring(effects.Targets, CreateScoringCalculator());
        return new GameEngine(handlers, new TurnFlow(catalog, effects, timedScoring));
    }

    // What a seat could do now, dry-run through the given engine (UI hints, Phase 6 AI).
    public static ActionOptionsQuery CreateOptionsQuery(ICardCatalog catalog, GameEngine engine)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(engine);
        BuildingCostService costs = CreateBuildingCostService(new BuildingCostCalculator());
        return new ActionOptionsQuery(engine, catalog, new TargetResolver(catalog), costs);
    }

    // Production hook sources: continuous effects in play, then timed effects.
    public static ProductionCalculator CreateProductionCalculator(ICardCatalog catalog)
    {
        IModifierSource<ProductionQuery, ResourceAmount>[] sources = new IModifierSource<ProductionQuery, ResourceAmount>[]
        {
            new ContinuousProductionSource(catalog),
            new TimedProductionSource(catalog)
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

    // Cost hook sources: running cost reductions such as Engineer's.
    public static BuildingCostService CreateBuildingCostService(IBuildingCostCalculator printed)
    {
        IModifierSource<CostQuery, ResourceAmount>[] sources = new IModifierSource<CostQuery, ResourceAmount>[]
        {
            new TimedCostSource()
        };

        return new BuildingCostService(printed, sources);
    }

    public static EffectResolver CreateEffectResolver(ICardCatalog catalog, IEnumerable<ICustomEffect> customEffects)
    {
        return CreateEffectResolver(catalog, CreateProductionCalculator(catalog), customEffects);
    }

    public static EffectResolver CreateEffectResolver(ICardCatalog catalog, ProductionCalculator production, IEnumerable<ICustomEffect> customEffects)
    {
        ScoringCalculator scoring = CreateScoringCalculator();
        IEffectActionHandler[] handlers = new IEffectActionHandler[]
        {
            new GainResourceHandler(),
            new GainResourcePerXHandler(),
            new GainResourcePerCardHandler(catalog),
            new ProducePerCardHandler(catalog, production),
            new MillCardsHandler(),
            new DrawCardsHandler(),
            new UntapCardsHandler(),
            new GainVictoryPointsHandler(scoring),
            new GainVictoryPointsPerCardHandler(catalog, scoring),
            new TimedEffectHandler<ModifyProduction>(),
            new TimedEffectHandler<ModifyCost>(),
            new TimedEffectHandler<WaiveCostKind>(),
            new TimedEffectHandler<BonusVictoryPoints>(),
            new SetStatusHandler(),
            new GainTargetProductionHandler(catalog, production),
            new CustomEffectHandler(customEffects)
        };

        return new EffectResolver(handlers, new TargetResolver(catalog));
    }
}
