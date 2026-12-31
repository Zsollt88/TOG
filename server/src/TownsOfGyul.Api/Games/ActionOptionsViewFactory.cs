using TownsOfGyul.Api.Contracts.Games;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Options;

namespace TownsOfGyul.Api.Games;

// Domain options -> wire DTOs; the probe action stays server-side.
public static class ActionOptionsViewFactory
{
    public static ActionOptionsView Create(Guid gameId, PlayerId seat, IReadOnlyList<ActionOption> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        ActionOptionView[] views = options.Select(ToView).ToArray();
        return new ActionOptionsView(gameId, seat, views);
    }

    private static ActionOptionView ToView(ActionOption option)
    {
        return new ActionOptionView(
            option.Kind,
            option.CardId,
            option.ReplacedBuildingId,
            GameViewFactory.ToResources(option.Cost),
            option.XResource,
            option.MaxX,
            option.ProductionOptionCount,
            option.ResourceChoices,
            ToView(option.Targets),
            option.IsAvailable,
            option.Reason);
    }

    private static TargetChoiceView? ToView(TargetChoice? targets)
    {
        if (targets is null)
        {
            return null;
        }

        return new TargetChoiceView(targets.CountKind, targets.Count, targets.Owner, targets.LegalTargetIds);
    }
}
