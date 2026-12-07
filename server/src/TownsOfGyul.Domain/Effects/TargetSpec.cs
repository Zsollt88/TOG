namespace TownsOfGyul.Domain.Effects;

// What an effect touches (Owner, Filter, Count) and who decides (Selection).
public sealed record TargetSpec(
    EffectRecipient Owner,
    TargetFilter Filter,
    TargetSelection Selection,
    TargetCount Count)
{
    public TargetFilter Filter { get; } = EnsureNotNull(Filter, nameof(Filter));

    public TargetCount Count { get; } = EnsureCountFitsSelection(EnsureNotNull(Count, nameof(Count)), Selection);

    private static T EnsureNotNull<T>(T value, string name)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(value, name);
        return value;
    }

    // A player never picks "all"; the engine never guesses "exactly N" or "X".
    private static TargetCount EnsureCountFitsSelection(TargetCount count, TargetSelection selection)
    {
        bool isAll = count.Kind == TargetCountKind.All;
        if (selection == TargetSelection.Automatic && !isAll)
        {
            throw new ArgumentException("Automatic targets always take every match.", nameof(Count));
        }

        if (selection == TargetSelection.PlayerChosen && isAll)
        {
            throw new ArgumentException("A player-chosen target needs an exact count or X.", nameof(Count));
        }

        return count;
    }
}
