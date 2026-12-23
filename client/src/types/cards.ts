import type { BuildingLevel, ResourceView } from './game'

// Mirrors of the server's catalog DTOs (server/src/TownsOfGyul.Api/Contracts/Cards).

export type CardCategory = 'Building' | 'Person' | 'Event'

export type Faction = 'Worker' | 'Scientist' | 'Religious' | 'Leader' | 'Merchant'

export type ResourceKind = 'Gold' | 'Common' | 'Rare'

// variable names the resource paid as X, if the cost has one.
export interface CostView {
  gold: number
  common: number
  rare: number
  variable: ResourceKind | null
}

// pending: the printed ability is not implemented yet (server seed, Phase 4).
export interface CardDefinitionView {
  id: string
  name: string
  townId: string | null
  category: CardCategory
  faction: Faction | null
  level: BuildingLevel | null
  capacityCost: number | null
  playCost: CostView | null
  production: ResourceView[] | null
  abilityText: string
  prerequisites: string[]
  pending: boolean
}

// The whole catalog, indexed for lookups while rendering.
export interface Catalog {
  towns: string[]
  cards: ReadonlyMap<string, CardDefinitionView>
}
