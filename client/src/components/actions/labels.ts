import type { ActionOptionView } from '../../types/options'
import { formatResources } from '../board/format'

// Button text for an option, with its fixed cost and X when it has them.
export function optionLabel(option: ActionOptionView): string {
  const verb = verbs[option.kind]
  const cost = costText(option)
  if (cost === '') {
    return verb
  }
  return `${verb} (${cost})`
}

const verbs: Record<ActionOptionView['kind'], string> = {
  KeepHand: 'Keep hand',
  Mulligan: 'Mulligan',
  Pass: 'Pass',
  Activate: 'Activate',
  Reveal: 'Reveal',
  Place: 'Place',
  Play: 'Play',
}

// The price alone, e.g. "1 gold" or "X gold"; empty when the option is free.
export function costText(option: ActionOptionView): string {
  const fixed = formatResources(option.cost)
  if (option.xResource === null) {
    if (fixed === 'nothing') {
      return ''
    }
    return fixed
  }

  const variable = `X ${option.xResource.toLowerCase()}`
  if (fixed === 'nothing') {
    return variable
  }
  return `${fixed} + ${variable}`
}
