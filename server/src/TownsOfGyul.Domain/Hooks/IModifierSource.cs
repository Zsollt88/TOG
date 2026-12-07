namespace TownsOfGyul.Domain.Hooks;

// Supplies the modifiers that apply to one question, e.g. from the cards currently in play.
public interface IModifierSource<in TQuery, TValue>
{
    IEnumerable<IModifier<TQuery, TValue>> ModifiersFor(TQuery query);
}
