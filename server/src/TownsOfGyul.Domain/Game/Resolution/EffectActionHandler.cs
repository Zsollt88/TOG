using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Typed base so each handler works with its own action record.
public abstract class EffectActionHandler<TAction> : IEffectActionHandler
    where TAction : EffectAction
{
    public Type ActionType
    {
        get
        {
            return typeof(TAction);
        }
    }

    public GameState Apply(EffectContext context, EffectAction action)
    {
        return Apply(context, (TAction)action);
    }

    protected abstract GameState Apply(EffectContext context, TAction action);
}
