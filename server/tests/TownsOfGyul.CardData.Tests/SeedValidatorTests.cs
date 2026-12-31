using TownsOfGyul.CardData.Catalog;
using TownsOfGyul.CardData.Tests.Support;

namespace TownsOfGyul.CardData.Tests;

// Fail-fast validation: every inconsistency between the two seed files is reported.
public sealed class SeedValidatorTests
{
    [Fact]
    public void A_consistent_seed_loads()
    {
        SeedCardCatalog catalog = CardCatalogLoader.Load(SeedBuilder.OneEvent, SeedBuilder.BoomRules);

        Assert.Single(catalog.All);
        Assert.Single(catalog.Get("boom").Effects);
        Assert.False(catalog.IsPending("boom"));
    }

    [Fact]
    public void A_card_without_rules_entry_is_rejected()
    {
        CardCatalogException error = Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(SeedBuilder.OneEvent, "{}"));

        Assert.Contains(error.Errors, message => message.Contains("'boom' has no entry"));
    }

    [Fact]
    public void A_rules_entry_without_card_is_rejected()
    {
        string rules = """{ "boom": { "pending": true }, "ghost": {} }""";

        CardCatalogException error = Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(SeedBuilder.OneEvent, rules));

        Assert.Contains(error.Errors, message => message.Contains("'ghost'"));
    }

    [Fact]
    public void An_unauthored_ability_must_be_marked_pending()
    {
        CardCatalogException error = Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(SeedBuilder.OneEvent, """{ "boom": {} }"""));

        Assert.Contains(error.Errors, message => message.Contains("mark it pending"));
    }

    [Fact]
    public void A_pending_card_is_loaded_and_reported_as_pending()
    {
        SeedCardCatalog catalog = CardCatalogLoader.Load(SeedBuilder.OneEvent, """{ "boom": { "pending": true } }""");

        Assert.True(catalog.IsPending("boom"));
        Assert.Empty(catalog.Get("boom").Effects);
    }

    [Fact]
    public void An_unresolved_prerequisite_is_rejected()
    {
        string rules = """{ "boom": { "pending": true, "prerequisites": ["Nobody"] } }""";

        CardCatalogException error = Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(SeedBuilder.OneEvent, rules));

        Assert.Contains(error.Errors, message => message.Contains("requires 'Nobody'"));
    }

    [Fact]
    public void A_filter_naming_an_unknown_card_id_is_rejected()
    {
        string rules = """
            { "boom": { "effects": [{ "trigger": "OnPlay", "duration": "ThisRound", "action": { "type": "SetStatus", "status": "Blocked" },
              "target": { "owner": "Self", "filter": { "definitionId": "hunterr" }, "selection": "Automatic", "count": { "kind": "All" } } }] } }
            """;

        CardCatalogException error = Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(SeedBuilder.OneEvent, rules));

        Assert.Contains(error.Errors, message => message.Contains("'hunterr'"));
    }

    [Fact]
    public void A_restriction_naming_an_unknown_card_id_is_rejected()
    {
        string rules = """
            { "boom": { "pending": true, "restrictions": [{ "type": "RequiresInPlay", "filter": { "definitionId": "ghost" } }] } }
            """;

        CardCatalogException error = Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(SeedBuilder.OneEvent, rules));

        Assert.Contains(error.Errors, message => message.Contains("'ghost'"));
    }

    [Fact]
    public void A_bonus_change_without_a_bonus_is_rejected()
    {
        string rules = """
            { "boom": { "effects": [{ "trigger": "OnPlay", "duration": "ThisRound",
              "action": { "type": "ModifyProduction", "owner": "Self", "filter": {}, "modification": "AddBonus" } }] } }
            """;

        CardCatalogException error = Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(SeedBuilder.OneEvent, rules));

        Assert.Contains(error.Errors, message => message.StartsWith("'boom' can't be built"));
    }

    [Fact]
    public void A_typo_in_a_field_name_is_rejected()
    {
        string rules = """{ "boom": { "pending": true, "prerequisite": ["Boom"] } }""";

        CardCatalogException error = Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(SeedBuilder.OneEvent, rules));

        Assert.Contains(error.Errors, message => message.Contains("prerequisite"));
    }

    [Fact]
    public void An_unknown_effect_verb_is_rejected()
    {
        string rules = """{ "boom": { "effects": [{ "trigger": "OnPlay", "duration": "Instant", "action": { "type": "Explode" } }] } }""";

        Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(SeedBuilder.OneEvent, rules));
    }

    // The Domain's own invariants still apply: an automatic target can't pick "exactly one".
    [Fact]
    public void A_combination_the_domain_forbids_is_reported_with_the_card_id()
    {
        string rules = """
            { "boom": { "effects": [{ "trigger": "OnPlay", "duration": "ThisRound", "action": { "type": "SetStatus", "status": "Blocked" },
              "target": { "owner": "Self", "filter": {}, "selection": "Automatic", "count": { "kind": "Exactly", "number": 1 } } }] } }
            """;

        CardCatalogException error = Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(SeedBuilder.OneEvent, rules));

        Assert.Contains(error.Errors, message => message.StartsWith("'boom' can't be built"));
    }

    [Fact]
    public void Duplicate_printed_ids_are_rejected()
    {
        string texts = """
            [{ "id": "boom", "name": "Boom", "category": "Event", "abilityText": "" },
             { "id": "boom", "name": "Boom", "category": "Event", "abilityText": "" }]
            """;

        CardCatalogException error = Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(texts, """{ "boom": {} }"""));

        Assert.Contains(error.Errors, message => message.Contains("more than once"));
    }

    [Fact]
    public void Every_problem_is_reported_at_once()
    {
        string rules = """{ "boom": { "prerequisites": ["Nobody"] }, "ghost": {} }""";

        CardCatalogException error = Assert.Throws<CardCatalogException>(() => CardCatalogLoader.Load(SeedBuilder.OneEvent, rules));

        Assert.True(error.Errors.Count >= 3, string.Join(" | ", error.Errors));
    }
}
