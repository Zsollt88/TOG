import { render, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it } from 'vitest'
import { testCatalog } from '../test/catalog'
import { gameView, option, optionsView, player, stubFetch } from '../test/fakeServer'
import type { FakeRoute } from '../test/fakeServer'
import { GameScreen } from './GameScreen'

const catalog = testCatalog()
const engineer = { instanceId: 'h1', definitionId: 'engineer', isUsed: false, isBlocked: false }
const furnace = { instanceId: 'b1', definitionId: 'furnace', level: 'I' as const, isFaceUp: true, isUsed: false, isBlocked: false }

const setupSpectator = gameView({ startingPlayer: 'One' })
const setupOne = gameView({ viewer: 'One', players: [player('One', { hand: [engineer], handCount: 1 }), player('Two')] })
const oneReady = gameView({ viewer: 'One', players: [player('One', { hand: [engineer], handCount: 1, isReady: true }), player('Two')] })

const activationOne = gameView({
  viewer: 'One',
  phase: 'Activation',
  round: 1,
  activePlayer: 'One',
  players: [player('One', { hand: [engineer], handCount: 1, buildings: [furnace] }), player('Two', { handCount: 4 })],
})

function routes(extra: FakeRoute[]): FakeRoute[] {
  return [
    { method: 'GET', path: '/api/games/g-1', body: setupSpectator },
    ...extra,
  ]
}

describe('GameScreen hot-seat flow', () => {
  it('asks for the device before showing any hand', async () => {
    stubFetch(routes([]))

    render(<GameScreen gameId="g-1" catalog={catalog} onLeave={() => {}} />)

    expect(await screen.findByRole('region', { name: 'Pass the device' })).toHaveTextContent('player one')
    expect(screen.queryByRole('article')).toBeNull()
  })

  it('shows the opening hand, keeps it, then hands over to the other player', async () => {
    const calls = stubFetch(
      routes([
        { method: 'GET', path: '/api/games/g-1?seat=One', body: setupOne },
        { method: 'GET', path: '/api/games/g-1/options?seat=One', body: optionsView('One', [option('KeepHand'), option('Mulligan')]) },
        { method: 'POST', path: '/api/games/g-1/actions', body: oneReady },
      ]),
    )
    const user = userEvent.setup()
    render(<GameScreen gameId="g-1" catalog={catalog} onLeave={() => {}} />)

    await user.click(await screen.findByRole('button', { name: "I'm player one, show my hand" }))
    const hand = await screen.findByRole('region', { name: 'Opening hand' })
    expect(within(hand).getByRole('article', { name: 'Engineer' })).toBeInTheDocument()
    await user.click(screen.getByRole('button', { name: 'Keep hand' }))

    // Player one's hand is gone the moment the turn passes.
    expect(await screen.findByRole('region', { name: 'Pass the device' })).toHaveTextContent('player two')
    expect(screen.queryByRole('article', { name: 'Engineer' })).toBeNull()
    expect(calls.find((call) => call.method === 'POST')?.body).toEqual({ type: 'KeepHand', player: 'One' })
  })

  it('sends a mulligan with the ticked cards', async () => {
    const calls = stubFetch(
      routes([
        { method: 'GET', path: '/api/games/g-1?seat=One', body: setupOne },
        { method: 'GET', path: '/api/games/g-1/options?seat=One', body: optionsView('One', [option('KeepHand'), option('Mulligan')]) },
        { method: 'POST', path: '/api/games/g-1/actions', body: oneReady },
      ]),
    )
    const user = userEvent.setup()
    render(<GameScreen gameId="g-1" catalog={catalog} onLeave={() => {}} />)
    await user.click(await screen.findByRole('button', { name: "I'm player one, show my hand" }))

    await user.click(await screen.findByRole('checkbox'))
    await user.click(screen.getByRole('button', { name: 'Mulligan 1 card(s)' }))

    await screen.findByRole('region', { name: 'Pass the device' })
    expect(calls.find((call) => call.method === 'POST')?.body).toEqual({ type: 'Mulligan', player: 'One', returnedCardIds: ['h1'] })
  })

  describe('in the activation phase', () => {
    const activationRoutes = (options: ReturnType<typeof option>[], post?: FakeRoute) =>
      routes([
        { method: 'GET', path: '/api/games/g-1?seat=One', body: activationOne },
        { method: 'GET', path: '/api/games/g-1/options?seat=One', body: optionsView('One', options) },
        ...(post ? [post] : []),
      ])

    async function sitDown() {
      const user = userEvent.setup()
      // The spectator view says player one acts first in activation too.
      render(<GameScreen gameId="g-1" catalog={catalog} onLeave={() => {}} />)
      await user.click(await screen.findByRole('button', { name: "I'm player one, show my hand" }))
      await screen.findByRole('navigation', { name: 'Turn phase' })
      return user
    }

    it('activates a card in play', async () => {
      const calls = stubFetch(
        activationRoutes([option('Pass'), option('Activate', { cardId: 'b1' })], { method: 'POST', path: '/api/games/g-1/actions', body: activationOne }),
      )
      const user = await sitDown()

      await user.click(within(screen.getByRole('article', { name: 'Furnace' })).getByRole('button', { name: 'Activate' }))

      expect(calls.find((call) => call.method === 'POST')?.body).toEqual({
        type: 'ActivateCard',
        player: 'One',
        cardId: 'b1',
        chosenOption: 0,
        x: 0,
        targetIds: [],
      })
    })

    it("shows the engine's reason when an action is refused", async () => {
      stubFetch(
        activationRoutes([option('Pass')], { method: 'POST', path: '/api/games/g-1/actions', status: 422, body: { detail: 'It is not your turn.' } }),
      )
      const user = await sitDown()

      await user.click(screen.getByRole('button', { name: 'Pass' }))

      expect(await screen.findByRole('alert')).toHaveTextContent('It is not your turn.')
    })

    it('disables an unavailable option and explains why', async () => {
      stubFetch(activationRoutes([option('Play', { cardId: 'h1', cost: { gold: 2, common: 0, rare: 0 }, available: false, reason: 'You can not pay this cost.' })]))
      await sitDown()

      const play = within(screen.getByRole('article', { name: 'Engineer' })).getByRole('button', { name: 'Play (2 gold)' })

      expect(play).toBeDisabled()
      expect(play).toHaveAttribute('title', 'You can not pay this cost.')
    })

    it('holds back options that need a choice until targeting exists', async () => {
      stubFetch(activationRoutes([option('Activate', { cardId: 'b1', productionOptionCount: 2 })]))
      await sitDown()

      const activate = within(screen.getByRole('article', { name: 'Furnace' })).getByRole('button', { name: 'Activate' })

      expect(activate).toBeDisabled()
      expect(activate.getAttribute('title')).toContain('Phase 3.4')
    })

    it("never puts buttons on the opponent's cards", async () => {
      const withTheirs = { ...activationOne, players: [activationOne.players[0], player('Two', { buildings: [{ ...furnace, instanceId: 'b9' }] })] }
      stubFetch(
        routes([
          { method: 'GET', path: '/api/games/g-1?seat=One', body: withTheirs },
          { method: 'GET', path: '/api/games/g-1/options?seat=One', body: optionsView('One', [option('Activate', { cardId: 'b9' })]) },
        ]),
      )
      await sitDown()

      const theirs = screen.getByRole('region', { name: 'Player two' })
      expect(within(theirs).queryByRole('button')).toBeNull()
    })
  })
})
