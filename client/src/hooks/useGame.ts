import { useCallback, useEffect, useState } from 'react'
import { fetchGame, postAction } from '../api/gameClient'
import { ApiError, errorMessage } from '../api/http'
import type { ActionRequest, GameView, PlayerId } from '../types/game'
import type { Remote } from '../types/remote'

// What sending an action led to; a rejection carries the engine's reason.
export type ActResult =
  | { kind: 'accepted'; view: GameView }
  | { kind: 'rejected'; reason: string }

export interface GameHandle {
  view: Remote<GameView>
  act: (action: ActionRequest) => Promise<ActResult>
}

// A loaded view remembers which game and seat it belongs to.
interface Loaded {
  key: string
  view: Remote<GameView>
}

// One game seen from one seat (null = spectator). Reloads whenever the seat changes.
// A view loaded for another seat counts as loading, so hot-seat play can never show
// the previous player's hand, not even for one render.
export function useGame(gameId: string, seat: PlayerId | null): GameHandle {
  const key = `${gameId}|${seat ?? 'spectator'}`
  const [loaded, setLoaded] = useState<Loaded>({ key: '', view: { kind: 'loading' } })

  useEffect(() => {
    const controller = new AbortController()

    fetchGame(gameId, seat, controller.signal)
      .then((value) => {
        setLoaded({ key, view: { kind: 'ready', value } })
      })
      .catch((error: unknown) => {
        if (controller.signal.aborted) {
          return
        }
        setLoaded({ key, view: { kind: 'error', message: errorMessage(error) } })
      })

    return () => {
      controller.abort()
    }
  }, [gameId, seat, key])

  let view: Remote<GameView> = { kind: 'loading' }
  if (loaded.key === key) {
    view = loaded.view
  }

  const act = useCallback(
    async (action: ActionRequest): Promise<ActResult> => {
      try {
        const updated = await postAction(gameId, action)
        // The answer is the actor's view; only show it if that is the seat on screen.
        if (updated.viewer === seat) {
          setLoaded({ key, view: { kind: 'ready', value: updated } })
        }
        return { kind: 'accepted', view: updated }
      } catch (error: unknown) {
        if (error instanceof ApiError && error.status === 422) {
          return { kind: 'rejected', reason: error.message }
        }
        throw error
      }
    },
    [gameId, seat, key],
  )

  return { view, act }
}
