# client/ — React + TypeScript (Vite)

## Layout

- `src/api/` — typed `fetch` wrappers, one file per server resource. Always relative `/api/...`
  URLs; the Vite dev proxy (`vite.config.ts`) forwards them to `http://localhost:5000`. Go through
  `http.ts` (`getJson`/`postJson`): every non-2xx becomes an `ApiError` whose `message` is the
  server's ProblemDetails `detail` (e.g. the engine's "It is not your turn.") and whose `problems`
  lists every validation message.
- `src/types/` — TS mirrors of server DTOs (camelCase, as ASP.NET Core serializes them) and
  UI state unions. Server enums arrive as their C# names, so they are string unions
  (`'One' | 'Two'`, `'I' | 'II' | 'III'`). `Remote<T>` is the shared loading/ready/error union.
- `src/hooks/` — data-fetching / stateful logic. Components never call `src/api/` directly.
- `src/components/` — presentational components; receive state via props.
- `src/components/board/` — the table: `Board` → `PhaseBar` + one `PlayerPanel` per seat (viewer at
  the bottom) → `BuildingZone` (by level), `CardRow` (townsfolk, discard, own hand), `Hand`.
  `CardTile` draws a card from its catalog definition; an undefined definition means hidden and
  renders as a back. `format.ts` holds the card-text formatting ("1 gold + X rare", "… or …").
- `src/state/` — app-wide client state and pure game helpers. `Screen` picks the screen (no router).
  `turn.ts` `seatToAct(view)`; `choice.ts` is the open choice (X, OR-production, picks) as pure
  functions, plus `lacksTargets`/`targetShortfall`; `options.ts` groups options by card and builds `ActionRequest`s
  from options only (never invent an action the options endpoint didn't offer).
- `src/components/actions/` — `CardActions` (buttons per card; refused options stay visible and
  disabled with the engine's reason as `title`), `MulliganPanel`, `TurnBar` (Pass + last refusal).
  The board takes them through its `renderActions(cardId)` slot, for the viewer's own cards only.
  `ChoicePanel` collects X and the production option or waived resource (both are `chosenOption`); targets are picked on the board through
  `TargetingContext` (`board/targeting.ts`), which makes legal cards on either side clickable.
- PLAN §3.3 playability: a hand card with no available option is greyed and ignores clicks
  (`.card:has(> .card-actions--unplayable)`). An ability refused for too few targets keeps a
  hoverable `aria-disabled` button with the red ✗ cursor and a `data-tooltip` shortfall.
- `src/e2e/playthrough.test.tsx` — opt-in full game through the real UI against a running server:
  `E2E_API=http://localhost:5000 npm test -- e2e` (`E2E_SEED`, `E2E_PASS` vary the bot). Skipped
  by plain `npm test`.
- `src/test/` — Vitest setup plus `fakeServer.ts` (a routed `fetch` stub that returns 404 for unknown
  routes, and DTO fixture builders). Tests sit beside their code as `*.test.ts(x)`.

## Conventions

- Model async UI state as a discriminated union on `kind` (see `types/health.ts`), not as
  separate `loading`/`error`/`data` booleans.
- Effects that fetch must abort on cleanup — StrictMode mounts twice in dev.
- Only display what the server's `GameView` sends; never reconstruct hidden info. `useGame` tags each
  loaded view with its `(gameId, seat)` and treats a mismatch as loading, so a seat switch can't
  flash the previous player's hand. Keep that property when changing it.
- Hot-seat: `GameScreen` shows `HandoverScreen` whenever `seatToAct(view)` is not the seat on
  screen, and only that screen; the seat changes only when the incoming player confirms.
- Hooks are the only callers of `src/api/`; a 422 from an action is a value (`ActResult`), not a throw.

## Commands

`npm run dev` · `npm run build` (typecheck + bundle) · `npm run lint` (oxlint) · `npm test` (Vitest,
jsdom) · `npm run test:watch`
