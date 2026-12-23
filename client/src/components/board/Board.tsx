import type { Catalog } from '../../types/cards'
import type { GameView, PlayerView } from '../../types/game'
import { PhaseBar } from './PhaseBar'
import { PlayerPanel } from './PlayerPanel'

interface BoardProps {
  view: GameView
  catalog: Catalog
}

// The whole table. The viewer's own side sits at the bottom, nearest to them.
export function Board({ view, catalog }: BoardProps) {
  return (
    <div className="board">
      <PhaseBar view={view} />
      {seatingOrder(view).map((player) => (
        <PlayerPanel
          key={player.id}
          player={player}
          catalog={catalog}
          isActive={view.phase !== 'GameOver' && player.id === view.activePlayer}
          isViewer={player.id === view.viewer}
        />
      ))}
    </div>
  )
}

// Opponent first, viewer last; a spectator sees player two on top.
function seatingOrder(view: GameView): PlayerView[] {
  let bottom = view.viewer
  if (bottom === null) {
    bottom = 'One'
  }
  const top = view.players.filter((player) => player.id !== bottom)
  const own = view.players.filter((player) => player.id === bottom)
  return [...top, ...own]
}
