using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Hooks;

namespace TownsOfGyul.Domain.Game.Costs;

// Drops one resource from a cost entirely (Alternative building process).
public sealed class CostKindWaiver : IModifier<CostQuery, ResourceAmount>
{
    private readonly ResourceKind _kind;

    public CostKindWaiver(ResourceKind kind)
    {
        _kind = kind;
    }

    public ResourceAmount Modify(CostQuery query, ResourceAmount current)
    {
        switch (_kind)
        {
            case ResourceKind.Gold:
                return new ResourceAmount(0, current.Common, current.Rare);
            case ResourceKind.Common:
                return new ResourceAmount(current.Gold, 0, current.Rare);
            case ResourceKind.Rare:
                return new ResourceAmount(current.Gold, current.Common, 0);
            default:
                throw new InvalidOperationException($"Unknown resource kind {_kind}.");
        }
    }
}
