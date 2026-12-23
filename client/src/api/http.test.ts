import { describe, expect, it, vi } from 'vitest'
import { stubFetch } from '../test/fakeServer'
import { ApiError, getJson, postJson } from './http'

describe('http helpers', () => {
  it('returns the parsed body on success', async () => {
    stubFetch([{ method: 'GET', path: '/api/towns', body: ['8th', 'Ice Tusk'] }])

    await expect(getJson<string[]>('/api/towns')).resolves.toEqual(['8th', 'Ice Tusk'])
  })

  it('posts JSON with a content type', async () => {
    const calls = stubFetch([{ method: 'POST', path: '/api/games', status: 201, body: { gameId: 'g-1' } }])

    await postJson('/api/games', { seed: 1 })

    expect(calls[0]).toEqual({ method: 'POST', url: '/api/games', body: { seed: 1 } })
  })

  it("turns a rejected action into an ApiError carrying the engine's reason", async () => {
    stubFetch([{ method: 'POST', path: '/x', status: 422, body: { title: 'Action rejected', detail: 'It is not your turn.' } }])

    const error = await postJson('/x', {}).catch((caught: unknown) => caught)

    expect(error).toBeInstanceOf(ApiError)
    expect((error as ApiError).status).toBe(422)
    expect((error as ApiError).message).toBe('It is not your turn.')
  })

  it('collects every validation message of a 400', async () => {
    const body = { title: 'One or more validation errors occurred.', errors: { setup: ['Player one: bad town.', 'Player two: bad deck.'] } }
    stubFetch([{ method: 'POST', path: '/api/games', status: 400, body }])

    const error = (await postJson('/api/games', {}).catch((caught: unknown) => caught)) as ApiError

    expect(error.problems).toEqual(['Player one: bad town.', 'Player two: bad deck.'])
    expect(error.message).toBe('Player one: bad town.')
  })

  it('falls back to the status when the body is not JSON', async () => {
    vi.stubGlobal('fetch', vi.fn(async () => new Response('Bad Gateway', { status: 502 })))

    const error = (await getJson('/api/towns').catch((caught: unknown) => caught)) as ApiError

    expect(error.status).toBe(502)
    expect(error.message).toBe('Request failed (HTTP 502)')
  })
})
