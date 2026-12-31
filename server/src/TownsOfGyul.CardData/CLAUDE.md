# TownsOfGyul.CardData — seed authoring and merge

Two seed files, merged at startup into one `SeedCardCatalog` (D4). Both are embedded resources.

| File | Source | Edit by hand? |
|---|---|---|
| `Seed/cards.text.json` | generated from `Cards/*/*.md` | **No** — edit the Markdown, then run the converter |
| `Seed/cards.effects.json` | hand-authored, keyed by card id | Yes |

```bash
dotnet run --project server/tools/TownsOfGyul.CardConverter            # regenerate cards.text.json
dotnet run --project server/tools/TownsOfGyul.CardConverter -- --check # exit 1 if stale
```

A test (`Committed_card_text_matches_the_markdown`) fails when the JSON is stale.

## Ids and references

- A card id is its printed name in lower case (`"Trading burrow"` → `"trading burrow"`).
- `prerequisites` hold card **names** (matched case-insensitively). A name listed twice needs two
  copies in play.
- `filter.definitionId` holds a card **id**.

## `cards.effects.json` entry shape (comments here are annotation only — the real file is plain JSON)

```jsonc
"engineer": {
  "prerequisites": [],             // optional
  "restrictions": [{ "type": "MaxCopiesInPlay", "limit": 2 }],   // optional
  "effects": [{ "trigger": "OnActivate", "duration": "ThisRound",
                "activationCost": { "variable": "Gold" },
                "action": { "type": "ModifyCost" },
                "target": { "owner": "Self", "filter": { "category": "Building", "state": "FaceDown" },
                            "selection": "PlayerChosen", "count": { "kind": "Exactly", "number": 1 } } }],
  "pending": false                 // true = printed ability not authored yet (Phase 4)
}
```

- Enum values are the C# names (`"II"`, `"OnActivate"`, `"PlayerChosen"`). Unknown fields fail.
- `action.type` is one of the `ActionEntry` subtypes in `Rules/ActionEntry.cs`. A new Domain verb
  needs a new subtype there and a case in `RulesMapper`.
- `count.kind` is `Exactly`, `UpTo` (optional picks), `EqualsX` (player-chosen) or `All` (automatic).
- Filters also take `nameContains`, `minCapacityCost` and `produces` (a printed yield of that resource).
- Every authored card has a behaviour test on the shipped seed: `EighthCardTests` / `IceTuskCardTests`,
  using the `CardTable` helper. Add one with each new card.
- A card that prints an ability must have effects **or** `"pending": true`. A pending card plays as
  if it had no ability. Its expressible prerequisites and restrictions are still wired.

## Fail-fast validation (`SeedValidator`)

It collects every problem, then throws one `CardCatalogException` listing all of them:
a missing or orphan entry, a duplicate id, an unresolved prerequisite or `definitionId`, an
unauthored ability that isn't pending, and any Domain constructor that rejects the combination.

## Layout

`Markdown/` parses the authoring format · `Text/` holds printed-text DTOs · `Rules/` holds
hand-authored DTOs + `RulesMapper` · `Catalog/` merges and validates · `Presets/` holds legal ready-made
setups per town. The seed DTOs are separate from the Domain records on purpose, so the JSON shape
can change without touching the engine.
