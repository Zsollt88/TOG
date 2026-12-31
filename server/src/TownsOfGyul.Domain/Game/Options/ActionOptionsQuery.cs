using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Costs;
using TownsOfGyul.Domain.Game.Resolution;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Game.Options;

// Lists what a seat could do now. Every candidate is dry-run through the pure engine,
// so "available" and the reason always agree with what Apply would answer.
public sealed class ActionOptionsQuery
{
    private readonly GameEngine _engine;
    private readonly ICardCatalog _catalog;
    private readonly TargetResolver _targets;
    private readonly BuildingCostService _costs;

    public ActionOptionsQuery(GameEngine engine, ICardCatalog catalog, TargetResolver targets, BuildingCostService costs)
    {
        ArgumentNullException.ThrowIfNull(engine);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(targets);
        ArgumentNullException.ThrowIfNull(costs);
        _engine = engine;
        _catalog = catalog;
        _targets = targets;
        _costs = costs;
    }

    public IReadOnlyList<ActionOption> For(GameState state, PlayerId seat)
    {
        ArgumentNullException.ThrowIfNull(state);
        List<ActionOption> candidates = new List<ActionOption>();
        if (state.IsOver)
        {
            return candidates;
        }

        if (state.Phase == TurnPhase.Setup)
        {
            AddSetup(candidates, seat);
        }
        else if (state.Phase == TurnPhase.Activation)
        {
            Player player = state.GetPlayer(seat);
            candidates.Add(Simple(ActionKind.Pass, new PassAction(seat)));
            AddActivations(candidates, state, player);
            AddReveals(candidates, state, player);
            AddPlacements(candidates, player);
            AddPlays(candidates, state, player);
        }

        return candidates.Select(candidate => DryRun(state, candidate)).ToArray();
    }

    private ActionOption DryRun(GameState state, ActionOption candidate)
    {
        ActionResult result = _engine.Apply(state, candidate.Probe);
        return candidate with { IsAvailable = result.Accepted, Reason = result.RejectionReason };
    }

    private static void AddSetup(List<ActionOption> candidates, PlayerId seat)
    {
        candidates.Add(Simple(ActionKind.KeepHand, new KeepHandAction(seat)));
        candidates.Add(Simple(ActionKind.Mulligan, new MulliganAction(seat, Array.Empty<Guid>())));
    }

    // Face-up cards with production or an activated ability; the rest have nothing to tap.
    private void AddActivations(List<ActionOption> candidates, GameState state, Player player)
    {
        foreach (CardInstance card in player.ActiveCardsInPlay())
        {
            CardDefinition definition = _catalog.Get(card.DefinitionId);
            IReadOnlyList<EffectDefinition> abilities = CardAbilities.Activated(definition);
            if (definition.ProductionYield is null && abilities.Count == 0)
            {
                continue;
            }

            CardCost cost = ActivationCost(abilities);
            TargetChoice? targets = Targets(state, player.Id, abilities);
            int optionCount = 0;
            if (definition.ProductionYield is not null)
            {
                optionCount = definition.ProductionYield.Options.Count;
            }

            ActivateCardAction probe = new ActivateCardAction(player.Id, card.InstanceId, TargetIds: ProbePicks(targets));
            candidates.Add(new ActionOption(
                ActionKind.Activate,
                card.InstanceId,
                null,
                cost.Fixed,
                cost.VariableResource,
                MaxX(player, cost, targets),
                optionCount,
                targets,
                probe));
        }
    }

    private void AddReveals(List<ActionOption> candidates, GameState state, Player player)
    {
        foreach (PlacedBuilding building in player.Buildings.Buildings.Where(building => !building.Card.IsFaceUp))
        {
            ResourceAmount cost = _costs.RevealCost(state, player.Id, building);
            RevealBuildingAction probe = new RevealBuildingAction(player.Id, building.Card.InstanceId);
            candidates.Add(new ActionOption(ActionKind.Reveal, building.Card.InstanceId, null, cost, null, 0, 0, null, probe));
        }
    }

