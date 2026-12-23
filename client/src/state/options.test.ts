import { describe, expect, it } from 'vitest'
import { option } from '../test/fakeServer'
import { needsChoice, optionsByCard, toRequest } from './options'

describe('options', () => {
  it('groups options by the card they act on', () => {
    const grouped = optionsByCard([option('Pass'), option('Play', { cardId: 'c1' }), option('Place', { cardId: 'c1', replacedBuildingId: 'b1' })])

    expect([...grouped.keys()]).toEqual(['c1'])
    expect(grouped.get('c1')?.map((candidate) => candidate.kind)).toEqual(['Play', 'Place'])
  })

  it('builds each request type from an option', () => {
    expect(toRequest('One', option('Reveal', { cardId: 'b1' }))).toEqual({ type: 'RevealBuilding', player: 'One', buildingId: 'b1' })
    expect(toRequest('Two', option('Place', { cardId: 'h1' }))).toEqual({ type: 'AddOrReplaceBuilding', player: 'Two', handCardId: 'h1' })
    expect(toRequest('Two', option('Place', { cardId: 'h1', replacedBuildingId: 'b2' }))).toEqual({
      type: 'AddOrReplaceBuilding',
      player: 'Two',
      handCardId: 'h1',
      replacedBuildingId: 'b2',
    })
    expect(toRequest('One', option('Activate', { cardId: 'c1' }), { x: 2, chosenOption: 1, targetIds: ['t1'] })).toEqual({
      type: 'ActivateCard',
      player: 'One',
      cardId: 'c1',
      chosenOption: 1,
      x: 2,
      targetIds: ['t1'],
    })
    expect(toRequest('One', option('Mulligan'), { x: 0, chosenOption: 0, targetIds: ['h1', 'h2'] })).toEqual({
      type: 'Mulligan',
      player: 'One',
      returnedCardIds: ['h1', 'h2'],
    })
  })

  it('knows which options need the player to choose first', () => {
    expect(needsChoice(option('Activate'))).toBe(false)
    expect(needsChoice(option('Activate', { productionOptionCount: 2 }))).toBe(true)
    expect(needsChoice(option('Play', { xResource: 'Gold' }))).toBe(true)
    expect(needsChoice(option('Activate', { targets: { countKind: 'Exactly', count: 1, owner: 'Opponent', legalTargetIds: [] } }))).toBe(true)
  })
})
