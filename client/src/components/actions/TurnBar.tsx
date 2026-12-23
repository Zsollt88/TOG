import type { ActionOptionView } from '../../types/options'
import { OptionButton } from './CardActions'

interface TurnBarProps {
  pass: ActionOptionView | undefined
  message: string | null
  busy: boolean
  onChoose: (option: ActionOptionView) => void
}

// Pass plus the answer to the last action, e.g. the engine's reason for a refusal.
export function TurnBar({ pass, message, busy, onChoose }: TurnBarProps) {
  return (
    <div className="turn-bar">
      {pass !== undefined && <OptionButton option={pass} busy={busy} onChoose={onChoose} />}
      {message !== null && (
        <p className="error" role="alert">
          {message}
        </p>
      )}
    </div>
  )
}
