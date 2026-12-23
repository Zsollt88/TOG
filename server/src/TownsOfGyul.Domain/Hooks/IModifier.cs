namespace TownsOfGyul.Domain.Hooks;

// One link in a hook's chain: receives the value so far and returns the adjusted value.
public interface IModifier<in TQuery, TValue>
{
    TValue Modify(TQuery query, TValue current);
}
