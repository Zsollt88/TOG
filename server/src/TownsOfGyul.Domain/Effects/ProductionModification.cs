namespace TownsOfGyul.Domain.Effects;

// How ModifyProduction changes a matching card's yield.
public enum ProductionModification
{
    // +Amount of every resource kind the card already produces (Fisher of dead fish).
    AddToEachProducedKind,

    // The card produces nothing (Delayed cargo).
    ProduceNothing
}
