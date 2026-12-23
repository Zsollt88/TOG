namespace TownsOfGyul.Api.Games;

// Picks a shuffle seed when the client gives none; injected so tests can fix it.
public interface ISeedSource
{
    int NextSeed();
}

public sealed class RandomSeedSource : ISeedSource
{
    public int NextSeed()
    {
        return Random.Shared.Next();
    }
}
