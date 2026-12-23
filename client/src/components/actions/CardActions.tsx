import type { Catalog } from '../../types/cards'
import type { BuildingView } from '../../types/game'
import type { ActionOptionView } from '../../types/options'
import { needsChoice } from '../../state/options'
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
export function CardActions({ options, buildings, catalog, busy, onChoose }: CardActionsProps) {
  const direct = options.filter((option) => option.kind !== 'Place' || option.replacedBuildingId === null)
  const replacements = options.filter((option) => option.kind === 'Place' && option.replacedBuildingId !== null)

  return (
    <div className="card-actions">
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

const choiceLater = 'Choosing targets, X or production arrives in Phase 3.4.'

export function OptionButton({ option, busy, onChoose }: OptionButtonProps) {
  let title: string | undefined = undefined
  let disabled = busy || !option.available
  if (!option.available && option.reason !== null) {
    title = option.reason
  } else if (needsChoice(option)) {
    title = choiceLater
    disabled = true
  }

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