    // A building from hand goes into a free slot of its level, or replaces one of that level.
    private void AddPlacements(List<ActionOption> candidates, Player player)
    {
        foreach (CardInstance card in player.Hand.Cards)
        {
            if (_catalog.Get(card.DefinitionId) is not BuildingDefinition building)
            {
                continue;
            }

            ResourceAmount cost = _costs.PlacementCost(building.Level);
            if (player.Buildings.CanAdd(building.Level))
            {
                AddOrReplaceBuildingAction add = new AddOrReplaceBuildingAction(player.Id, card.InstanceId);
                candidates.Add(new ActionOption(ActionKind.Place, card.InstanceId, null, cost, null, 0, 0, null, add));
            }

            foreach (PlacedBuilding existing in player.Buildings.Buildings.Where(placed => placed.Level == building.Level))
            {
                Guid replacedId = existing.Card.InstanceId;
                AddOrReplaceBuildingAction replace = new AddOrReplaceBuildingAction(player.Id, card.InstanceId, replacedId);
                candidates.Add(new ActionOption(ActionKind.Place, card.InstanceId, replacedId, cost, null, 0, 0, null, replace));
            }
        }
    }

    private void AddPlays(List<ActionOption> candidates, GameState state, Player player)
    {
        foreach (CardInstance card in player.Hand.Cards)
        {
            CardDefinition definition = _catalog.Get(card.DefinitionId);
            CardCost? cost = CardAbilities.PlayCost(definition);
            if (cost is null)
            {
                continue;
            }

            IReadOnlyList<EffectDefinition> onPlay = CardAbilities.OnPlay(definition);
            TargetChoice? targets = Targets(state, player.Id, onPlay);
            PlayCardAction probe = new PlayCardAction(player.Id, card.InstanceId, TargetIds: ProbePicks(targets));
            candidates.Add(new ActionOption(
                ActionKind.Play,
                card.InstanceId,
                null,
                cost.Fixed,
                cost.VariableResource,
                MaxX(player, cost, targets),
                0,
                targets,
                probe)
            {
                ResourceChoices = CardAbilities.ResourceChoices(onPlay)
            });
        }
    }

    private static ActionOption Simple(ActionKind kind, GameAction probe)
    {
        return new ActionOption(kind, null, null, ResourceAmount.None, null, 0, 0, null, probe);
    }

    private TargetChoice? Targets(GameState state, PlayerId controller, IReadOnlyList<EffectDefinition> effects)
    {
        TargetSpec? spec = _targets.ChosenSpec(effects);
        if (spec is null)
        {
            return null;
        }

        IReadOnlyList<Guid> legal = _targets.LegalTargets(state, controller, spec);
        return new TargetChoice(spec.Count.Kind, spec.Count.Number, spec.Owner, legal);
    }

    // The probe runs at X = 0, so an "equals X" pick is empty and an exact pick takes the first legal cards.
    private static IReadOnlyList<Guid> ProbePicks(TargetChoice? targets)
    {
        if (targets is null || targets.CountKind != TargetCountKind.Exactly)
        {
            return Array.Empty<Guid>();
        }

        return targets.LegalTargetIds.Take(targets.Count).ToArray();
    }

    // The activated abilities' costs summed, keeping the X resource of the first one that has X.
    private static CardCost ActivationCost(IReadOnlyList<EffectDefinition> abilities)
    {
        ResourceAmount total = ResourceAmount.None;
        ResourceKind? variable = null;
        foreach (EffectDefinition ability in abilities)
        {
            if (ability.ActivationCost is null)
            {
                continue;
            }

            total = total + ability.ActivationCost.Fixed;
            if (variable is null)
            {
                variable = ability.ActivationCost.VariableResource;
            }
        }

        return new CardCost(total, variable);
    }

    // The largest X the player can pay after the fixed part, capped by the legal targets when X counts them.
    private static int MaxX(Player player, CardCost cost, TargetChoice? targets)
    {
        if (cost.VariableResource is not ResourceKind kind)
        {
            return 0;
        }

        int spare = Math.Max(0, Amount(player.Resources, kind) - Amount(cost.Fixed, kind));
        if (targets is not null && targets.CountKind == TargetCountKind.EqualsX)
        {
            return Math.Min(spare, targets.LegalTargetIds.Count);
        }

        return spare;
    }

    private static int Amount(ResourceAmount amount, ResourceKind kind)
    {
        switch (kind)
        {
            case ResourceKind.Gold:
                return amount.Gold;
            case ResourceKind.Common:
                return amount.Common;
            default:
                return amount.Rare;
        }
    }
}
