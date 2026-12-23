# Cards/ — card text authoring source

Markdown here is the authoring format for card *text* (see `../CLAUDE.md` D4). The committed
converter emits `server/src/TownsOfGyul.CardData/Seed/cards.text.json` from these files; a
hand-authored `cards.effects.json` supplies the structured effects, keyed by card id. **After
editing a card, run** `dotnet run --project server/tools/TownsOfGyul.CardConverter` — a test fails
while the JSON is stale. See `../server/src/TownsOfGyul.CardData/CLAUDE.md`.

Two towns exist today, `8th/` and `Ice Tusk/` — rival towns, not factions; each spans all five
factions (Worker, Scientist, Religious, Leader, Merchant).

**The folder name is the town's `TownId`** (`../CLAUDE.md` D5). Adding a town means adding a folder;
renaming a folder renames the town, so don't do it casually. `Neutral/` is reserved for neutral cards
(post-MVP).

## Format

Each card is a `##Card Name##` header followed by `Field: value,` lines, one field per line, each
ending in one comma. Files are named `<Town>_Buildings.md`, `<Town>_Townsfolks.md` and
`<Town>_Events.md`; the suffix sets the card category.

| Field | Used by | Value |
|---|---|---|
| `Level` | buildings | `I`, `II` or `III` |
| `Capacity cost` | persons | whole number |
| `Gold`, `Common resource`, `Rare resource` | persons, events | whole number or `X` (at most one `X`) |
| `Faction` | buildings, persons | `Worker`, `Scientist`, `Religious`, `Leader`, `Merchant` |
| `Ability` | all | text, or `-` |
| `Produce` | buildings, persons | `-`, or terms like `2 common resources + 1 gold`; `/` separates OR-options; `X …` means the ability decides |

Buildings never print a cost: it is computed from game state. The converter rejects unknown fields,
so drift fails loudly instead of being silently dropped.

## Normalize toward these field names and spellings

These were normalized in Phase 2.1; keep to the canonical form on the left when adding cards:

| Canonical | Drifted variants seen in the files |
|---|---|
| `Gold` | `Gold cost:` |
| `Scientist` | `Scientiest` |
| `Religious` | `Religous` |
| `Townsfolks` | `Townfolks` (file names now agree: `<Town>_Townsfolks.md`) |
| `Captain` | `Captian` |

Ability prose still has typos (`townfolk`, `twonfloks`); fix them as you touch a card, and don't
invent a third spelling. Card **names** are ids — renaming one renames the card in
`cards.effects.json` too.

## Blocked on a ruling

Two cards can't be fully normalized yet because their text needs a decision first — see
`../CLAUDE.md` "Open Rules Questions" items 5 and 6:

- **`Work harder`** — ability text is truncated mid-sentence and has no verb.
- **`Hunter`** — its self-limit belongs in `PlayRestriction`, not as a parsed effect; don't encode
  it as an `Ability:` effect line.

## See also

- `../Rules.md` — the tabletop rules this card content implements.
- `../CLAUDE.md` — repo-wide architecture and coding conventions, relevant once this content
  starts feeding the C# converter/seed pipeline.
