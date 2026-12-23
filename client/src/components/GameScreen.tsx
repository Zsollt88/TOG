import { useState } from 'react'
import { useGame } from '../hooks/useGame'
import type { Catalog } from '../types/cards'
import type { PlayerId } from '../types/game'
import { Board } from './board/Board'

interface GameScreenProps {
  gameId: string
  catalog: Catalog
  onLeave: () => void
}

// A running game. "View as" is a stand-in until the hot-seat flow of Phase 3.3 picks the seat.
export function GameScreen({ gameId, catalog, onLeave }: GameScreenProps) {
  const [seat, setSeat] = useState<PlayerId | null>(null)
  const { view } = useGame(gameId, seat)

  return (
    <section className="game">
      <div className="game__toolbar">
        <label className="field field--inline">
          <span>View as</span>
          <select value={seat ?? 'spectator'} onChange={(event) => setSeat(toSeat(event.target.value))}>
            <option value="spectator">Spectator</option>
            <option value="One">Player one</option>
            <option value="Two">Player two</option>
          </select>
        </label>
        <button type="button" className="secondary" onClick={onLeave}>
          Leave game
        </button>
      </div>
      {view.kind === 'loading' && <p>Loading game…</p>}
      {view.kind === 'error' && (
        <p className="error" role="alert">
          Couldn't load the game: <code>{view.message}</code>
        </p>
      )}
      {view.kind === 'ready' && <Board view={view.value} catalog={catalog} />}
    </section>
  )
}

function toSeat(value: string): PlayerId | null {
  if (value === 'One' || value === 'Two') {
    return value
  }
  return null
}
