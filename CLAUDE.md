# Towns of G'yul

Two-player digital adaptation of a 1v1 tabletop card game: reveal buildings, staff them with
townsfolk, chain production into victory points, race to 50 VP or mill the opponent's deck to
nothing. Hot-seat in one browser first, then real-time over the network.

**Stack:** React + TypeScript (Vite) client · ASP.NET Core (.NET 10 LTS) server · SignalR added
later for realtime · xUnit for tests.

## Hard architectural constraint

`TownsOfGyul.Domain` must never reference ASP.NET Core. The API project translates between DTOs
and Domain objects — nothing in the Domain may know a web server exists. This is what keeps the
rules engine unit-testable with no server running, lets hot-seat and networked play share one
engine, and lets a future AI opponent just be another caller of the same actions.

Keep this file managable in order to avoid unnecessary context loading. This file can not be bigger
than 20 KB.

## Confirmed decisions

- **D1 — Repo root is this folder (`TOG/`).** `Rules.md`, `Cards/`, and `PLAN.md` live beside
  `client/` and `server/` in one repo.
- **D2 — Turn flow: strict alternation, one action per player.** Both players untap/draw at a
  shared Upkeep, then alternate single actions. A player who passes is out for the rest of the
  round and is skipped; the round ends when both have passed, then a shared Scoring phase runs.
- **D3 — Unlimited copies of a card are legal**, in both the building zone and the deck.
- **D4 — Split card source.** Markdown stays the authoring format for card *text*; a
  hand-authored JSON file holds the structured *effects*, keyed by card id. Merged at startup.
- **D5 — Town-specific and neutral cards.** Each player picks one town; towns are not exclusive
  (both players may pick the same one), and more towns will be added later. A town-specific card
  can only go in the building zone and deck of its own town; a neutral card can go in any town's.
  The MVP has only town-specific cards (`8th`, `Ice Tusk`). Neutral cards come later. Towns are
  data, not an enum: `CardDefinition.TownId` is the card's `Cards/` folder name (`null` = neutral),
  so a new town is a new folder with no Domain code change.

## Domain model decisions

See `server/src/TownsOfGyul.Domain/CLAUDE.md`.

## Open Rules Questions

A house-rules register — decide these deliberately rather than by whatever the code happens to do
first. Append anything newly discovered here rather than settling it ad hoc.

1. **Simultaneous 50 VP** — *Ruled:* if both players reach 50 VP in the same Scoring phase, the
   higher VP total wins; an exact tie is a draw. A VP win at Scoring always lands before a
   self-deck-out, because deck-out is only checked at the next Upkeep (Q4).
2. **Deck copy limits** — D3 says unlimited. Worth confirming there is no per-card cap, given
   `Hunter` self-limits to two in play (which implies no global rule exists).
3. **The "blocked" card state** — *Ruled:* a Blocked card produces no VP and does not count as
   "active" during this round's Scoring (`Blizzard`, `Fisher of dead fish`). It still produces
   resources, can be activated and gives capacity. The flag clears at the next Upkeep.
4. **Deck-out timing** — *Ruled:* only at the start of Upkeep. Mid-round milling (`Power of Ice`,
   `Irritating polution`, `Enterance of the Deep World`) never ends the game by itself; a player
   loses when their Upkeep draw fails. If both players fail at the same Upkeep, it is a draw.
5. **`Work harder`** — ability text is truncated mid-sentence ("Pay X common resource and all of
   your townfols from the Worker faction") and has no verb. Needs a ruling before it can be
   authored.
6. **`Hunter`'s self-limit** — *Ruled:* it blocks *playing* a third Hunter
   (`MaxCopiesInPlay(2)`); nothing is discarded.
7. **Prerequisites that aren't card names** — *Ruled:* `Irritating polution` now requires a
   Scientist townfolk with capacity cost 4 or higher, because townsfolk have no level. That rule
   and `Enhanced furnace`'s townfolk "whose name contains the word Engineer" can't be expressed as
   `Prerequisites` names, so each needs a `PlayRestriction` kind when the card is authored.
8. **Round-to-round defaults not in `Rules.md`** — *Default, pending a ruling:* (a) unspent
   resources carry over between rounds; (b) the starting player opens every round's Activation
   phase; (c) players start the game with no resources and 0 VP.
9. **A building added from hand** — *Default, pending a ruling:* it enters the building zone
   face-down and must be revealed (constructed) like any other; a replaced building goes to the
   discard pile. Prerequisites are checked when a building is revealed, counting townsfolk and
   face-up buildings.
10. **Activating a card with both production and an ability** — *Default, pending a ruling:* one
   activation gives the printed production *and* runs its activated abilities (paying their
   activation costs). An event stays in play only if one of its effects lasts `WhileInPlay`;
   otherwise it goes to the discard pile after resolving.
11. **`Engineer`'s discount** ("Reduce the building cost of a selected building X") — *Default,
   pending a ruling:* the selected face-down building's reveal cost is X resources lower for the
   rest of this round, taken from gold first, then common, then rare. `Trading burrow` copies the
   target's production *through* the production hook (a suppressed building gives nothing).
12. **No reachable gold in the current card pool** — *Found in Phase 3.4, needs a ruling:* every
   gold source costs gold to get (drill house and trading post are level II, revealed with gold;
   wanderer merchant's play cost has 1 gold). Players start with nothing (Q8c), and level I
   buildings and free persons produce only common. Every VP source sits behind gold, so every
   game ends in a deck-out draw at 0 VP. Candidates: a starting gold amount, a level I gold
   producer, or a common → gold exchange. Check with the `client/src/e2e` play-through.

## Coding Conventions

Formatting — indentation, brace style, line endings, `var` usage — is already governed by
`.editorconfig` (4-space C#/general, 2-space JS/TS/JSON/CSS, LF endings, Allman braces). Don't
restate formatting rules here; this section is for conventions `.editorconfig` can't express.

- Every suggestion should based on the SOLID principles.
- Do not use one liner expressions.
- Use only short and talkative comments.

## Repo map

```
TOG/
├── CLAUDE.md                            # this file — always loaded
├── Cards/                                # card text authoring source — see Cards/CLAUDE.md
│   ├── 8th/                              # rival town (spans all 5 factions)
│   └── Ice Tusk/                         # rival town (spans all 5 factions)
├── Rules.md                              # tabletop rules this implements
├── README.md                             # public project pitch/stack/roadmap
├── PLAN.md                               # gitignored phase-by-phase build roadmap (scratch)
├── client/                               # Vite + React + TS — see client/CLAUDE.md
│   └── src/{api,components,hooks,state,types}/
└── server/                               # TownsOfGyul.sln
    ├── src/
    │   ├── TownsOfGyul.Domain/           # pure C# rules engine, zero web deps
    │   ├── TownsOfGyul.CardData/         # seed JSON + catalog loader — see its CLAUDE.md
    │   └── TownsOfGyul.Api/              # Web API over the engine — see its CLAUDE.md
    ├── tools/
    │   └── TownsOfGyul.CardConverter/    # Cards/*.md -> Seed/cards.text.json
    └── tests/
        ├── TownsOfGyul.Domain.Tests/
        ├── TownsOfGyul.CardData.Tests/   # catalog integrity, parser, seed-driven game
        └── TownsOfGyul.Api.IntegrationTests/  # WebApplicationFactory: wiring + redaction
```

## Future CLAUDE.md checklist

Add these as each folder is scaffolded (phases per `PLAN.md` §4) — don't pre-create them empty:

| Folder | Add CLAUDE.md at | Covers |
|---|---|---|
| `client/` | Phase 0 | React/TS conventions, component/hook/state patterns |
