using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Game.Restrictions;

// Runs every restriction printed on a card through its evaluator.
public sealed class PlayRestrictionChecker
{
    private readonly Dictionary<Type, IPlayRestrictionEvaluator> _evaluators;

    public PlayRestrictionChecker(IEnumerable<IPlayRestrictionEvaluator> evaluators)
    {
        ArgumentNullException.ThrowIfNull(evaluators);
        _evaluators = evaluators.ToDictionary(evaluator => evaluator.RestrictionType);
    }

    public string? Check(CardDefinition card, Player player)
    {
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(player);

        foreach (PlayRestriction restriction in card.Restrictions)
        {
            Type kind = restriction.GetType();
            if (!_evaluators.TryGetValue(kind, out IPlayRestrictionEvaluator? evaluator))
            {
                throw new InvalidOperationException($"No evaluator for restriction '{kind.Name}'.");
            }

            string? problem = evaluator.Check(restriction, card, player);
            if (problem is not null)
            {
                return problem;
            }
        }

        return null;
    }
}
