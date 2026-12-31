import { vi } from 'vitest'
import type { CardDefinitionView } from '../types/cards'
import type { GameView, PlayerView } from '../types/game'
import type { ActionOptionView, ActionOptionsView } from '../types/options'

// A fetch stub routing by method + path; unknown routes answer 404 so a typo fails loudly.
export interface FakeRoute {
  method: 'GET' | 'POST'
  path: string
  status?: number
  body: unknown
}

export function stubFetch(routes: FakeRoute[]) {
  const calls: { method: string; url: string; body: unknown }[] = []
  const fetchStub = vi.fn(async (input: RequestInfo | URL, init?: RequestInit) => {
    const url = String(input)
    const method = init?.method ?? 'GET'
    const body = init?.body ? JSON.parse(String(init.body)) : undefined
    calls.push({ method, url, body })
    const route = routes.find((candidate) => candidate.method === method && candidate.path === url)
    if (!route) {
      return jsonResponse(404, { title: 'Not Found', detail: `No fake route for ${method} ${url}` })
    }
    return jsonResponse(route.status ?? 200, route.body)
  })
  vi.stubGlobal('fetch', fetchStub)
  return calls
}

export function jsonResponse(status: number, body: unknown): Response {
  return new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } })
}

export function card(id: string, overrides: Partial<CardDefinitionView> = {}): CardDefinitionView {
  return {
    id,
    name: id,
    townId: '8th',
    category: 'Building',
    faction: 'Worker',
    level: 'I',
    capacityCost: null,
    playCost: null,
    production: null,
    abilityText: '',
    prerequisites: [],
    pending: false,
    ...overrides,
  }
}

export function player(id: 'One' | 'Two', overrides: Partial<PlayerView> = {}): PlayerView {
  return {
    id,
    townId: '8th',
    resources: { gold: 0, common: 0, rare: 0 },
    victoryPoints: 0,
    deckCount: 24,
    handCount: 6,
    hand: null,
    discard: [],
    buildings: [],
    townsfolk: [],
    hasPassed: false,
    mulliganUsed: false,
    isReady: false,
    ...overrides,
  }
}

export function gameView(overrides: Partial<GameView> = {}): GameView {
  return {
    gameId: 'g-1',
    viewer: null,
    round: 0,
    phase: 'Setup',
    startingPlayer: 'One',
    activePlayer: 'One',
    outcome: null,
    players: [player('One'), player('Two', { townId: 'Ice Tusk' })],
    ...overrides,
  }
}

export function option(kind: ActionOptionView['kind'], overrides: Partial<ActionOptionView> = {}): ActionOptionView {
  return {
    kind,
    cardId: null,
    replacedBuildingId: null,
    cost: { gold: 0, common: 0, rare: 0 },
    xResource: null,
    maxX: 0,
    productionOptionCount: 0,
    resourceChoices: [],
    targets: null,
    available: true,
    reason: null,
    ...overrides,
  }
}

export function optionsView(seat: 'One' | 'Two', options: ActionOptionView[]): ActionOptionsView {
  return { gameId: 'g-1', seat, options }
}
