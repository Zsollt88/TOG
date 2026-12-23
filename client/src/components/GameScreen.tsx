import { useState } from 'react'
import { errorMessage } from '../api/http'
import { useGame } from '../hooks/useGame'
import type { SeatedGame } from '../hooks/useGame'
import { findOption, optionsByCard, toRequest } from '../state/options'
import type { Choice } from '../state/options'
import { seatToAct } from '../state/turn'
import type { Catalog } from '../types/cards'
import type { PlayerId } from '../types/game'
import type { ActionOptionView } from '../types/options'
import { CardActions } from './actions/CardActions'
import { MulliganPanel } from './actions/MulliganPanel'
import { TurnBar } from './actions/TurnBar'
import { Board } from './board/Board'
import { HandoverScreen } from './HandoverScreen'

interface GameScreenProps {
  gameId: string
  catalog: Catalog
  onLeave: () => void
}

// Hot-seat play on one device. The seat on screen only changes through the handover
// screen, so the incoming player never sees the outgoing player's hand.
export function GameScreen({ gameId, catalog, onLeave }: GameScreenProps) {
  const [seat, setSeat] = useState<PlayerId | null>(null)
  const { game, act } = useGame(gameId, seat)
  const [busy, setBusy] = useState(false)
  const [message, setMessage] = useState<string | null>(null)

  async function choose(option: ActionOptionView, choice?: Choice) {
    if (seat === null) {
      return
    }
    setBusy(true)
    try {
      const result = await act(toRequest(seat, option, choice))
      if (result.kind === 'rejected') {
        setMessage(result.reason)
      } else {
        setMessage(null)
      }
    } catch (error: unknown) {
      setMessage(errorMessage(error))
    } finally {
      setBusy(false)
    }
  }

  function takeOver(next: PlayerId) {
    setMessage(null)
    setSeat(next)
  }

  return (
    <section className="game">
      <div className="game__toolbar">
        <button type="button" className="secondary" onClick={onLeave}>
          Leave game
        </button>
      </div>
      {game.kind === 'loading' && <p>Loading game…</p>}
      {game.kind === 'error' && (
        <p className="error" role="alert">
          Couldn't load the game: <code>{game.message}</code>
        </p>
      )}
      {game.kind === 'ready' && (
        <Table game={game.value} seat={seat} catalog={catalog} busy={busy} message={message} onChoose={choose} onTakeOver={takeOver} />
      )}
    </section>
  )
}

interface TableProps {
  game: SeatedGame
  seat: PlayerId | null
  catalog: Catalog
  busy: boolean
  message: string | null
  onChoose: (option: ActionOptionView, choice?: Choice) => void
  onTakeOver: (seat: PlayerId) => void
}

function Table({ game, seat, catalog, busy, message, onChoose, onTakeOver }: TableProps) {
  const { view, options } = game
  const next = seatToAct(view)

  if (next === null) {
    return <Board view={view} catalog={catalog} />
  }

  if (next !== seat) {
    return <HandoverScreen seat={next} onReady={() => onTakeOver(next)} />
  }

  const own = view.players.find((player) => player.id === seat)
  if (view.phase === 'Setup' && own !== undefined && own.hand !== null) {
    return (
      <MulliganPanel
        key={seat}
        hand={own.hand}
        keep={findOption(options, 'KeepHand')}
        mulligan={findOption(options, 'Mulligan')}
        catalog={catalog}
        busy={busy}
        onKeep={() => onKeepOrMulligan(options, 'KeepHand', [], onChoose)}
        onMulligan={(returned) => onKeepOrMulligan(options, 'Mulligan', returned, onChoose)}
      />
    )
  }

  const byCard = optionsByCard(options)
  const buildings = own?.buildings ?? []

  function renderActions(cardId: string) {
    const cardOptions = byCard.get(cardId)
    if (cardOptions === undefined) {
      return null
    }
    return <CardActions options={cardOptions} buildings={buildings} catalog={catalog} busy={busy} onChoose={(option) => onChoose(option)} />
  }

  return (
    <div className="table">
      <TurnBar pass={findOption(options, 'Pass')} message={message} busy={busy} onChoose={(option) => onChoose(option)} />
      <Board view={view} catalog={catalog} renderActions={renderActions} />
    </div>
  )
}

function onKeepOrMulligan(
  options: ActionOptionView[],
  kind: 'KeepHand' | 'Mulligan',
  returned: string[],
  onChoose: (option: ActionOptionView, choice?: Choice) => void,
) {
  const option = findOption(options, kind)
  if (option !== undefined) {
    onChoose(option, { x: 0, chosenOption: 0, targetIds: returned })
  }
}
