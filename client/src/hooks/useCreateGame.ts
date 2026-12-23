import { useCallback, useState } from 'react'
import { createGame } from '../api/gameClient'
import { ApiError, errorMessage } from '../api/http'
import type { CreateGameRequest } from '../types/game'

export type CreateGameState =
  | { kind: 'idle' }
  | { kind: 'submitting' }
  | { kind: 'failed'; problems: string[] }

export interface CreateGameHandle {
  state: CreateGameState
  // Resolves to the new game's id, or null when the server refused the setup.
  create: (request: CreateGameRequest) => Promise<string | null>
}

export function useCreateGame(): CreateGameHandle {
  const [state, setState] = useState<CreateGameState>({ kind: 'idle' })

  const create = useCallback(async (request: CreateGameRequest): Promise<string | null> => {
    setState({ kind: 'submitting' })
    try {
      const gameId = await createGame(request)
      setState({ kind: 'idle' })
      return gameId
    } catch (error: unknown) {
      setState({ kind: 'failed', problems: problemsOf(error) })
      return null
    }
  }, [])

  return { state, create }
}

// A 400 lists every setup problem; anything else is a single message.
function problemsOf(error: unknown): string[] {
  if (error instanceof ApiError && error.problems.length > 0) {
    return error.problems
  }

  return [errorMessage(error)]
}
