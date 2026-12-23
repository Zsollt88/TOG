namespace TownsOfGyul.Domain.Hooks;

// The five places where card text may override a rule (the Golden Rule). Add no sixth ad hoc.
public enum HookPoint
{
    CostCalculation,
    ProductionCalculation,
    CapacityCalculation,
    ScoringCalculation,
    DrawStep
}
