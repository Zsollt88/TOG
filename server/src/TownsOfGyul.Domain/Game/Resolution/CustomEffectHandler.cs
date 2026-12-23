using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Registry of custom effects by id; an unknown id is a content bug, so it fails loudly.
public sealed class CustomEffectHandler : EffectActionHandler<CustomEffect>
{
    private readonly Dictionary<string, ICustomEffect> _effects;

    public CustomEffectHandler(IEnumerable<ICustomEffect> effects)
    {
        ArgumentNullException.ThrowIfNull(effects);
        _effects = effects.ToDictionary(effect => effect.Id, StringComparer.Ordinal);
    }

    public bool IsRegistered(string id)
    {
        return _effects.ContainsKey(id);
    }

    protected override GameState Apply(EffectContext context, CustomEffect action)
    {
        if (!_effects.TryGetValue(action.CustomEffectId, out ICustomEffect? effect))
        {
            throw new InvalidOperationException($"No custom effect registered as '{action.CustomEffectId}'.");
        }

        return effect.Apply(context);
    }
}
