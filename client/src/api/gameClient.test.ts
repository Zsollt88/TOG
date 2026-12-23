import { describe, expect, it } from 'vitest'
import { gameView, stubFetch } from '../test/fakeServer'
import { createGame, fetchGame, postAction } from './gameClient'

describe('gameClient', () => {
  it('creates a game and returns its id', async () => {
    const calls = stubFetch([{ method: 'POST', path: '/api/games', status: 201, body: { gameId: 'g-1' } }])

    const id = await createGame({ playerOne: { townId: '8th' }, playerTwo: { townId: 'Ice Tusk' } })

    expect(id).toBe('g-1')
    expect(calls[0].body).toEqual({ playerOne: { townId: '8th' }, playerTwo: { townId: 'Ice Tusk' } })
  })

  it('asks for a seat view only when a seat is given', async () => {
    const calls = stubFetch([
      { method: 'GET', path: '/api/games/g-1', body: gameView() },
      { method: 'GET', path: '/api/games/g-1?seat=Two', body: gameView({ viewer: 'Two' }) },
    ])

    await fetchGame('g-1', null)
    const seated = await fetchGame('g-1', 'Two')

    expect(calls.map((call) => call.url)).toEqual(['/api/games/g-1', '/api/games/g-1?seat=Two'])
    expect(seated.viewer).toBe('Two')
  })

  it('posts actions with their type discriminator', async () => {
    const calls = stubFetch([{ method: 'POST', path: '/api/games/g-1/actions', body: gameView({ viewer: 'One' }) }])

    await postAction('g-1', { type: 'KeepHand', player: 'One' })

    expect(calls[0].body).toEqual({ type: 'KeepHand', player: 'One' })
  })
})
