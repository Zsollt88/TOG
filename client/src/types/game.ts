// Mirrors of the server's game DTOs (server/src/TownsOfGyul.Api/Contracts/Games).
// Enums travel as their C# names, so they are string unions here.

export type PlayerId = 'One' | 'Two'

export type TurnPhase = 'Setup' | 'Upkeep' | 'Activation' | 'Scoring' | 'GameOver'

export type GameEndReason = 'VictoryPoints' | 'DeckOut'

export type BuildingLevel = 'I' | 'II' | 'III'

export interface ResourceView {
  gold: number
  common: number
  rare: number
}

export interface CardView {
  instanceId: string
  definitionId: string
  isUsed: boolean
  isBlocked: boolean
}

// definitionId is null for the opponent's face-down building; the level is always public.
export interface BuildingView {
  instanceId: string
  definitionId: string | null
  level: BuildingLevel
  isFaceUp: boolean
  isUsed: boolean
  isBlocked: boolean
}

// hand is null unless this is the viewer's own seat; handCount is always public.
export interface PlayerView {
  id: PlayerId
  townId: string
  resources: ResourceView
  victoryPoints: number
  deckCount: number
  handCount: number
  hand: CardView[] | null
  discard: CardView[]
  buildings: BuildingView[]
  townsfolk: CardView[]
  hasPassed: boolean
  mulliganUsed: boolean
  isReady: boolean
}

export interface OutcomeView {
  winner: PlayerId | null
  reason: GameEndReason
  isDraw: boolean
}

// viewer is null for a spectator, who sees neither hand.
export interface GameView {
  gameId: string
  viewer: PlayerId | null
  round: number
  phase: TurnPhase
  startingPlayer: PlayerId
  activePlayer: PlayerId
  outcome: OutcomeView | null
  players: PlayerView[]
}

export interface StarterBuildingRequest {
  cardId: string
  faceUp: boolean
}

// Send only townId to play the town's ready-made preset.
export interface PlayerSetupRequest {
  townId: string
  starterBuildings?: StarterBuildingRequest[]
  deck?: string[]
}

export interface CreateGameRequest {
  playerOne: PlayerSetupRequest
  playerTwo: PlayerSetupRequest
  startingPlayer?: PlayerId
  seed?: number
}

export interface GameCreatedResponse {
  gameId: string
}

// Body of POST /api/games/{id}/actions, discriminated on `type` like the server's ActionRequest.
export type ActionRequest =
  | { type: 'KeepHand'; player: PlayerId }
  | { type: 'Mulligan'; player: PlayerId; returnedCardIds: string[] }
  | { type: 'Pass'; player: PlayerId }
  | { type: 'AddOrReplaceBuilding'; player: PlayerId; handCardId: string; replacedBuildingId?: string }
  | { type: 'RevealBuilding'; player: PlayerId; buildingId: string }
  | { type: 'ActivateCard'; player: PlayerId; cardId: string; chosenOption?: number; x?: number; targetIds?: string[] }
  | { type: 'PlayCard'; player: PlayerId; handCardId: string; chosenOption?: number; x?: number; targetIds?: string[] }
