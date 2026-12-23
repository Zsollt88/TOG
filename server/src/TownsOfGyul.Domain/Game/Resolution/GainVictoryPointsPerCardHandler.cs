using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Counts matching cards in play, then gives PerCard VP for each.
public sealed class GainVictoryPointsPerCardHandler : EffectActionHandler<GainVictoryPointsPerCard>
{
    private readonly ICardCatalog _catalog;
    private readonly ScoringCalculator _scoring;

    public GainVictoryPointsPerCardHandler(ICardCatalog catalog, ScoringCalculator scoring)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(scoring);
        _catalog = catalog;
        _scoring = scoring;
    }

    protected override GameState Apply(EffectContext context, GainVictoryPointsPerCard action)
    {
        Player counted = context.State.GetPlayer(context.Resolve(action.CountedOwner));
        int matching = counted.Buildings.Buildings
            .Select(building => building.Card)
            .Concat(counted.Townsfolk.Entries.Select(entry => entry.Card))
            .Count(card => TargetFilterMatcher.Matches(action.Filter, card, _catalog.Get(card.DefinitionId)));

        int printedPoints = matching * action.PerCard;
        int points = VictoryPointRules.ThroughScoringHook(_scoring, context, printedPoints);
        return VictoryPointRules.Give(context, action.Recipient, points);
    }
}
