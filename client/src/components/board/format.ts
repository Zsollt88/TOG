import type { CostView } from '../../types/cards'
import type { ResourceView } from '../../types/game'

// Text for amounts as players read them on the cards: "1 gold + 2 common".

export function formatResources(amount: ResourceView): string {
  const parts: string[] = []
  if (amount.gold > 0) {
    parts.push(`${amount.gold} gold`)
  }
  if (amount.common > 0) {
    parts.push(`${amount.common} common`)
  }
  if (amount.rare > 0) {
    parts.push(`${amount.rare} rare`)
  }
  if (parts.length === 0) {
    return 'nothing'
  }
  return parts.join(' + ')
}

// A printed cost; X is shown in the resource it is paid in, e.g. "X gold".
export function formatCost(cost: CostView): string {
  const fixed = formatResources(cost)
  if (cost.variable === null) {
    if (fixed === 'nothing') {
      return 'free'
    }
    return fixed
  }

  const variable = `X ${cost.variable.toLowerCase()}`
  if (fixed === 'nothing') {
    return variable
  }
  return `${fixed} + ${variable}`
}

// OR-production lists every option; the owner picks one when activating.
export function formatProduction(options: ResourceView[]): string {
  return options.map(formatResources).join(' or ')
}

// "Player one" / "Player two" for a seat id.
export function seatName(seat: 'One' | 'Two'): string {
  return `Player ${seat.toLowerCase()}`
}
