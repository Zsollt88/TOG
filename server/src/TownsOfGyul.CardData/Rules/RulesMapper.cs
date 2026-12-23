using TownsOfGyul.CardData.Text;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.CardData.Rules;

// Translates seed entries into Domain records; Domain constructors still reject nonsense combinations.
public static class RulesMapper
{
    public static ResourceAmount ToAmount(ResourceText text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return new ResourceAmount(text.Gold, text.Common, text.Rare);
    }

    public static CardCost ToCost(CostText? text)
    {
        if (text is null)
        {
            return CardCost.None;
        }

        ResourceAmount fixedPart = new ResourceAmount(text.Gold, text.Common, text.Rare);
        return new CardCost(fixedPart, text.Variable);
    }

    public static Production? ToProduction(IReadOnlyList<ResourceText>? options)
    {
        if (options is null || options.Count == 0)
        {
            return null;
        }

        ResourceAmount[] amounts = options.Select(ToAmount).ToArray();
        return new Production(amounts);
    }

    public static EffectDefinition ToEffect(EffectEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        CardCost? activationCost = null;
        if (entry.ActivationCost is not null)
        {
            activationCost = ToCost(entry.ActivationCost);
        }

        TargetSpec? target = null;
        if (entry.Target is not null)
        {
            target = ToTarget(entry.Target);
        }

        return new EffectDefinition(entry.Trigger, entry.Duration, ToAction(entry.Action), activationCost, target);
    }

    public static PlayRestriction ToRestriction(RestrictionEntry entry)
    {
        switch (entry)
        {
            case MaxCopiesInPlayEntry maxCopies:
                return new MaxCopiesInPlay(maxCopies.Limit);
            default:
                throw new ArgumentException($"Unknown restriction '{entry?.GetType().Name}'.", nameof(entry));
        }
    }

    public static TargetFilter ToFilter(FilterEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new TargetFilter(entry.Category, entry.Faction, entry.DefinitionId, entry.Level, entry.State);
    }

    private static TargetSpec ToTarget(TargetEntry entry)
    {
        TargetCount count = new TargetCount(entry.Count.Kind, entry.Count.Number);
        return new TargetSpec(entry.Owner, ToFilter(entry.Filter), entry.Selection, count);
    }

    private static EffectAction ToAction(ActionEntry entry)
    {
        switch (entry)
        {
            case GainResourceEntry gain:
                return new GainResource(ToAmount(gain.Amount), gain.Recipient);
            case GainVictoryPointsEntry points:
                return new GainVictoryPoints(points.Amount, points.Recipient);
            case GainVictoryPointsPerCardEntry perCard:
                return new GainVictoryPointsPerCard(perCard.PerCard, ToFilter(perCard.Filter), perCard.CountedOwner, perCard.Recipient);
            case GainTargetProductionEntry copy:
                return new GainTargetProduction(copy.Recipient);
            case ModifyProductionEntry production:
                return new ModifyProduction(production.Owner, ToFilter(production.Filter), production.Modification, production.Amount);
            case ModifyCostEntry cost:
                return new ModifyCost(cost.ReductionPerX, cost.FlatReduction);
            case SetStatusEntry status:
                return new SetStatus(status.Status);
            case CustomEffectEntry custom:
                return new CustomEffect(custom.CustomEffectId);
            default:
                throw new ArgumentException($"Unknown effect action '{entry?.GetType().Name}'.", nameof(entry));
        }
    }
}
