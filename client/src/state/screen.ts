// Which screen the app shows; App switches on `kind` instead of using a router.
export type Screen =
  | { kind: 'new-game' }
  | { kind: 'playing'; gameId: string }
