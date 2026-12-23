import type { Catalog } from '../../types/cards'
import type { PlayerView } from '../../types/game'
import { BuildingZone } from './BuildingZone'
import { CardRow } from './CardRow'
import { Hand } from './Hand'
import { seatName } from './format'

interface PlayerPanelProps {
  player: PlayerView
  catalog: Catalog
  isActive: boolean
  isViewer: boolean
}

// One player's side of the table: status line, zones, discard and hand.
export function PlayerPanel({ player, catalog, isActive, isViewer }: PlayerPanelProps) {
  const classes = ['player']
  if (isActive) {
    classes.push('player--active')
  }

  let title = `${seatName(player.id)} · ${player.townId}`
  if (isViewer) {
    title += ' (you)'
  }

  return (
    <section className={classes.join(' ')} aria-label={seatName(player.id)}>
      <header className="player__head">
        <h3>{title}</h3>
        <dl className="player__stats">
          <Stat name="VP" value={player.victoryPoints} />
          <Stat name="Gold" value={player.resources.gold} />
          <Stat name="Common" value={player.resources.common} />
          <Stat name="Rare" value={player.resources.rare} />
          <Stat name="Deck" value={player.deckCount} />
          <Stat name="Hand" value={player.handCount} />
        </dl>
        <ul className="player__flags">
          {isActive && <li>To act</li>}
          {player.hasPassed && <li>Passed</li>}
          {player.isReady && <li>Ready</li>}
          {player.mulliganUsed && <li>Mulliganed</li>}
        </ul>
      </header>
      <BuildingZone buildings={player.buildings} catalog={catalog} />
      <CardRow label="Townsfolk" cards={player.townsfolk} catalog={catalog} emptyText="No townsfolk in play." />
      <Hand player={player} catalog={catalog} />
      <details className="player__discard">
        <summary>Discard ({player.discard.length})</summary>
        <CardRow label="Discard" cards={player.discard} catalog={catalog} emptyText="Discard pile is empty." />
      </details>
    </section>
  )
}

interface StatProps {
  name: string
  value: number
}

function Stat({ name, value }: StatProps) {
  return (
    <div className="stat">
      <dt>{name}</dt>
      <dd>{value}</dd>
    </div>
  )
}
