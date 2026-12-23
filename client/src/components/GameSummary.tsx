import type { GameView } from '../types/game'

interface GameSummaryProps {
  view: GameView
}

// Round, phase and both players at a glance; the full board replaces it in Phase 3.2.
export function GameSummary({ view }: GameSummaryProps) {
  return (
    <section className="summary" aria-label="Game summary">
      <p>
        Round <strong>{view.round}</strong> · <strong>{view.phase}</strong> · player {view.activePlayer.toLowerCase()} to act
      </p>
      <ul>
        {view.players.map((player) => (
          <li key={player.id}>
            Player {player.id.toLowerCase()} ({player.townId}): {player.victoryPoints} VP, {player.handCount} in hand,{' '}
            {player.deckCount} in deck
          </li>
        ))}
      </ul>
    </section>
  )
}
