using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Runs a card's effects for one trigger by dispatching each action to its handler.
public sealed class EffectResolver
{
    private readonly Dictionary<Type, IEffectActionHandler> _handlers;
    private readonly TargetResolver _targets;

    public EffectResolver(IEnumerable<IEffectActionHandler> handlers, TargetResolver targets)
    {
        ArgumentNullException.ThrowIfNull(handlers);
        ArgumentNullException.ThrowIfNull(targets);
        _handlers = handlers.ToDictionary(handler => handler.ActionType);
        _targets = targets;
    }

    public TargetResolver Targets
    {
        get
        {
            return _targets;
        }
    }

    public GameState Resolve(GameState state, PlayerId controller, Guid sourceId, CardDefinition source, EffectTrigger trigger, int x, IReadOnlyList<Guid> picks, int chosenOption = 0)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(source);

        GameState current = state;
        foreach (EffectDefinition effect in source.Effects.Where(effect => effect.Trigger == trigger))
        {
            // Automatic targets are found now, against the state as it is at this moment.
            IReadOnlyList<Guid> targets = _targets.Resolve(current, controller, effect, picks);
            EffectContext context = new EffectContext(current, controller, sourceId, effect, x, targets, chosenOption);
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
