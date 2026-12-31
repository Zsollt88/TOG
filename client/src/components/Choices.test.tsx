import { render, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { testCatalog } from '../test/catalog'
import { card, gameView, option, optionsView, player, stubFetch } from '../test/fakeServer'
import type { ActionOptionView } from '../types/options'
import { GameScreen } from './GameScreen'

const catalog = testCatalog([
  card('strike', { name: 'Strike', category: 'Event', level: null, playCost: { gold: 0, common: 0, rare: 0, variable: 'Gold' } }),
])

const burrow = { instanceId: 'b1', definitionId: 'alloy', level: 'II' as const, isFaceUp: true, isUsed: false, isBlocked: false }
const theirFurnace = { instanceId: 'b9', definitionId: 'furnace', level: 'I' as const, isFaceUp: true, isUsed: false, isBlocked: false }
const strike = { instanceId: 'h1', definitionId: 'strike', isUsed: false, isBlocked: false }
const engineer = { instanceId: 'h2', definitionId: 'engineer', isUsed: false, isBlocked: false }
const miner = (id: string) => ({ instanceId: id, definitionId: 'hunter', isUsed: false, isBlocked: false })

const activation = gameView({
  viewer: 'One',
  phase: 'Activation',
  round: 1,
  activePlayer: 'One',
  players: [
    player('One', { hand: [strike, engineer], handCount: 2, buildings: [burrow] }),
    player('Two', { buildings: [theirFurnace], townsfolk: [miner('t1'), miner('t2')] }),
  ],
})

function stub(options: ActionOptionView[]) {
  return stubFetch([
    { method: 'GET', path: '/api/games/g-1', body: gameView() },
    { method: 'GET', path: '/api/games/g-1?seat=One', body: activation },
    { method: 'GET', path: '/api/games/g-1/options?seat=One', body: optionsView('One', options) },
    { method: 'POST', path: '/api/games/g-1/actions', body: activation },
  ])
}

async function sitDown() {
  const user = userEvent.setup()
  render(<GameScreen gameId="g-1" catalog={catalog} onLeave={() => {}} />)
  await user.click(await screen.findByRole('button', { name: "I'm player one, show my hand" }))
  await screen.findByRole('navigation', { name: 'Turn phase' })
  return user
}

function posted(calls: { method: string; body: unknown }[]) {
  return calls.filter((call) => call.method === 'POST').map((call) => call.body)
}

describe('choices', () => {
  it('picks a target on the board before activating', async () => {
    const targets = { countKind: 'Exactly' as const, count: 1, owner: 'Opponent' as const, legalTargetIds: ['b9'] }
    const calls = stub([option('Activate', { cardId: 'b1', targets })])
    const user = await sitDown()

    await user.click(within(screen.getByRole('article', { name: 'Alloy' })).getByRole('button', { name: 'Activate' }))
    const confirm = screen.getByRole('button', { name: 'Confirm' })
    expect(confirm).toBeDisabled()

    const target = within(screen.getByRole('region', { name: 'Player two' })).getByRole('button', { name: 'Furnace' })
    await user.click(target)
    expect(target).toHaveAttribute('aria-pressed', 'true')
    await user.click(confirm)

    expect(posted(calls)).toEqual([{ type: 'ActivateCard', player: 'One', cardId: 'b1', chosenOption: 0, x: 0, targetIds: ['b9'] }])
  })

  it('pays X and picks as many targets as X', async () => {
    const targets = { countKind: 'EqualsX' as const, count: 0, owner: 'Opponent' as const, legalTargetIds: ['t1', 't2'] }
    const calls = stub([option('Play', { cardId: 'h1', xResource: 'Gold', maxX: 2, targets })])
    const user = await sitDown()

    await user.click(within(screen.getByRole('article', { name: 'Strike' })).getByRole('button', { name: 'Play (X gold)' }))
    const x = screen.getByRole('spinbutton')
    await user.clear(x)
    await user.type(x, '1')
    await user.click(within(screen.getByRole('region', { name: 'Player two' })).getAllByRole('button', { name: 'Hunter' })[1])
    await user.click(screen.getByRole('button', { name: 'Confirm' }))

    expect(posted(calls)).toEqual([{ type: 'PlayCard', player: 'One', handCardId: 'h1', chosenOption: 0, x: 1, targetIds: ['t2'] }])
  })

  it('names the resource a card waives', async () => {
    const targets = { countKind: 'Exactly' as const, count: 1, owner: 'Self' as const, legalTargetIds: ['b1'] }
    const calls = stub([option('Play', { cardId: 'h1', resourceChoices: ['Gold', 'Common', 'Rare'], targets })])
    const user = await sitDown()

    await user.click(within(screen.getByRole('article', { name: 'Strike' })).getByRole('button', { name: 'Play' }))
    await user.click(screen.getByRole('radio', { name: 'common' }))
    await user.click(within(screen.getByRole('region', { name: 'Player one' })).getByRole('button', { name: 'Alloy' }))
    await user.click(screen.getByRole('button', { name: 'Confirm' }))

    expect(posted(calls)).toEqual([{ type: 'PlayCard', player: 'One', handCardId: 'h1', chosenOption: 1, x: 0, targetIds: ['b1'] }])
  })

  it('confirms an optional target without a pick', async () => {
    const targets = { countKind: 'UpTo' as const, count: 1, owner: 'Opponent' as const, legalTargetIds: ['t1'] }
    const calls = stub([option('Activate', { cardId: 'b1', targets })])
    const user = await sitDown()

    await user.click(within(screen.getByRole('article', { name: 'Alloy' })).getByRole('button', { name: 'Activate' }))
    expect(screen.getByRole('status')).toHaveTextContent('Pick up to 1 target(s)')
    await user.click(screen.getByRole('button', { name: 'Confirm' }))

    expect(posted(calls)).toEqual([{ type: 'ActivateCard', player: 'One', cardId: 'b1', chosenOption: 0, x: 0, targetIds: [] }])
  })

  it('skips the question when an optional target has no candidates', async () => {
    const none = { countKind: 'UpTo' as const, count: 1, owner: 'Self' as const, legalTargetIds: [] }
    const calls = stub([option('Activate', { cardId: 'b1', targets: none })])
    const user = await sitDown()

    await user.click(within(screen.getByRole('article', { name: 'Alloy' })).getByRole('button', { name: 'Activate' }))

    expect(posted(calls)).toHaveLength(1)
  })

  it('chooses one of an OR-production', async () => {
    const calls = stub([option('Activate', { cardId: 'b1', productionOptionCount: 2 })])
    const user = await sitDown()

    await user.click(within(screen.getByRole('article', { name: 'Alloy' })).getByRole('button', { name: 'Activate' }))
    await user.click(screen.getByRole('radio', { name: '1 gold + 1 rare' }))
    await user.click(screen.getByRole('button', { name: 'Confirm' }))

    expect(posted(calls)).toEqual([{ type: 'ActivateCard', player: 'One', cardId: 'b1', chosenOption: 1, x: 0, targetIds: [] }])
  })

  it('cancels a choice without sending anything', async () => {
    const calls = stub([option('Activate', { cardId: 'b1', productionOptionCount: 2 }), option('Pass')])
    const user = await sitDown()

    await user.click(within(screen.getByRole('article', { name: 'Alloy' })).getByRole('button', { name: 'Activate' }))
    await user.click(screen.getByRole('button', { name: 'Cancel' }))

    expect(screen.queryByRole('region', { name: 'Make your choice' })).toBeNull()
    expect(screen.getByRole('button', { name: 'Pass' })).toBeInTheDocument()
    expect(posted(calls)).toEqual([])
  })

  it('marks an ability without enough targets with the red ✗ and a tooltip, and ignores clicks', async () => {
    const none = { countKind: 'Exactly' as const, count: 1, owner: 'Opponent' as const, legalTargetIds: [] }
    const refused = option('Activate', { cardId: 'b1', targets: none, available: false, reason: 'There are not enough legal targets for this ability.' })
    const calls = stub([refused])
    const user = await sitDown()

    const activate = within(screen.getByRole('article', { name: 'Alloy' })).getByRole('button', { name: 'Activate' })
    expect(activate).toHaveClass('action--no-targets')
    expect(activate).toHaveAttribute('aria-disabled', 'true')
    expect(activate).toHaveAttribute('data-tooltip', "Not enough targets: needs 1 among the opponent's cards; there are none.")

    await user.click(activate)

    expect(screen.queryByRole('region', { name: 'Make your choice' })).toBeNull()
    expect(posted(calls)).toEqual([])
  })

  it('greys out a hand card that can not be played', async () => {
    stub([option('Play', { cardId: 'h2', cost: { gold: 2, common: 0, rare: 0 }, available: false, reason: 'You can not pay this cost.' })])
    await sitDown()

    const engineerCard = screen.getByRole('article', { name: 'Engineer' })

    expect(engineerCard.querySelector('.card-actions--unplayable')).not.toBeNull()
    expect(within(engineerCard).getByRole('button', { name: 'Play (2 gold)' })).toBeDisabled()
  })
})

describe('game over', () => {
  it('names the winner and the reason, and starts over', async () => {
    const over = gameView({
      phase: 'GameOver',
      outcome: { winner: 'Two', reason: 'VictoryPoints', isDraw: false },
      players: [player('One', { victoryPoints: 31 }), player('Two', { victoryPoints: 52, townId: 'Ice Tusk' })],
    })
    stubFetch([{ method: 'GET', path: '/api/games/g-1', body: over }])
    const onLeave = vi.fn()
    const user = userEvent.setup()
    render(<GameScreen gameId="g-1" catalog={catalog} onLeave={onLeave} />)

    const panel = await screen.findByRole('region', { name: 'Game over' })
    expect(panel).toHaveTextContent('Player two wins')
    expect(panel).toHaveTextContent('reached 50 victory points')
    expect(panel).toHaveTextContent('Player two (Ice Tusk): 52 VP')

    await user.click(within(panel).getByRole('button', { name: 'New game' }))
    expect(onLeave).toHaveBeenCalled()
  })

  it('reports a draw by deck-out', async () => {
    const over = gameView({ phase: 'GameOver', outcome: { winner: null, reason: 'DeckOut', isDraw: true } })
    stubFetch([{ method: 'GET', path: '/api/games/g-1', body: over }])
    render(<GameScreen gameId="g-1" catalog={catalog} onLeave={() => {}} />)

    const panel = await screen.findByRole('region', { name: 'Game over' })
    expect(panel).toHaveTextContent('Draw')
    expect(panel).toHaveTextContent('a deck ran out at Upkeep')
  })
})
