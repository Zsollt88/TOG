import type { Catalog } from '../../types/cards'
import type { CardView } from '../../types/game'
import { CardTile } from './CardTile'
import type { RenderActions } from './renderActions'

interface CardRowProps {
  label: string
  cards: CardView[]
  catalog: Catalog
  emptyText: string
  renderActions?: RenderActions
}

// A labelled row of visible cards: townsfolk in play, a discard pile, an own hand.
export function CardRow({ label, cards, catalog, emptyText, renderActions }: CardRowProps) {
  return (
    <section className="zone" aria-label={label}>
      <h4>{label}</h4>
      {cards.length === 0 && <p className="zone__empty">{emptyText}</p>}
      <div className="zone__cards">
        {cards.map((card) => (
          <CardTile
            key={card.instanceId}
            instanceId={card.instanceId}
            definition={catalog.cards.get(card.definitionId)}
            isUsed={card.isUsed}
            isBlocked={card.isBlocked}
          >
            {renderActions?.(card.instanceId)}
          </CardTile>
        ))}
      </div>
    </section>
  )
}
