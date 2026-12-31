using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;
using TownsOfGyul.Domain.Hooks;

namespace TownsOfGyul.Domain.Game.Resolution;

// One ModifyProduction effect, applied to the cards it is about.
public sealed class ProductionModifier : IModifier<ProductionQuery, ResourceAmount>
{
    private readonly PlayerId _controller;
    private readonly ModifyProduction _action;

    public ProductionModifier(PlayerId controller, ModifyProduction action)
    {
        ArgumentNullException.ThrowIfNull(action);
        _controller = controller;
        _action = action;
    }

    public bool AppliesTo(ProductionQuery query)
    {
        PlayerId affected = _controller;
        if (_action.Owner == EffectRecipient.Opponent)
        {
            affected = _controller.Opponent();
        }

        if (query.Owner != affected)
        {
            return false;
        }

        return TargetFilterMatcher.Matches(_action.Filter, query.Card, query.Definition);
    }

    public ResourceAmount Modify(ProductionQuery query, ResourceAmount current)
    {
        switch (_action.Modification)
        {
            case ProductionModification.ProduceNothing:
                return ResourceAmount.None;
            case ProductionModification.AddToEachProducedKind:
                return AddToEachKind(current, _action.Amount);
            case ProductionModification.AddBonus:
                return AddBonus(current, _action.Bonus!);
            case ProductionModification.ConvertCommonToRare:
                return new ResourceAmount(current.Gold, 0, current.Rare + current.Common);
            default:
                throw new InvalidOperationException($"Unknown production change {_action.Modification}.");
        }
    }

    // A bonus tops up a production; it never revives a card that yields nothing.
    private static ResourceAmount AddBonus(ResourceAmount current, ResourceAmount bonus)
    {
        if (current.IsEmpty)
        {
            return current;
        }

        return current + bonus;
    }

    private static ResourceAmount AddToEachKind(ResourceAmount current, int amount)
    {
        int gold = current.Gold;
        int common = current.Common;
        int rare = current.Rare;

        if (gold > 0)
        {
            gold += amount;
        }

        if (common > 0)
        {
            common += amount;
        }

        if (rare > 0)
        {
            rare += amount;
        }

        return new ResourceAmount(gold, common, rare);
    }
}
