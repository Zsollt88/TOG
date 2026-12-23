using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Carries out one kind of EffectAction; effects change the game only through these.
public interface IEffectActionHandler
{
    Type ActionType { get; }

    GameState Apply(EffectContext context, EffectAction action);
}
