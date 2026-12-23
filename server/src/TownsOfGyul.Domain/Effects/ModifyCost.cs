namespace TownsOfGyul.Domain.Effects;

// Makes the targeted buildings cheaper to reveal: FlatReduction + X * ReductionPerX resources.
public sealed record ModifyCost(int ReductionPerX = 1, int FlatReduction = 0) : EffectAction
{
    public int ReductionPerX { get; } = EnsureNotNegative(ReductionPerX, nameof(ReductionPerX));

    public int FlatReduction { get; } = EnsureNotNegative(FlatReduction, nameof(FlatReduction));

    public int ReductionFor(int x)
    {
        return FlatReduction + (ReductionPerX * x);
    }

    private static int EnsureNotNegative(int value, string name)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(name, value, "A cost reduction can not be negative.");
        }

        return value;
    }
}
