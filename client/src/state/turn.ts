import type { GameView, PlayerId } from '../types/game'

// Whose hands should be on the device now; null once the game is over.
// In setup both choose; the starting player goes first, then whoever is not ready yet.
export function seatToAct(view: GameView): PlayerId | null {
  if (view.outcome !== null || view.phase === 'GameOver') {
    return null
  }

  if (view.phase === 'Setup') {
    const order = [view.startingPlayer, other(view.startingPlayer)]
    for (const seat of order) {
      const player = view.players.find((candidate) => candidate.id === seat)
      if (player !== undefined && !player.isReady) {
        return seat
      }
    }
    return null
  }

  return view.activePlayer
}

export function other(seat: PlayerId): PlayerId {
  if (seat === 'One') {
    return 'Two'
  }
  return 'One'
}
