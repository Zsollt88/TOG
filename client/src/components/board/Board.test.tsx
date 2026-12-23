import { render, screen, within } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { testCatalog } from '../../test/catalog'
import { gameView, player } from '../../test/fakeServer'
import { Board } from './Board'

const catalog = testCatalog()

function building(id: string, definitionId: string | null, level: 'I' | 'II' | 'III', isFaceUp: boolean) {
  return { instanceId: id, definitionId, level, isFaceUp, isUsed: false, isBlocked: false }
}

describe('Board', () => {
  it("shows the viewer's hand and only backs for the opponent's", () => {
    const view = gameView({
      viewer: 'One',
      players: [
        player('One', { handCount: 1, hand: [{ instanceId: 'h1', definitionId: 'engineer', isUsed: false, isBlocked: false }] }),
        player('Two', { handCount: 3, hand: null }),
      ],
    })

    render(<Board view={view} catalog={catalog} />)

    const own = within(screen.getByRole('region', { name: 'Player one' }))
    expect(own.getByRole('article', { name: 'Engineer' })).toHaveTextContent('Cost: 2 gold')
    const theirs = within(screen.getByRole('region', { name: 'Player two' }))
    const hand = within(theirs.getByRole('region', { name: 'Hand' }))
    expect(hand.getAllByLabelText('Hidden card')).toHaveLength(3)
    expect(hand.queryByRole('article')).toBeNull()
  })

  it('draws a redacted face-down building as a back in its level', () => {
    const view = gameView({
      players: [player('One', { buildings: [building('b1', null, 'II', false)] }), player('Two')],
    })

    render(<Board view={view} catalog={catalog} />)

    const levelTwo = within(screen.getByRole('region', { name: 'Player one' })).getByLabelText('Level II')
    expect(within(levelTwo).getByLabelText('Hidden card')).toBeInTheDocument()
  })

  it('shows an own face-down building with its details, marked face down', () => {
    const view = gameView({
      viewer: 'One',
      players: [player('One', { hand: [], buildings: [building('b1', 'alloy', 'II', false)] }), player('Two')],
    })

    render(<Board view={view} catalog={catalog} />)

    const alloy = screen.getByRole('article', { name: 'Alloy' })
    expect(alloy).toHaveTextContent('Face down')
    expect(alloy).toHaveTextContent('Produces: 1 gold + 2 common or 1 gold + 1 rare')
  })

  it('marks a pending card and used or blocked state', () => {
    const view = gameView({
      players: [
        player('One', {
          townsfolk: [{ instanceId: 't1', definitionId: 'hunter', isUsed: true, isBlocked: true }],
        }),
        player('Two'),
      ],
    })

    render(<Board view={view} catalog={catalog} />)

    const hunter = screen.getByRole('article', { name: 'Hunter' })
    expect(hunter).toHaveTextContent('Ability not implemented yet')
    expect(hunter).toHaveTextContent('Used')
    expect(hunter).toHaveTextContent('Blocked')
  })

  it('puts the viewer at the bottom and highlights the current phase and actor', () => {
    const view = gameView({ viewer: 'One', phase: 'Activation', round: 3, activePlayer: 'Two', players: [player('One', { hand: [] }), player('Two')] })

    render(<Board view={view} catalog={catalog} />)

    const panels = screen.getAllByRole('region', { name: /^Player (one|two)$/ })
    expect(panels.map((panel) => panel.getAttribute('aria-label'))).toEqual(['Player two', 'Player one'])
    expect(panels[0]).toHaveTextContent('To act')
    expect(screen.getByText('Activation')).toHaveAttribute('aria-current', 'step')
    expect(screen.getByRole('navigation', { name: 'Turn phase' })).toHaveTextContent('Round 3')
  })

  it('shows resources and victory points', () => {
    const view = gameView({ players: [player('One', { victoryPoints: 12, resources: { gold: 3, common: 1, rare: 2 } }), player('Two')] })

    render(<Board view={view} catalog={catalog} />)

    const stats = within(screen.getByRole('region', { name: 'Player one' }))
    expect(stats.getByText('VP').nextSibling).toHaveTextContent('12')
    expect(stats.getByText('Rare').nextSibling).toHaveTextContent('2')
  })
})
