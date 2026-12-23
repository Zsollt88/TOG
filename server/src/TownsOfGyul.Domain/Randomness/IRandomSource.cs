namespace TownsOfGyul.Domain.Randomness;

// The only source of chance in the engine, so tests and replays can fix the seed.
public interface IRandomSource
{
    // A whole number from 0 up to, but not including, maxExclusive.
    int Next(int maxExclusive);
}
