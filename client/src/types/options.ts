import type { ResourceKind } from './cards'
import type { PlayerId, ResourceView } from './game'

// Mirrors of the server's options DTOs (Contracts/Games/ActionOptionsView.cs).

export type ActionKind = 'KeepHand' | 'Mulligan' | 'Pass' | 'Activate' | 'Reveal' | 'Place' | 'Play'

export type TargetCountKind = 'Exactly' | 'EqualsX'

// Pick exactly `count` cards, or (EqualsX) as many as the chosen X, among legalTargetIds.
export interface TargetChoiceView {
  countKind: TargetCountKind
  count: number
  owner: 'Self' | 'Opponent'
  legalTargetIds: string[]
}

// One thing the seat could do now, already dry-run by the engine.
// reason is the engine's own refusal when available is false.
export interface ActionOptionView {
  kind: ActionKind
  cardId: string | null
  replacedBuildingId: string | null
  cost: ResourceView
  xResource: ResourceKind | null
  maxX: number
  productionOptionCount: number
  targets: TargetChoiceView | null
  available: boolean
  reason: string | null
}

export interface ActionOptionsView {
  gameId: string
  seat: PlayerId
  options: ActionOptionView[]
}
