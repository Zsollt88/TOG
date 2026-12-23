import type { PlayerId } from '../types/game'
import { seatName } from './board/format'

interface HandoverScreenProps {
  seat: PlayerId
  onReady: () => void
}

// Shown whenever the seat to act changes: nothing of either hand is on screen until the
// incoming player confirms they hold the device.
export function HandoverScreen({ seat, onReady }: HandoverScreenProps) {
  return (
    <section className="handover" aria-label="Pass the device">
      <h2>Pass the device to {seatName(seat).toLowerCase()}</h2>
      <p>The other player should look away. Your hand is shown after you continue.</p>
      <button type="button" onClick={onReady}>
        I'm {seatName(seat).toLowerCase()}, show my hand
      </button>
    </section>
  )
}
