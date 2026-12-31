import type { ActionOptionView } from '../types/options'
import type { Choice } from './options'

// The player's picks while a choice-bearing option is open: X, an OR-production or resource, targets.
export interface PendingChoice {
  option: ActionOptionView
  x: number
  chosenOption: number
  picks: string[]
}

export function startChoice(option: ActionOptionView): PendingChoice {
  return { option, x: 0, chosenOption: 0, picks: [] }
}

// The most picks allowed: N, or as many as the chosen X; no targets means no picks.
export function maxPicks(choice: PendingChoice): number {
  const targets = choice.option.targets
  if (targets === null) {
    return 0
  }
  if (targets.countKind === 'EqualsX') {
    return choice.x
  }
  return targets.count
}

// Clicking a legal card picks it, clicking it again un-picks it. With one pick, a new click swaps.
export function togglePick(choice: PendingChoice, cardId: string): PendingChoice {
  const targets = choice.option.targets
  if (targets === null || !targets.legalTargetIds.includes(cardId)) {
    return choice
  }

  if (choice.picks.includes(cardId)) {
    return { ...choice, picks: choice.picks.filter((pick) => pick !== cardId) }
  }

  const most = maxPicks(choice)
  if (choice.picks.length < most) {
    return { ...choice, picks: [...choice.picks, cardId] }
  }
  if (most === 1) {
    return { ...choice, picks: [cardId] }
  }
  return choice
}

// X stays within 0..maxX; lowering it drops the newest picks that no longer fit.
export function setX(choice: PendingChoice, x: number): PendingChoice {
  const bounded = Math.min(Math.max(0, Math.trunc(x)), choice.option.maxX)
  const next = { ...choice, x: bounded }
  const most = maxPicks(next)
  return { ...next, picks: next.picks.slice(0, most) }
}

export function setChosenOption(choice: PendingChoice, index: number): PendingChoice {
  return { ...choice, chosenOption: index }
}

// Optional picks ("up to N") may stay empty; every other count must be met exactly.
export function isComplete(choice: PendingChoice): boolean {
  if (choice.option.targets?.countKind === 'UpTo') {
    return choice.picks.length <= maxPicks(choice)
  }
  return choice.picks.length === maxPicks(choice)
}

export function toChoice(choice: PendingChoice): Choice {
  return { x: choice.x, chosenOption: choice.chosenOption, targetIds: choice.picks }
}

// True when the option is refused because the table holds too few legal targets (PLAN §3.3).
export function lacksTargets(option: ActionOptionView): boolean {
  const targets = option.targets
  if (option.available || targets === null || targets.countKind !== 'Exactly') {
    return false
  }
  return targets.legalTargetIds.length < targets.count
}

// "Needs 1 target among the opponent's cards; there are none."
export function targetShortfall(option: ActionOptionView): string {
  const targets = option.targets
  if (targets === null) {
    return ''
  }

  let whose = 'your cards'
  if (targets.owner === 'Opponent') {
    whose = "the opponent's cards"
  }

  const found = targets.legalTargetIds.length
  let available = `there are only ${found}`
  if (found === 0) {
    available = 'there are none'
  }
  return `Not enough targets: needs ${targets.count} among ${whose}; ${available}.`
}
