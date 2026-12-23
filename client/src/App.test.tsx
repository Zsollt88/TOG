import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it } from 'vitest'
import App from './App'
import { card, gameView, stubFetch } from './test/fakeServer'

const catalogRoutes = [
  { method: 'GET' as const, path: '/api/health', body: { status: 'ok', serverTimeUtc: '2026-12-23T00:00:00Z' } },
  { method: 'GET' as const, path: '/api/towns', body: ['8th', 'Ice Tusk'] },
  { method: 'GET' as const, path: '/api/cards', body: [card('furnace')] },
]

describe('App', () => {
  it('starts a game with the chosen towns and shows it', async () => {
    const calls = stubFetch([
      ...catalogRoutes,
      { method: 'POST', path: '/api/games', status: 201, body: { gameId: 'g-1' } },
      { method: 'GET', path: '/api/games/g-1', body: gameView() },
    ])
    const user = userEvent.setup()
    render(<App />)

    await user.selectOptions(await screen.findByLabelText("Player one's town"), 'Ice Tusk')
    await user.click(screen.getByLabelText('Player two'))
    await user.click(screen.getByRole('button', { name: 'Start game' }))

    expect(await screen.findByRole('navigation', { name: 'Turn phase' })).toHaveTextContent('Round 0')
    const created = calls.find((call) => call.method === 'POST')
    expect(created?.body).toEqual({ playerOne: { townId: 'Ice Tusk' }, playerTwo: { townId: 'Ice Tusk' }, startingPlayer: 'Two' })
  })

  it('lists every setup problem the server reports', async () => {
    const problems = { errors: { setup: ['Player one: unknown town.', 'Player two: unknown town.'] } }
    stubFetch([...catalogRoutes, { method: 'POST', path: '/api/games', status: 400, body: problems }])
    const user = userEvent.setup()
    render(<App />)

    await user.click(await screen.findByRole('button', { name: 'Start game' }))

    const alert = await screen.findByRole('alert')
    expect(alert).toHaveTextContent('Player one: unknown town.')
    expect(alert).toHaveTextContent('Player two: unknown town.')
  })

  it('says so when the catalog cannot be loaded', async () => {
    stubFetch([{ method: 'GET', path: '/api/health', body: { status: 'ok', serverTimeUtc: 'now' } }])

    render(<App />)

    expect(await screen.findByRole('alert')).toHaveTextContent("Couldn't load the card catalog")
  })

  it('goes back to the new-game screen when leaving', async () => {
    stubFetch([
      ...catalogRoutes,
      { method: 'POST', path: '/api/games', status: 201, body: { gameId: 'g-1' } },
      { method: 'GET', path: '/api/games/g-1', body: gameView() },
    ])
    const user = userEvent.setup()
    render(<App />)
    await user.click(await screen.findByRole('button', { name: 'Start game' }))

    await user.click(await screen.findByRole('button', { name: 'Leave game' }))

    expect(screen.getByRole('button', { name: 'Start game' })).toBeInTheDocument()
  })

  it('reloads the board for the seat chosen in "View as"', async () => {
    const calls = stubFetch([
      ...catalogRoutes,
      { method: 'POST', path: '/api/games', status: 201, body: { gameId: 'g-1' } },
      { method: 'GET', path: '/api/games/g-1', body: gameView() },
      { method: 'GET', path: '/api/games/g-1?seat=Two', body: gameView({ viewer: 'Two' }) },
    ])
    const user = userEvent.setup()
    render(<App />)
    await user.click(await screen.findByRole('button', { name: 'Start game' }))

    await user.selectOptions(await screen.findByLabelText('View as'), 'Two')

    expect(await screen.findByText(/\(you\)/)).toHaveTextContent('Player two')
    expect(calls.some((call) => call.url === '/api/games/g-1?seat=Two')).toBe(true)
  })
})
