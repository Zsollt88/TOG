using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Effects;

// The source card produces PerCard for each of your matching cards (Port, Hunter).
// Targeted cards join in: each is tapped and produces the same (Furnace operator).
// This is real production, so ProductionCalculation modifiers apply to every producer.
public sealed record ProducePerCard(
    ResourceAmount PerCard,
    TargetFilter Filter) : EffectAction
{
    public ResourceAmount PerCard { get; } = EnsureNotNull(PerCard, nameof(PerCard));

    public TargetFilter Filter { get; } = EnsureNotNull(Filter, nameof(Filter));

    private static T EnsureNotNull<T>(T value, string name)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(value, name);
        return value;
    }
}
