using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Resolution;
using TownsOfGyul.Domain.Game.Restrictions;
using TownsOfGyul.Domain.Zones;

namespace TownsOfGyul.Domain.Game.Handlers;

// Plays a person (takes capacity) or an event (discarded unless it lasts while in play).
public sealed class PlayCardHandler : GameActionHandler<PlayCardAction>
{
    private readonly ICardCatalog _catalog;
    private readonly ICapacityCalculator _capacity;
    private readonly PlayRestrictionChecker _restrictions;
    private readonly EffectResolver _effects;

    public PlayCardHandler(ICardCatalog catalog, ICapacityCalculator capacity, PlayRestrictionChecker restrictions, EffectResolver effects)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(capacity);
        ArgumentNullException.ThrowIfNull(restrictions);
        ArgumentNullException.ThrowIfNull(effects);
        _catalog = catalog;
        _capacity = capacity;
        _restrictions = restrictions;
        _effects = effects;
    }

    protected override string? Validate(GameState state, PlayCardAction action)
    {
        string? turnProblem = TurnRules.CheckCanAct(state, action.Player);
        if (turnProblem is not null)
        {
            return turnProblem;
        }

        Player player = state.GetPlayer(action.Player);
        if (!player.Hand.Contains(action.HandCardId))
        {
            return "That card is not in your hand.";
        }

        CardDefinition definition = _catalog.Get(player.Hand.Get(action.HandCardId).DefinitionId);
        CardCost? printedCost = CardAbilities.PlayCost(definition);
        if (printedCost is null)
        {
            return "Buildings are placed with the add or replace action.";
        }

        string? xProblem = PaymentRules.CheckX(printedCost, action.X);
        if (xProblem is not null)
        {
            return xProblem;
        }

        string? payProblem = PaymentRules.CheckAffordable(player, printedCost.Resolve(action.X));
        if (payProblem is not null)
        {
            return payProblem;
        }

        string? missing = Prerequisites.FindMissing(definition, player, _catalog);
        if (missing is not null)
        {
            return missing;
        }

        string? restricted = _restrictions.Check(definition, player);
        if (restricted is not null)
        {
            return restricted;
        }

        string? capacityProblem = CheckCapacity(definition, player);
        if (capacityProblem is not null)
        {
            return capacityProblem;
        }

        IReadOnlyList<EffectDefinition> onPlay = CardAbilities.OnPlay(definition);
        string? optionProblem = CheckOption(onPlay, action.ChosenOption);
        if (optionProblem is not null)
        {
            return optionProblem;
        }

        if (!_effects.Targets.HasEnoughTargets(state, action.Player, onPlay))
        {
            return "There are not enough legal targets to play this card.";
        }

        return _effects.Targets.Validate(state, action.Player, onPlay, action.TargetIds, action.X);
    }

    protected override GameState Execute(GameState state, PlayCardAction action)
    {
        Player player = state.GetPlayer(action.Player);
        CardInstance fromHand = player.Hand.Get(action.HandCardId);
        CardDefinition definition = _catalog.Get(fromHand.DefinitionId);
        ResourceAmount cost = CardAbilities.PlayCost(definition)!.Resolve(action.X);

        Player paid = player with
        {
            Hand = player.Hand.Remove(action.HandCardId),
            Resources = player.Resources - cost
        };

        Player placed = Place(paid, fromHand, definition);
        GameState played = state.WithPlayer(placed);
        return _effects.Resolve(played, action.Player, fromHand.InstanceId, definition, EffectTrigger.OnPlay, action.X, action.TargetIds, action.ChosenOption);
    }

    // Most cards have nothing to choose, so only option 0 is legal for them.
    private static string? CheckOption(IReadOnlyList<EffectDefinition> onPlay, int option)
    {
        int choices = Math.Max(1, CardAbilities.ResourceChoices(onPlay).Count);
        if (option < 0 || option >= choices)
        {
            return "That is not one of this card's options.";
        }

        return null;
    }

    private Player Place(Player player, CardInstance card, CardDefinition definition)
    {
        CardInstance onTable = card with { Zone = Zone.Townsfolk, IsFaceUp = true, IsUsed = false };
        int totalCapacity = _capacity.Calculate(player.Buildings);

        if (definition is PersonDefinition person)
        {
            TownsfolkEntry entry = new TownsfolkEntry(onTable, person.CapacityCost);
            return player with { Townsfolk = player.Townsfolk.Add(entry, totalCapacity) };
        }

        if (CardAbilities.StaysInPlay(definition))
        {
            TownsfolkEntry entry = new TownsfolkEntry(onTable, 0);
            return player with { Townsfolk = player.Townsfolk.Add(entry, totalCapacity) };
        }

        return player with { Discard = player.Discard.Add(card) };
    }

    private string? CheckCapacity(CardDefinition definition, Player player)
    {
        if (definition is not PersonDefinition person)
        {
            return null;
        }

        int totalCapacity = _capacity.Calculate(player.Buildings);
        if (player.Townsfolk.CanAdd(person.CapacityCost, totalCapacity))
        {
            return null;
        }

        return "Your town does not have enough capacity for this person.";
    }
}
