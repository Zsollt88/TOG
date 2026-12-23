import { useState } from 'react'
import type { Catalog } from '../../types/cards'
import type { CardView } from '../../types/game'
import type { ActionOptionView } from '../../types/options'
import { CardTile } from '../board/CardTile'

interface MulliganPanelProps {
  hand: CardView[]
  keep: ActionOptionView | undefined
  mulligan: ActionOptionView | undefined
  catalog: Catalog
  busy: boolean
  onKeep: () => void
  onMulligan: (returnedCardIds: string[]) => void
}

// The opening hand: keep it, or pick cards to shuffle back and draw again (once per game).
export function MulliganPanel({ hand, keep, mulligan, catalog, busy, onKeep, onMulligan }: MulliganPanelProps) {
  const [returned, setReturned] = useState<ReadonlySet<string>>(new Set())
  const canMulligan = mulligan !== undefined && mulligan.available

  function toggle(cardId: string) {
    const next = new Set(returned)
    if (next.has(cardId)) {
      next.delete(cardId)
    } else {
      next.add(cardId)
    }
    setReturned(next)
  }

  return (
    <section className="mulligan" aria-label="Opening hand">
      <h3>Your opening hand</h3>
      <p className="hint">Keep it, or tick the cards to shuffle back and draw that many again. The mulligan can be used once.</p>
      <div className="zone__cards">
        {hand.map((card) => (
          <label key={card.instanceId} className="mulligan__card">
            <CardTile definition={catalog.cards.get(card.definitionId)} />
            <span>
              <input type="checkbox" checked={returned.has(card.instanceId)} disabled={!canMulligan || busy} onChange={() => toggle(card.instanceId)} />
              Return
            </span>
          </label>
        ))}
      </div>
      <div className="mulligan__buttons">
        <button type="button" disabled={busy || keep === undefined || !keep.available} title={keep?.reason ?? undefined} onClick={onKeep}>
          Keep hand
        </button>
        <button type="button" className="secondary" disabled={busy || !canMulligan || returned.size === 0} title={mulligan?.reason ?? undefined} onClick={() => onMulligan([...returned])}>
          Mulligan {returned.size} card(s)
        </button>
      </div>
    </section>
  )
}
