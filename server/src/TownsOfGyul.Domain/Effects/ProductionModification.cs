namespace TownsOfGyul.Domain.Effects;

// How ModifyProduction changes a matching card's yield.
public enum ProductionModification
{
    // +Amount of every resource kind the card already produces (Fisher of dead fish).
    AddToEachProducedKind,

    // The card produces nothing (Delayed cargo).
    ProduceNothing,

    // +Bonus on top of whatever the card produces; a card that yields nothing stays at nothing.
    AddBonus,

    // +Bonus for each other matching card its owner has (Hunter's lodge).
    AddBonusPerOtherMatch,

    // Common resources come out as rare ones (Snow whisperer).
    ConvertCommonToRare
}
