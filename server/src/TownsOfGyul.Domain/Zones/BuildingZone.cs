using System.Collections.Immutable;
using TownsOfGyul.Domain.Cards;

namespace TownsOfGyul.Domain.Zones;

// One player's buildings; immutable, so every change returns a new zone.
public sealed class BuildingZone
{
    public static BuildingZone Empty { get; } = new BuildingZone(ImmutableList<PlacedBuilding>.Empty);

    private readonly ImmutableList<PlacedBuilding> _buildings;

    private BuildingZone(ImmutableList<PlacedBuilding> buildings)
    {
        _buildings = buildings;
    }

    public IReadOnlyList<PlacedBuilding> Buildings
    {
        get
        {
            return _buildings;
        }
    }

    // Face-down buildings still occupy a slot, so they count here.
    public int CountAtLevel(BuildingLevel level)
    {
        int count = _buildings.Count(building => building.Level == level);
        return count;
    }

    public int CountFaceUpAtLevel(BuildingLevel level)
    {
        int count = _buildings.Count(building => building.Level == level && building.Card.IsFaceUp);
        return count;
    }

    public bool CanAdd(BuildingLevel level)
    {
        int limit = BuildingLevelLimits.For(level);
        return CountAtLevel(level) < limit;
    }

    public BuildingZone Add(PlacedBuilding building)
    {
        ArgumentNullException.ThrowIfNull(building);
        if (!CanAdd(building.Level))
        {
            throw new InvalidOperationException($"The level {building.Level} limit is already reached.");
        }

        EnsureNotPresent(building.Card.InstanceId);
        return new BuildingZone(_buildings.Add(building));
    }

    // Swaps one building for another of the same level; the slot count never changes.
    public BuildingZone Replace(Guid existingInstanceId, PlacedBuilding replacement)
    {
        ArgumentNullException.ThrowIfNull(replacement);
        PlacedBuilding existing = Get(existingInstanceId);
        if (existing.Level != replacement.Level)
        {
            throw new InvalidOperationException("A building can only be replaced by one of the same level.");
        }

        EnsureNotPresent(replacement.Card.InstanceId);
        return new BuildingZone(_buildings.Replace(existing, replacement));
    }

    // Stores a changed copy, e.g. after it was revealed or used.
    public BuildingZone WithCard(CardInstance updated)
    {
        ArgumentNullException.ThrowIfNull(updated);
        PlacedBuilding existing = Get(updated.InstanceId);
        PlacedBuilding changed = new PlacedBuilding(updated, existing.Level);
        return new BuildingZone(_buildings.Replace(existing, changed));
    }

    // Applies the same change to every card, e.g. untapping everything at Upkeep.
    public BuildingZone MapCards(Func<CardInstance, CardInstance> change)
    {
        ArgumentNullException.ThrowIfNull(change);
        IEnumerable<PlacedBuilding> changed = _buildings.Select(building => new PlacedBuilding(change(building.Card), building.Level));
        return new BuildingZone(changed.ToImmutableList());
    }

    public bool Contains(Guid instanceId)
    {
        return _buildings.Any(building => building.Card.InstanceId == instanceId);
    }

    public PlacedBuilding Get(Guid instanceId)
    {
        PlacedBuilding? found = _buildings.FirstOrDefault(building => building.Card.InstanceId == instanceId);
        if (found is null)
        {
            throw new InvalidOperationException("That building is not in this zone.");
        }

        return found;
    }

    private void EnsureNotPresent(Guid instanceId)
    {
        if (Contains(instanceId))
        {
            throw new InvalidOperationException("That building is already in this zone.");
        }
    }
}
