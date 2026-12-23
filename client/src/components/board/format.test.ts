import { describe, expect, it } from 'vitest'
import { formatCost, formatProduction, formatResources, seatName } from './format'

describe('format', () => {
  it('lists resources in card order and skips zeros', () => {
    expect(formatResources({ gold: 1, common: 2, rare: 0 })).toBe('1 gold + 2 common')
    expect(formatResources({ gold: 0, common: 0, rare: 3 })).toBe('3 rare')
    expect(formatResources({ gold: 0, common: 0, rare: 0 })).toBe('nothing')
  })

  it('shows X in the resource it is paid in', () => {
    expect(formatCost({ gold: 0, common: 0, rare: 0, variable: 'Gold' })).toBe('X gold')
    expect(formatCost({ gold: 0, common: 1, rare: 0, variable: 'Rare' })).toBe('1 common + X rare')
    expect(formatCost({ gold: 2, common: 1, rare: 0, variable: null })).toBe('2 gold + 1 common')
    expect(formatCost({ gold: 0, common: 0, rare: 0, variable: null })).toBe('free')
  })

  it('joins OR-production options with "or"', () => {
    const options = [
      { gold: 1, common: 2, rare: 0 },
      { gold: 1, common: 0, rare: 1 },
    ]
    expect(formatProduction(options)).toBe('1 gold + 2 common or 1 gold + 1 rare')
  })

  it('names seats', () => {
    expect(seatName('Two')).toBe('Player two')
  })
})
