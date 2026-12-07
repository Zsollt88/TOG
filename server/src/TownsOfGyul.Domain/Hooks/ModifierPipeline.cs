namespace TownsOfGyul.Domain.Hooks;

// Chain of Responsibility: start from the printed rule's value and pass it through every modifier.
public sealed class ModifierPipeline<TQuery, TValue>
{
    private readonly IModifierSource<TQuery, TValue>[] _sources;

    public ModifierPipeline(IEnumerable<IModifierSource<TQuery, TValue>> sources)
    {
        ArgumentNullException.ThrowIfNull(sources);
        _sources = sources.ToArray();
    }

    public TValue Run(TQuery query, TValue printedValue)
    {
        TValue current = printedValue;
        foreach (IModifierSource<TQuery, TValue> source in _sources)
        {
            foreach (IModifier<TQuery, TValue> modifier in source.ModifiersFor(query))
            {
                current = modifier.Modify(query, current);
            }
        }

        return current;
    }
}
