namespace TownsOfGyul.Domain.Game.Resolution;

// Hand-written behaviour for one card that the primitive vocabulary can't express.
public interface ICustomEffect
{
    string Id { get; }

    GameState Apply(EffectContext context);
}
