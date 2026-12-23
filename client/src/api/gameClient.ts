import type { ActionRequest, CreateGameRequest, GameCreatedResponse, GameView, PlayerId } from '../types/game'
import type { ActionOptionsView } from '../types/options'
import { getJson, postJson } from './http'

// The /api/games resource.
const gamesUrl = '/api/games'

export async function createGame(request: CreateGameRequest, signal?: AbortSignal): Promise<string> {
  const created = await postJson<GameCreatedResponse>(gamesUrl, request, signal)
  return created.gameId
}

// seat picks whose hidden information is shown; leave it out for a spectator view.
export async function fetchGame(gameId: string, seat: PlayerId | null, signal?: AbortSignal): Promise<GameView> {
  let url = `${gamesUrl}/${encodeURIComponent(gameId)}`
  if (seat !== null) {
    url += `?seat=${seat}`
  }

  return getJson<GameView>(url, signal)
}

// Answers with the acting player's view; a rejected action throws an ApiError (HTTP 422).
export async function postAction(gameId: string, action: ActionRequest, signal?: AbortSignal): Promise<GameView> {
  const url = `${gamesUrl}/${encodeURIComponent(gameId)}/actions`
  return postJson<GameView>(url, action, signal)
}

// What a seat could do now; only ask for the seat on screen, the answer names its hand cards.
export async function fetchOptions(gameId: string, seat: PlayerId, signal?: AbortSignal): Promise<ActionOptionsView> {
  const url = `${gamesUrl}/${encodeURIComponent(gameId)}/options?seat=${seat}`
  return getJson<ActionOptionsView>(url, signal)
}
