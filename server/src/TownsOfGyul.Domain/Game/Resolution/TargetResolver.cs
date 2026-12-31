using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Catalog;
using TownsOfGyul.Domain.Effects;

namespace TownsOfGyul.Domain.Game.Resolution;

// Finds legal targets, validates a player's picks and resolves automatic targets.
// The engine never chooses for the player; it only checks.
public sealed class TargetResolver
{
    private readonly ICardCatalog _catalog;

    public TargetResolver(ICardCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        _catalog = catalog;
    }

    // Every card the spec could touch right now: the owner's buildings (face-down too) and townsfolk.
    public IReadOnlyList<Guid> LegalTargets(GameState state, PlayerId controller, TargetSpec spec)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(spec);

        PlayerId ownerId = controller;
        if (spec.Owner == EffectRecipient.Opponent)
        {
            ownerId = controller.Opponent();
        }

        Player owner = state.GetPlayer(ownerId);
        IEnumerable<CardInstance> candidates = owner.Buildings.Buildings
            .Select(building => building.Card)
            .Concat(owner.Townsfolk.Entries.Select(entry => entry.Card));

        return candidates
            .Where(card => TargetFilterMatcher.Matches(spec.Filter, card, _catalog.Get(card.DefinitionId)))
            .Select(card => card.InstanceId)
            .ToArray();
    }

    // The player-chosen spec among the effects, if any; more than one would make picks ambiguous.
    public TargetSpec? ChosenSpec(IEnumerable<EffectDefinition> effects)
    {
        TargetSpec[] chosen = effects
            .Where(effect => effect.Target is not null && effect.Target.Selection == TargetSelection.PlayerChosen)
            .Select(effect => effect.Target!)
            .Distinct()
            .ToArray();

        if (chosen.Length > 1)
        {
            throw new InvalidOperationException("A card may have only one kind of player-chosen target.");
        }

        return chosen.FirstOrDefault();
    }

    // Null when the picks are legal for these effects, otherwise why not.
    public string? Validate(GameState state, PlayerId controller, IEnumerable<EffectDefinition> effects, IReadOnlyList<Guid> picks, int x)
    {
        ArgumentNullException.ThrowIfNull(picks);
        TargetSpec? spec = ChosenSpec(effects);
        if (spec is null)
        {
            if (picks.Count > 0)
            {
                return "This card takes no chosen targets.";
            }

            return null;
        }

        if (picks.Distinct().Count() != picks.Count)
        {
            return "The same card can not be picked twice.";
        }

        string? countProblem = CheckCount(spec.Count, picks.Count, x);
        if (countProblem is not null)
        {
            return countProblem;
        }

        IReadOnlyList<Guid> legal = LegalTargets(state, controller, spec);
        bool allLegal = picks.All(pick => legal.Contains(pick));
        if (!allLegal)
        {
            return "A picked card is not a legal target.";
        }

        return null;
    }

    private static string? CheckCount(TargetCount count, int picked, int x)
    {
        if (count.Kind == TargetCountKind.UpTo)
        {
            if (picked > count.Number)
            {
                return $"Pick at most {count.Number} target(s).";
            }

            return null;
        }

        int required = count.RequiredPicks(x);
        if (picked != required)
        {
            return $"Pick exactly {required} target(s).";
        }

        return null;
    }

    // "Not enough legal targets" makes a card unplayable; the UI can ask this before offering it.
    public bool HasEnoughTargets(GameState state, PlayerId controller, IEnumerable<EffectDefinition> effects)
    {
        TargetSpec? spec = ChosenSpec(effects);
        if (spec is null)
        {
            return true;
        }

        int minimum = 0;
        if (spec.Count.Kind == TargetCountKind.Exactly)
        {
            minimum = spec.Count.Number;
        }

        return LegalTargets(state, controller, spec).Count >= minimum;
    }

    // The ids an effect actually touches when it resolves.
    public IReadOnlyList<Guid> Resolve(GameState state, PlayerId controller, EffectDefinition effect, IReadOnlyList<Guid> picks)
    {
        if (effect.Target is null)
        {
            return Array.Empty<Guid>();
        }

        if (effect.Target.Selection == TargetSelection.Automatic)
        {
            return LegalTargets(state, controller, effect.Target);
        }

        return picks;
    }
}
