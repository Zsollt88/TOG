namespace TownsOfGyul.CardData.Tests.Support;

// Tiny hand-written seed files for validator tests.
public static class SeedBuilder
{
    public const string OneEvent = """
        [{ "id": "boom", "name": "Boom", "townId": "8th", "category": "Event", "cost": { "gold": 1 }, "abilityText": "Gain 1 gold." }]
        """;

    public const string BoomRules = """
        { "boom": { "effects": [{ "trigger": "OnPlay", "duration": "Instant", "action": { "type": "GainResource", "amount": { "gold": 1 } } }] } }
        """;
}
