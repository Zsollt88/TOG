import type { Catalog } from '../../types/cards'
import type { PlayerView } from '../../types/game'
import { CardRow } from './CardRow'
import { CardTile } from './CardTile'
import type { RenderActions } from './renderActions'

interface HandProps {
  player: PlayerView
  catalog: Catalog
  renderActions?: RenderActions
}

// The own hand face up; anyone else's hand as backs, one per card they hold.
export function Hand({ player, catalog, renderActions }: HandProps) {
  if (player.hand !== null) {
    return <CardRow label="Hand" cards={player.hand} catalog={catalog} emptyText="No cards in hand." renderActions={renderActions} />
  }

  const backs: number[] = []
  for (let index = 0; index < player.handCount; index++) {
    backs.push(index)
  }

  return (
    <section className="zone" aria-label="Hand">
      <h4>Hand ({player.handCount})</h4>
      <div className="zone__cards zone__cards--backs">
        {backs.map((index) => (
          <CardTile key={index} definition={undefined} />
        ))}
      </div>
    </section>
  )
}
