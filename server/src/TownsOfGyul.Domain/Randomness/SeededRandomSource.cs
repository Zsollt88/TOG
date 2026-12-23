namespace TownsOfGyul.Domain.Randomness;

// Same seed, same sequence: a whole game can be replayed from its seed.
public sealed class SeededRandomSource : IRandomSource
{
    private readonly Random _random;

    public SeededRandomSource(int seed)
    {
        _random = new Random(seed);
    }

    public int Next(int maxExclusive)
    {
        if (maxExclusive < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(maxExclusive), maxExclusive, "The range must hold at least one number.");
        }

        return _random.Next(maxExclusive);
    }
}
