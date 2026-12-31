import type { PendingChoice } from '../../state/choice'
import { isComplete, maxPicks } from '../../state/choice'
import type { CardDefinitionView } from '../../types/cards'
import type { TargetCountKind } from '../../types/options'
import { formatResources } from '../board/format'
import { optionLabel } from './labels'

interface ChoicePanelProps {
  choice: PendingChoice
  definition: CardDefinitionView | undefined
  busy: boolean
  onX: (x: number) => void
  onOption: (index: number) => void
  onConfirm: () => void
  onCancel: () => void
}

// Collects X, the OR-production or waived resource, and the targets (picked on the board) before sending.
export function ChoicePanel({ choice, definition, busy, onX, onOption, onConfirm, onCancel }: ChoicePanelProps) {
  const { option } = choice
  const most = maxPicks(choice)
  const production = definition?.production ?? []

  return (
    <section className="choice" aria-label="Make your choice">
      <h3>
        {optionLabel(option)}: {definition?.name ?? 'card'}
      </h3>

      {option.xResource !== null && (
        <label className="field field--inline">
          <span>X ({option.xResource.toLowerCase()}, up to {option.maxX})</span>
          <input type="number" min={0} max={option.maxX} value={choice.x} onChange={(event) => onX(Number(event.target.value))} />
        </label>
      )}

      {option.productionOptionCount > 1 && (
        <fieldset>
          <legend>Produce</legend>
          {production.map((amount, index) => (
            <label key={index} className="radio">
              <input type="radio" name="production" checked={choice.chosenOption === index} onChange={() => onOption(index)} />
              {formatResources(amount)}
            </label>
          ))}
        </fieldset>
      )}

      {option.resourceChoices.length > 0 && (
        <fieldset>
          <legend>Pay no</legend>
          {option.resourceChoices.map((kind, index) => (
            <label key={kind} className="radio">
              <input type="radio" name="resource" checked={choice.chosenOption === index} onChange={() => onOption(index)} />
              {kind.toLowerCase()}
            </label>
          ))}
        </fieldset>
      )}

      {option.targets !== null && (
        <p className="hint" role="status">
          Pick {amountText(option.targets.countKind, most)} target(s) on the board, highlighted: {choice.picks.length} of {most} picked.
        </p>
      )}

      <div className="choice__buttons">
        <button type="button" disabled={busy || !isComplete(choice)} onClick={onConfirm}>
          Confirm
        </button>
        <button type="button" className="secondary" onClick={onCancel}>
          Cancel
        </button>
      </div>
    </section>
  )
}

function amountText(countKind: TargetCountKind, most: number): string {
  if (countKind === 'UpTo') {
    return `up to ${most}`
  }
  return String(most)
}
