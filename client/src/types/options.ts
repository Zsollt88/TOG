import type { ResourceKind } from './cards'
import type { PlayerId, ResourceView } from './game'

// Mirrors of the server's options DTOs (Contracts/Games/ActionOptionsView.cs).

export type ActionKind = 'KeepHand' | 'Mulligan' | 'Pass' | 'Activate' | 'Reveal' | 'Place' | 'Play'

export type TargetCountKind = 'Exactly' | 'EqualsX' | 'UpTo'

// Pick exactly `count` cards, (UpTo) none to `count`, or (EqualsX) as many as the chosen X, among legalTargetIds.
export interface TargetChoiceView {
  countKind: TargetCountKind
  count: number
  owner: 'Self' | 'Opponent'
  legalTargetIds: string[]
}

// One thing the seat could do now, already dry-run by the engine.
// resourceChoices is filled when the player names one resource; chosenOption is its index.
// reason is the engine's own refusal when available is false.
export interface ActionOptionView {
  kind: ActionKind
  cardId: string | null
  replacedBuildingId: string | null
  cost: ResourceView
  xResource: ResourceKind | null
  maxX: number
  productionOptionCount: number
  resourceChoices: ResourceKind[]
  targets: TargetChoiceView | null
  available: boolean
  reason: string | null
}

export interface ActionOptionsView {
  gameId: string
  seat: PlayerId
  options: ActionOptionView[]
}
