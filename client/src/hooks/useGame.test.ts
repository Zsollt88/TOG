import { act, renderHook, waitFor } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { gameView, stubFetch } from '../test/fakeServer'
import { useGame } from './useGame'

describe('useGame', () => {
  it('loads the view for the seat', async () => {
    stubFetch([{ method: 'GET', path: '/api/games/g-1?seat=One', body: gameView({ viewer: 'One' }) }])

    const { result } = renderHook(() => useGame('g-1', 'One'))

    await waitFor(() => expect(result.current.view.kind).toBe('ready'))
  })

  it("reports a rejected action with the engine's reason instead of throwing", async () => {
    stubFetch([
      { method: 'GET', path: '/api/games/g-1?seat=Two', body: gameView({ viewer: 'Two' }) },
      { method: 'POST', path: '/api/games/g-1/actions', status: 422, body: { detail: 'It is not your turn.' } },
    ])
    const { result } = renderHook(() => useGame('g-1', 'Two'))
    await waitFor(() => expect(result.current.view.kind).toBe('ready'))

    let outcome: unknown
    await act(async () => {
      outcome = await result.current.act({ type: 'Pass', player: 'Two' })
    })

    expect(outcome).toEqual({ kind: 'rejected', reason: 'It is not your turn.' })
  })

  it('shows an accepted answer only when it is the seat on screen', async () => {
    stubFetch([
      { method: 'GET', path: '/api/games/g-1', body: gameView({ round: 0 }) },
      { method: 'POST', path: '/api/games/g-1/actions', body: gameView({ viewer: 'One', round: 1 }) },
    ])
    const { result } = renderHook(() => useGame('g-1', null))
    await waitFor(() => expect(result.current.view.kind).toBe('ready'))

    await act(async () => {
      await result.current.act({ type: 'KeepHand', player: 'One' })
    })

    // The spectator screen must not swap in player one's view, which holds their hand.
    const view = result.current.view
    expect(view.kind === 'ready' && view.value.viewer).toBe(null)
  })

  it("never shows the previous seat's view after the seat changes", async () => {
    stubFetch([
      { method: 'GET', path: '/api/games/g-1?seat=One', body: gameView({ viewer: 'One' }) },
      { method: 'GET', path: '/api/games/g-1?seat=Two', body: gameView({ viewer: 'Two' }) },
    ])
    const { result, rerender } = renderHook(({ seat }) => useGame('g-1', seat), { initialProps: { seat: 'One' as 'One' | 'Two' } })
    await waitFor(() => expect(result.current.view.kind).toBe('ready'))

    rerender({ seat: 'Two' })

    // Straight after the switch: loading, not player one's view.
    expect(result.current.view.kind).toBe('loading')
    await waitFor(() => expect(result.current.view.kind === 'ready' && result.current.view.value.viewer).toBe('Two'))
  })
})
