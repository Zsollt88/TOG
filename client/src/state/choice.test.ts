import { describe, expect, it } from 'vitest'
import { option } from '../test/fakeServer'
import type { TargetChoiceView } from '../types/options'
import { isComplete, lacksTargets, maxPicks, setX, startChoice, targetShortfall, toChoice, togglePick } from './choice'

const exactlyOne: TargetChoiceView = { countKind: 'Exactly', count: 1, owner: 'Opponent', legalTargetIds: ['a', 'b'] }
const equalsX: TargetChoiceView = { countKind: 'EqualsX', count: 0, owner: 'Opponent', legalTargetIds: ['a', 'b', 'c'] }

describe('choice', () => {
  it('picks exactly N legal targets and swaps a single pick', () => {
    let choice = startChoice(option('Activate', { targets: exactlyOne }))
    expect(isComplete(choice)).toBe(false)

    choice = togglePick(choice, 'a')
    expect(choice.picks).toEqual(['a'])
    choice = togglePick(choice, 'b')
    expect(choice.picks).toEqual(['b'])
    expect(isComplete(choice)).toBe(true)
  })

  it('ignores cards that are not legal targets', () => {
    const choice = togglePick(startChoice(option('Activate', { targets: exactlyOne })), 'zzz')

    expect(choice.picks).toEqual([])
  })

  it('un-picks a picked card', () => {
    const choice = togglePick(togglePick(startChoice(option('Activate', { targets: exactlyOne })), 'a'), 'a')

    expect(choice.picks).toEqual([])
  })

  it('ties an "equals X" pick to X and trims picks when X drops', () => {
    let choice = startChoice(option('Play', { xResource: 'Gold', maxX: 2, targets: equalsX }))
    expect(maxPicks(choice)).toBe(0)
    expect(isComplete(choice)).toBe(true)

    choice = setX(choice, 5)
    expect(choice.x).toBe(2)
    choice = togglePick(togglePick(togglePick(choice, 'a'), 'b'), 'c')
    expect(choice.picks).toEqual(['a', 'b'])

    choice = setX(choice, 1)
    expect(choice.picks).toEqual(['a'])
    expect(toChoice(choice)).toEqual({ x: 1, chosenOption: 0, targetIds: ['a'] })
  })

  it('lets an "up to N" pick stay empty', () => {
    const upToOne: TargetChoiceView = { countKind: 'UpTo', count: 1, owner: 'Self', legalTargetIds: ['a', 'b'] }
    let choice = startChoice(option('Activate', { targets: upToOne }))
    expect(isComplete(choice)).toBe(true)

    choice = togglePick(togglePick(choice, 'a'), 'b')
    expect(choice.picks).toEqual(['b'])
    expect(isComplete(choice)).toBe(true)
  })

  it('keeps X at zero or more', () => {
    expect(setX(startChoice(option('Play', { xResource: 'Gold', maxX: 3 })), -4).x).toBe(0)
  })

  it('recognises a refusal caused by missing targets and explains it', () => {
    const none: TargetChoiceView = { ...exactlyOne, legalTargetIds: [] }
    const refused = option('Activate', { available: false, reason: 'There are not enough legal targets for this ability.', targets: none })

    expect(lacksTargets(refused)).toBe(true)
    expect(lacksTargets(option('Activate', { available: false, reason: 'You can not pay this cost.' }))).toBe(false)
    expect(targetShortfall(refused)).toBe("Not enough targets: needs 1 among the opponent's cards; there are none.")
  })
})
