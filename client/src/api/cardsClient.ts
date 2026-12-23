import type { CardDefinitionView } from '../types/cards'
import { getJson } from './http'

// The static catalog: /api/cards and /api/towns.

export async function fetchCards(signal?: AbortSignal): Promise<CardDefinitionView[]> {
  return getJson<CardDefinitionView[]>('/api/cards', signal)
}

export async function fetchTowns(signal?: AbortSignal): Promise<string[]> {
  return getJson<string[]>('/api/towns', signal)
}
