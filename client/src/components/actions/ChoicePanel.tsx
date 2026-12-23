import type { PendingChoice } from '../../state/choice'
import { isComplete, requiredPicks } from '../../state/choice'
import type { CardDefinitionView } from '../../types/cards'
import { formatResources } from '../board/format'
import { optionLabel } from './labels'

interface ChoicePanelProps {
  choice: PendingChoice
  definition: CardDefinitionView | undefined
  busy: boolean
  onX: (x: number) => void
  onProduction: (index: number) => void
  onConfirm: () => void
  onCancel: () => void
}

// Collects X, the OR-production and the targets (picked on the board) before sending.
export function ChoicePanel({ choice, definition, busy, onX, onProduction, onConfirm, onCancel }: ChoicePanelProps) {
  const { option } = choice
  const required = requiredPicks(choice)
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
              <input type="radio" name="production" checked={choice.chosenOption === index} onChange={() => onProduction(index)} />
              {formatResources(amount)}
            </label>
          ))}
        </fieldset>
      )}

      {option.targets !== null && (
        <p className="hint" role="status">
          Pick {required} target(s) on the board, highlighted: {choice.picks.length} of {required} picked.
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
