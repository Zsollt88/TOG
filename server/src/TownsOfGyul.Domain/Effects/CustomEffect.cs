namespace TownsOfGyul.Domain.Effects;

// Escape hatch for a card that won't fit the vocabulary; resolved through a registry by id.
public sealed record CustomEffect(string CustomEffectId) : EffectAction
{
    public string CustomEffectId { get; } = EnsureNotBlank(CustomEffectId);

    private static string EnsureNotBlank(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("A custom effect needs an id.", nameof(CustomEffectId));
        }

        return id;
    }
}
