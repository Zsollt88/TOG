import { describe, expect, it } from 'vitest'
import { gameView, player } from '../test/fakeServer'
import { other, seatToAct } from './turn'

describe('seatToAct', () => {
  it('starts setup with the starting player, then whoever is not ready', () => {
    expect(seatToAct(gameView({ startingPlayer: 'Two' }))).toBe('Two')
    const twoReady = gameView({ startingPlayer: 'Two', players: [player('One'), player('Two', { isReady: true })] })
    expect(seatToAct(twoReady)).toBe('One')
  })

  it('follows the active player during activation', () => {
    expect(seatToAct(gameView({ phase: 'Activation', activePlayer: 'Two' }))).toBe('Two')
  })

  it('is nobody once the game is over', () => {
    expect(seatToAct(gameView({ phase: 'GameOver', outcome: { winner: 'One', reason: 'VictoryPoints', isDraw: false } }))).toBeNull()
  })

  it('names the other seat', () => {
    expect(other('One')).toBe('Two')
  })
})
