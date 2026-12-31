using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Hooks;

namespace TownsOfGyul.Domain.Game.Resolution;

// The printed yield, passed through the ProductionCalculation hook.
public sealed class ProductionCalculator
{
    private readonly ModifierPipeline<ProductionQuery, ResourceAmount> _pipeline;

    public ProductionCalculator(IEnumerable<IModifierSource<ProductionQuery, ResourceAmount>> sources)
    {
        _pipeline = new ModifierPipeline<ProductionQuery, ResourceAmount>(sources);
    }

    public ResourceAmount Calculate(ProductionQuery query, int chosenOption)
    {
        ArgumentNullException.ThrowIfNull(query);
        Production? printed = query.Definition.ProductionYield;
        if (printed is null)
        {
            return ResourceAmount.None;
        }

        ResourceAmount chosen = printed.Choose(chosenOption);
        return Modify(query, chosen);
    }

    // For a yield the ability works out itself, e.g. "1 common per Hunter".
    public ResourceAmount Modify(ProductionQuery query, ResourceAmount printed)
    {
        return _pipeline.Run(query, printed);
    }
}
