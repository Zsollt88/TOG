using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Hooks;

namespace TownsOfGyul.Domain.Game.Resolution;

// Rules question 3: a Blocked card produces no VP in the Scoring phase.
public sealed class BlockedSourceScoresNothing : IModifierSource<ScoringQuery, int>, IModifier<ScoringQuery, int>
{
    public IEnumerable<IModifier<ScoringQuery, int>> ModifiersFor(ScoringQuery query)
    {
        CardInstance? source = query.State.GetPlayer(query.Owner).FindInPlay(query.SourceId);
        if (source is not null && source.Status.HasFlag(StatusFlags.Blocked))
        {
            yield return this;
        }
    }

    public int Modify(ScoringQuery query, int current)
    {
        return 0;
    }
}
