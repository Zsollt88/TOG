using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Runs a card's effects for one trigger by dispatching each action to its handler.
public sealed class EffectResolver
{
    private readonly Dictionary<Type, IEffectActionHandler> _handlers;

    public EffectResolver(IEnumerable<IEffectActionHandler> handlers)
    {
        ArgumentNullException.ThrowIfNull(handlers);
        _handlers = handlers.ToDictionary(handler => handler.ActionType);
    }

    public GameState Resolve(GameState state, PlayerId controller, Guid sourceId, CardDefinition source, EffectTrigger trigger, int x, IReadOnlyList<Guid> targetIds)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(source);

        GameState current = state;
        foreach (EffectDefinition effect in source.Effects.Where(effect => effect.Trigger == trigger))
        {
            EffectContext context = new EffectContext(current, controller, sourceId, effect, x, targetIds);
            current = Apply(context);
        }

        return current;
    }

    public GameState Apply(EffectContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        Type actionType = context.Effect.Action.GetType();
        if (!_handlers.TryGetValue(actionType, out IEffectActionHandler? handler))
        {
            throw new InvalidOperationException($"No handler for effect action '{actionType.Name}'.");
        }

        return handler.Apply(context, context.Effect.Action);
    }
}
