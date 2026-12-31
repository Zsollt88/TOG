using System.Collections.Immutable;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Zones;

// One player's persons and ongoing events; immutable, so every change returns a new zone.
public sealed class TownsfolkZone
{
    public static TownsfolkZone Empty { get; } = new TownsfolkZone(ImmutableList<TownsfolkEntry>.Empty);

    private readonly ImmutableList<TownsfolkEntry> _entries;

    private TownsfolkZone(ImmutableList<TownsfolkEntry> entries)
    {
        _entries = entries;
    }

    public IReadOnlyList<TownsfolkEntry> Entries
    {
        get
        {
            return _entries;
        }
    }

    public int UsedCapacity
    {
        get
        {
            return _entries.Sum(entry => entry.CapacityCost);
        }
    }

    // The available capacity comes from the caller, so the zone stays unaware of buildings.
    public bool CanAdd(int capacityCost, int totalCapacity)
    {
        // A free card fits even when a replaced building left the town over its limit.
        if (capacityCost == 0)
        {
            return true;
        }

        int needed = UsedCapacity + capacityCost;
        return needed <= totalCapacity;
    }

    public TownsfolkZone Add(TownsfolkEntry entry, int totalCapacity)
    {
        ArgumentNullException.ThrowIfNull(entry);
        if (!CanAdd(entry.CapacityCost, totalCapacity))
        {
            throw new InvalidOperationException("The town does not have enough capacity for this card.");
        }

        if (Contains(entry.Card.InstanceId))
        {
            throw new InvalidOperationException("That card is already in this zone.");
        }

        return new TownsfolkZone(_entries.Add(entry));
    }

    public TownsfolkZone Remove(Guid instanceId)
    {
        TownsfolkEntry existing = Get(instanceId);
        return new TownsfolkZone(_entries.Remove(existing));
    }

    // Stores a changed copy, e.g. after it was used.
    public TownsfolkZone WithCard(CardInstance updated)
    {
        ArgumentNullException.ThrowIfNull(updated);
        TownsfolkEntry existing = Get(updated.InstanceId);
        TownsfolkEntry changed = new TownsfolkEntry(updated, existing.CapacityCost);
        return new TownsfolkZone(_entries.Replace(existing, changed));
    }

    public int CountOf(string definitionId)
    {
        return _entries.Count(entry => entry.Card.DefinitionId == definitionId);
    }

    // Applies the same change to every card, e.g. untapping everything at Upkeep.
    public TownsfolkZone MapCards(Func<CardInstance, CardInstance> change)
    {
        ArgumentNullException.ThrowIfNull(change);
        IEnumerable<TownsfolkEntry> changed = _entries.Select(entry => new TownsfolkEntry(change(entry.Card), entry.CapacityCost));
        return new TownsfolkZone(changed.ToImmutableList());
    }

    public bool Contains(Guid instanceId)
    {
        return _entries.Any(entry => entry.Card.InstanceId == instanceId);
    }

    public TownsfolkEntry Get(Guid instanceId)
    {
        TownsfolkEntry? found = _entries.FirstOrDefault(entry => entry.Card.InstanceId == instanceId);
        if (found is null)
        {
            throw new InvalidOperationException("That card is not in this zone.");
        }

        return found;
    }
}
