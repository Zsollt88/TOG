namespace TownsOfGyul.Domain.Zones;

// Works out a town's capacity; an interface so the CapacityCalculation hook can wrap it later.
public interface ICapacityCalculator
{
    int Calculate(BuildingZone buildings);
}
