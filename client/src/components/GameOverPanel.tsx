import type { GameView } from '../types/game'
import { seatName } from './board/format'

interface GameOverPanelProps {
  view: GameView
  onNewGame: () => void
}

// The result: winner or draw, why the game ended, and the final score.
export function GameOverPanel({ view, onNewGame }: GameOverPanelProps) {
  const outcome = view.outcome
  if (outcome === null) {
    return null
  }

  let headline = 'Draw'
  if (!outcome.isDraw && outcome.winner !== null) {
    headline = `${seatName(outcome.winner)} wins`
  }

  let reason = 'reached 50 victory points'
  if (outcome.reason === 'DeckOut') {
    reason = 'a deck ran out at Upkeep'
  }

  return (
    <section className="game-over" aria-label="Game over">
      <h2>{headline}</h2>
      <p>The game ended because {reason}.</p>
      <ul>
        {view.players.map((player) => (
          <li key={player.id}>
            {seatName(player.id)} ({player.townId}): <strong>{player.victoryPoints} VP</strong>
          </li>
        ))}
      </ul>
      <button type="button" onClick={onNewGame}>
        New game
      </button>
    </section>
  )
}
