# TownsOfGyul.Api — HTTP edge over the engine

The API translates between DTOs and Domain objects; it holds **no game rules**. A rule check
belongs in a Domain handler, never in a controller or `GameService`.

## Endpoints (all under `/api`)

| Method | Route | Answer |
|---|---|---|
| GET | `/health` | liveness |
| GET | `/towns` | town ids |
| GET | `/cards[?town=]`, `/cards/{id}` | printed card text, cost, production, `pending` |
| POST | `/games` | 201 + `{ gameId }`; 400 lists every setup problem |
| GET | `/games/{id}[?seat=One\|Two]` | `GameView` for that seat; no seat = spectator |
| POST | `/games/{id}/actions` | 200 + the **actor's** `GameView`; 422 + engine reason; 404 |
| GET | `/games/{id}/options?seat=One\|Two` | `ActionOptionsView`: every option for that seat, dry-run by the engine (`available` + engine `reason`, cost, X, legal targets); seat required (400), 404 |

`/openapi/v1.json` (OpenAPI 3.1) and `/swagger` exist in Development only. Keep Swagger UI (`SwaggerPage.UiVersion`) at 5.36.0 or later: older releases show every int32 example as 1073741824.

## Layering

`Controllers/` (status codes only) → `Games/GameService` (use cases) → Domain `GameEngine`.
`GameOperationResult` is a closed set of cases the controller maps to HTTP. Add a case there
rather than throwing for an expected outcome.

## Conventions

- **Wire format:** camelCase properties, enums by their C# name (`"One"`, `"Activation"`, `"II"`),
  the same as the seed JSON, and strict numbers (`"5"` is rejected). It is defined once in
  `Json/ApiJsonOptions` and applied to **both** the MVC and the minimal-API (`ConfigureHttpJsonOptions`)
  options. The OpenAPI generator reads the latter, so setting only one makes the document lie
  (`OpenApiDocumentTests` guards this). Action bodies are polymorphic on `"type"` (`ActionRequest.cs`), and the
  discriminator may appear anywhere in the object. A new Domain action needs a new `ActionRequest`
  subtype and a case in `ActionRequestMapper`.
- **Redaction lives in one place: `GameViewFactory`.** A seat sees its own hand and its own
  face-down buildings. It never sees the other seat's (`hand: null`, `definitionId: null`) or anyone's
  deck order (counts only). Levels of face-down slots, discard piles and townsfolk are public. Any new
  field on `GameView` needs a redaction decision, and the raw-JSON test in
  `PlayerViewRedactionTests` guards the hand.
- **Multi-game from day one:** `IGameStore` (in memory, `ConcurrentDictionary`). `GameSession.Apply`
  serializes actions per game, so concurrent requests can't interleave read-modify-write.
- **Fail fast at startup:** the card seed loads before `Build()`. A broken seed stops the server and
  lists every error.
- Setups: send only `townId` to use `StarterPresets`, or send both `starterBuildings` and `deck`.
- `ISeedSource` picks the shuffle seed when the request has none. Tests replace it so runs repeat.

Phase 5 adds `Hubs/GameHub.cs`, which reuses `GameService` and `GameViewFactory` and swaps only the transport.

Options name the seat's hand cards, so only ask for the seat on screen. The Domain `ActionOption.Probe` action never goes on the wire (`ActionOptionsViewFactory`).
