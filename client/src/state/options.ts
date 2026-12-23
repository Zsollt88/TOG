import type { ActionRequest, PlayerId } from '../types/game'
import type { ActionOptionView } from '../types/options'

// Options grouped by the card they act on; Pass, KeepHand and Mulligan have no card.
export function optionsByCard(options: ActionOptionView[]): ReadonlyMap<string, ActionOptionView[]> {
  const byCard = new Map<string, ActionOptionView[]>()
  for (const option of options) {
    if (option.cardId === null) {
      continue
    }
    const list = byCard.get(option.cardId) ?? []
    list.push(option)
    byCard.set(option.cardId, list)
  }
  return byCard
}

export function findOption(options: ActionOptionView[], kind: ActionOptionView['kind']): ActionOptionView | undefined {
  return options.find((option) => option.kind === kind)
}

// Targets, X or an OR-production need the player's input before the action can be sent.
export function needsChoice(option: ActionOptionView): boolean {
  return option.targets !== null || option.xResource !== null || option.productionOptionCount > 1
}

// The player's picks for a choice-bearing option; the defaults fit an option with no choice.
export interface Choice {
  x: number
  chosenOption: number
  targetIds: string[]
}

export const noChoice: Choice = { x: 0, chosenOption: 0, targetIds: [] }

// The request body for an option, built only from what the options endpoint sent.
export function toRequest(seat: PlayerId, option: ActionOptionView, choice: Choice = noChoice): ActionRequest {
  switch (option.kind) {
    case 'KeepHand':
      return { type: 'KeepHand', player: seat }
    case 'Mulligan':
      return { type: 'Mulligan', player: seat, returnedCardIds: choice.targetIds }
    case 'Pass':
      return { type: 'Pass', player: seat }
    case 'Reveal':
      return { type: 'RevealBuilding', player: seat, buildingId: required(option.cardId) }
    case 'Place':
      return placeRequest(seat, option)
    case 'Activate':
      return {
        type: 'ActivateCard',
        player: seat,
        cardId: required(option.cardId),
        chosenOption: choice.chosenOption,
        x: choice.x,
        targetIds: choice.targetIds,
      }
    case 'Play':
      return { type: 'PlayCard', player: seat, handCardId: required(option.cardId), x: choice.x, targetIds: choice.targetIds }
  }
}

function placeRequest(seat: PlayerId, option: ActionOptionView): ActionRequest {
  if (option.replacedBuildingId === null) {
    return { type: 'AddOrReplaceBuilding', player: seat, handCardId: required(option.cardId) }
  }
  return { type: 'AddOrReplaceBuilding', player: seat, handCardId: required(option.cardId), replacedBuildingId: option.replacedBuildingId }
}

function required(id: string | null): string {
  if (id === null) {
    throw new Error('This option needs a card id.')
  }
  return id
}
