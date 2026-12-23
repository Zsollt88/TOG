using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Resolution;

namespace TownsOfGyul.Domain.Game.Handlers;

// Taps a card: pays its activation costs, gains its production, runs its OnActivate effects.
public sealed class ActivateCardHandler : GameActionHandler<ActivateCardAction>
{
    private readonly ICardCatalog _catalog;
    private readonly ProductionCalculator _production;
    private readonly EffectResolver _effects;

    public ActivateCardHandler(ICardCatalog catalog, ProductionCalculator production, EffectResolver effects)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(production);
        ArgumentNullException.ThrowIfNull(effects);
        _catalog = catalog;
        _production = production;
        _effects = effects;
    }

    protected override string? Validate(GameState state, ActivateCardAction action)
    {
        string? turnProblem = TurnRules.CheckCanAct(state, action.Player);
        if (turnProblem is not null)
        {
            return turnProblem;
        }

        Player player = state.GetPlayer(action.Player);
        CardInstance? card = player.FindInPlay(action.CardId);
        if (card is null)
        {
            return "That card is not in your play area.";
        }

        if (!card.IsFaceUp)
        {
            return "A face-down building can not be activated.";
        }

        if (card.IsUsed)
        {
            return "That card was already used this round.";
        }

        CardDefinition definition = _catalog.Get(card.DefinitionId);
        IReadOnlyList<EffectDefinition> abilities = ActivatedAbilities(definition);
        if (definition.ProductionYield is null && abilities.Count == 0)
        {
            return "That card has nothing to activate.";
        }

        string? optionProblem = CheckOption(definition.ProductionYield, action.ChosenOption);
        if (optionProblem is not null)
        {
            return optionProblem;
        }

        string? xProblem = CheckX(abilities, action.X);
        if (xProblem is not null)
        {
            return xProblem;
        }

        string? payProblem = PaymentRules.CheckAffordable(player, TotalCost(abilities, action.X));
        if (payProblem is not null)
        {
            return payProblem;
        }

        if (!_effects.Targets.HasEnoughTargets(state, action.Player, abilities))
        {
            return "There are not enough legal targets for this ability.";
        }

        return _effects.Targets.Validate(state, action.Player, abilities, action.TargetIds, action.X);
    }

    protected override GameState Execute(GameState state, ActivateCardAction action)
    {
        Player player = state.GetPlayer(action.Player);
        CardInstance card = player.FindInPlay(action.CardId)!;
        CardDefinition definition = _catalog.Get(card.DefinitionId);
        IReadOnlyList<EffectDefinition> abilities = ActivatedAbilities(definition);

        // Production is read before tapping, so modifiers see the card as it was.
        ProductionQuery query = new ProductionQuery(state, action.Player, card, definition);
        ResourceAmount produced = _production.Calculate(query, action.ChosenOption);
        ResourceAmount cost = TotalCost(abilities, action.X);

        Player paid = player.WithCardInPlay(card with { IsUsed = true }) with
        {
            Resources = player.Resources - cost + produced
        };

        GameState tapped = state.WithPlayer(paid);
        return _effects.Resolve(tapped, action.Player, card.InstanceId, definition, EffectTrigger.OnActivate, action.X, action.TargetIds, action.ChosenOption);
    }

    private static IReadOnlyList<EffectDefinition> ActivatedAbilities(CardDefinition definition)
    {
        return definition.Effects.Where(effect => effect.Trigger == EffectTrigger.OnActivate).ToArray();
    }

    private static string? CheckOption(Production? production, int option)
    {
        if (production is null)
        {
            return null;
        }

        if (option < 0 || option >= production.Options.Count)
        {
            return "Choose one of the card's production options.";
        }

        return null;
    }

    private static string? CheckX(IReadOnlyList<EffectDefinition> abilities, int x)
    {
        if (x < 0)
        {
            return "X can not be negative.";
        }

        bool anyX = abilities.Any(effect => effect.ActivationCost is not null && effect.ActivationCost.HasVariableX);
        if (!anyX && x != 0)
        {
            return "This card has no X.";
        }

        return null;
    }

    private static ResourceAmount TotalCost(IReadOnlyList<EffectDefinition> abilities, int x)
    {
        ResourceAmount total = ResourceAmount.None;
        foreach (EffectDefinition ability in abilities)
        {
            if (ability.ActivationCost is null)
            {
                continue;
            }

            int ownX = 0;
            if (ability.ActivationCost.HasVariableX)
            {
                ownX = x;
            }

            total = total + ability.ActivationCost.Resolve(ownX);
        }

        return total;
    }
}
