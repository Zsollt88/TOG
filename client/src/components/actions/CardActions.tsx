import type { Catalog } from '../../types/cards'
import type { BuildingView } from '../../types/game'
import type { ActionOptionView } from '../../types/options'
import { lacksTargets, targetShortfall } from '../../state/choice'
import { costText, optionLabel } from './labels'

interface CardActionsProps {
  options: ActionOptionView[]
  buildings: BuildingView[]
  catalog: Catalog
  busy: boolean
  onChoose: (option: ActionOptionView) => void
}

// The buttons under one card. A refused option stays visible, disabled, with the engine's reason.
// Replacements are grouped in one picker, since a hand building may replace any of its level.
// A hand card with nothing available is marked unplayable, which greys the whole card.
export function CardActions({ options, buildings, catalog, busy, onChoose }: CardActionsProps) {
  const direct = options.filter((option) => option.kind !== 'Place' || option.replacedBuildingId === null)
  const replacements = options.filter((option) => option.kind === 'Place' && option.replacedBuildingId !== null)

  const classes = ['card-actions']
  if (isUnplayableHandCard(options)) {
    classes.push('card-actions--unplayable')
  }

  return (
    <div className={classes.join(' ')}>
      {direct.map((option) => (
        <OptionButton key={`${option.kind}-${option.replacedBuildingId ?? ''}`} option={option} busy={busy} onChoose={onChoose} />
      ))}
      {replacements.length > 0 && (
        <ReplacePicker options={replacements} buildings={buildings} catalog={catalog} busy={busy} onChoose={onChoose} />
      )}
    </div>
  )
}

interface OptionButtonProps {
  option: ActionOptionView
  busy: boolean
  onChoose: (option: ActionOptionView) => void
}

export function OptionButton({ option, busy, onChoose }: OptionButtonProps) {
  // Too few targets: stays hoverable so the red ✗ cursor and the tooltip can explain why (PLAN §3.3).
  if (lacksTargets(option)) {
    const shortfall = targetShortfall(option)
    return (
      <button type="button" className="action action--no-targets" aria-disabled="true" data-tooltip={shortfall} title={shortfall}>
        {optionLabel(option)}
      </button>
    )
  }

  let title: string | undefined = undefined
  if (!option.available && option.reason !== null) {
    title = option.reason
  }
  const disabled = busy || !option.available

  return (
    <button type="button" className="action" disabled={disabled} title={title} onClick={() => onChoose(option)}>
      {optionLabel(option)}
    </button>
  )
}

interface ReplacePickerProps {
  options: ActionOptionView[]
  buildings: BuildingView[]
  catalog: Catalog
  busy: boolean
  onChoose: (option: ActionOptionView) => void
}

function ReplacePicker({ options, buildings, catalog, busy, onChoose }: ReplacePickerProps) {
  function handleChange(replacedId: string) {
    const option = options.find((candidate) => candidate.replacedBuildingId === replacedId)
    if (option !== undefined) {
      onChoose(option)
    }
  }

  return (
    <label className="replace">
      <span className="visually-hidden">Replace a building</span>
      <select value="" disabled={busy} onChange={(event) => handleChange(event.target.value)}>
        <option value="">Replace… ({costText(options[0])})</option>
        {options.map((option) => (
          <option key={option.replacedBuildingId} value={option.replacedBuildingId ?? ''} disabled={!option.available} title={option.reason ?? undefined}>
            {buildingName(option.replacedBuildingId, buildings, catalog)}
          </option>
        ))}
      </select>
    </label>
  )
}

function buildingName(id: string | null, buildings: BuildingView[], catalog: Catalog): string {
  const building = buildings.find((candidate) => candidate.instanceId === id)
  if (building === undefined || building.definitionId === null) {
    return 'Unknown building'
  }

  const name = catalog.cards.get(building.definitionId)?.name ?? building.definitionId
  if (building.isFaceUp) {
    return name
  }
  return `${name} (face down)`
}

// Only hand cards (play or place options) can be unplayable; a card in play is just used or idle.
function isUnplayableHandCard(options: ActionOptionView[]): boolean {
  const fromHand = options.every((option) => option.kind === 'Play' || option.kind === 'Place')
  const nothingAvailable = options.every((option) => !option.available)
  return options.length > 0 && fromHand && nothingAvailable
}
