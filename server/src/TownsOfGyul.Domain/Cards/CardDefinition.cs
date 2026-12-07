using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Cards;

// Immutable catalog entry shared by every copy of a card (Flyweight).
public abstract record CardDefinition(
    string Id,
    string Name,
    string? TownId,
    Faction? Faction,
    Production? ProductionYield,
    IReadOnlyList<string> Prerequisites,
    IReadOnlyList<PlayRestriction> Restrictions,
    string RawAbilityText,
    IReadOnlyList<EffectDefinition> Effects)
{
    public string Id { get; } = EnsureNotBlank(Id, nameof(Id));

    public string Name { get; } = EnsureNotBlank(Name, nameof(Name));

    // A name listed twice requires two copies in play, e.g. two Chief Engineers.
    public IReadOnlyList<string> Prerequisites { get; } = CopyList(Prerequisites, nameof(Prerequisites));

    public IReadOnlyList<PlayRestriction> Restrictions { get; } = CopyList(Restrictions, nameof(Restrictions));

    public string RawAbilityText { get; } = EnsureNotNull(RawAbilityText, nameof(RawAbilityText));

    public IReadOnlyList<EffectDefinition> Effects { get; } = CopyList(Effects, nameof(Effects));

    // Set by each subtype, so a definition can't contradict its own type.
    public abstract CardCategory Category { get; }

    public bool IsNeutral
    {
        get
        {
            return TownId is null;
        }
    }

    private static string EnsureNotBlank(string text, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("A card definition needs this text.", fieldName);
        }

        return text;
    }

    private static string EnsureNotNull(string text, string fieldName)
    {
        ArgumentNullException.ThrowIfNull(text, fieldName);
        return text;
    }

    // Copied so the caller can't mutate a catalog entry after construction.
    private static IReadOnlyList<T> CopyList<T>(IReadOnlyList<T> items, string fieldName)
    {
        ArgumentNullException.ThrowIfNull(items, fieldName);
        return items.ToArray();
    }
}
