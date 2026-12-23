import type { GameView, TurnPhase } from '../../types/game'
import { seatName } from './format'

interface PhaseBarProps {
  view: GameView
}

const phases: TurnPhase[] = ['Setup', 'Upkeep', 'Activation', 'Scoring']

// Round counter plus the turn phases, with the current one highlighted.
export function PhaseBar({ view }: PhaseBarProps) {
  return (
    <nav className="phase-bar" aria-label="Turn phase">
      <span className="phase-bar__round">Round {view.round}</span>
      <ol>
        {phases.map((phase) => (
          <li key={phase} aria-current={currentMarker(view.phase, phase)} className={phaseClass(view.phase, phase)}>
            {phase}
          </li>
        ))}
      </ol>
      <span className="phase-bar__turn">{turnText(view)}</span>
    </nav>
  )
}

function currentMarker(current: TurnPhase, phase: TurnPhase): 'step' | undefined {
  if (current === phase) {
    return 'step'
  }
  return undefined
}

function phaseClass(current: TurnPhase, phase: TurnPhase): string {
  if (current === phase) {
    return 'phase-bar__phase phase-bar__phase--current'
  }
  return 'phase-bar__phase'
}

function turnText(view: GameView): string {
  if (view.phase === 'GameOver') {
    return 'Game over'
  }
  return `${seatName(view.activePlayer)} to act`
}
