import { useGame } from '../hooks/useGame'
import { GameSummary } from './GameSummary'

interface GameScreenProps {
  gameId: string
  onLeave: () => void
}

// A running game. Spectator view for now; hot-seat turns arrive in Phase 3.3.
export function GameScreen({ gameId, onLeave }: GameScreenProps) {
  const { view } = useGame(gameId, null)

  return (
    <section className="game">
      {view.kind === 'loading' && <p>Loading game…</p>}
      {view.kind === 'error' && (
        <p className="error" role="alert">
          Couldn't load the game: <code>{view.message}</code>
        </p>
      )}
      {view.kind === 'ready' && <GameSummary view={view.value} />}
      <button type="button" className="secondary" onClick={onLeave}>
        Leave game
      </button>
    </section>
  )
}
