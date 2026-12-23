import { useCallback, useEffect, useState } from 'react'
import { fetchGame, fetchOptions, postAction } from '../api/gameClient'
import { ApiError, errorMessage } from '../api/http'
import type { ActionRequest, GameView, PlayerId } from '../types/game'
import type { ActionOptionView } from '../types/options'
import type { Remote } from '../types/remote'

// The view from one seat plus what that seat could do now (empty for a spectator).
export interface SeatedGame {
  view: GameView
  options: ActionOptionView[]
}

// What sending an action led to; a rejection carries the engine's reason.
export type ActResult =
  | { kind: 'accepted'; view: GameView }
  | { kind: 'rejected'; reason: string }

export interface GameHandle {
  game: Remote<SeatedGame>
  act: (action: ActionRequest) => Promise<ActResult>
}

// A loaded game remembers which game and seat it belongs to.
interface Loaded {
  key: string
  game: Remote<SeatedGame>
}

async function load(gameId: string, seat: PlayerId | null, signal?: AbortSignal): Promise<SeatedGame> {
  if (seat === null) {
    const view = await fetchGame(gameId, null, signal)
    return { view, options: [] }
  }

  const [view, options] = await Promise.all([fetchGame(gameId, seat, signal), fetchOptions(gameId, seat, signal)])
  return { view, options: options.options }
}

// One game seen from one seat (null = spectator). Reloads whenever the seat changes.
// A game loaded for another seat counts as loading, so hot-seat play can never show
// the previous player's hand, not even for one render.
export function useGame(gameId: string, seat: PlayerId | null): GameHandle {
  const key = `${gameId}|${seat ?? 'spectator'}`
  const [loaded, setLoaded] = useState<Loaded>({ key: '', game: { kind: 'loading' } })

  useEffect(() => {
    const controller = new AbortController()

    load(gameId, seat, controller.signal)
      .then((value) => {
        setLoaded({ key, game: { kind: 'ready', value } })
      })
      .catch((error: unknown) => {
        if (controller.signal.aborted) {
          return
        }
        setLoaded({ key, game: { kind: 'error', message: errorMessage(error) } })
      })

    return () => {
      controller.abort()
    }
  }, [gameId, seat, key])

  let game: Remote<SeatedGame> = { kind: 'loading' }
  if (loaded.key === key) {
    game = loaded.game
  }

  const act = useCallback(
    async (action: ActionRequest): Promise<ActResult> => {
      let updated: GameView
      try {
        updated = await postAction(gameId, action)
      } catch (error: unknown) {
        if (error instanceof ApiError && error.status === 422) {
          return { kind: 'rejected', reason: error.message }
        }
        throw error
      }

      // The answer is the actor's view; only show it if that is the seat on screen.
      if (updated.viewer === seat && seat !== null) {
        const options = await fetchOptions(gameId, seat)
        setLoaded({ key, game: { kind: 'ready', value: { view: updated, options: options.options } } })
      }
      return { kind: 'accepted', view: updated }
    },
    [gameId, seat, key],
  )

  return { game, act }
}
