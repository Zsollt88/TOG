import { useState } from 'react'
import { errorMessage } from '../api/http'
import { useGame } from '../hooks/useGame'
import type { SeatedGame } from '../hooks/useGame'
import { setProductionOption, setX, startChoice, toChoice, togglePick } from '../state/choice'
import type { PendingChoice } from '../state/choice'
import { findOption, needsChoice, optionsByCard, toRequest } from '../state/options'
import type { Choice } from '../state/options'
import { seatToAct } from '../state/turn'
import type { Catalog, CardDefinitionView } from '../types/cards'
import type { GameView, PlayerId } from '../types/game'
import type { ActionOptionView } from '../types/options'
import { CardActions } from './actions/CardActions'
import { ChoicePanel } from './actions/ChoicePanel'
import { MulliganPanel } from './actions/MulliganPanel'
import { TurnBar } from './actions/TurnBar'
import { Board } from './board/Board'
import { TargetingContext } from './board/targeting'
import type { Targeting } from './board/targeting'
import { GameOverPanel } from './GameOverPanel'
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
  const [pending, setPending] = useState<PendingChoice | null>(null)

  async function send(option: ActionOptionView, choice?: Choice) {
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
        setPending(null)
      }
    } catch (error: unknown) {
      setMessage(errorMessage(error))
    } finally {
      setBusy(false)
    }
  }

  // An option with targets, X or an OR-production opens the choice panel first.
  function choose(option: ActionOptionView, choice?: Choice) {
    if (choice === undefined && needsChoice(option)) {
      setMessage(null)
      setPending(startChoice(option))
      return
    }
    void send(option, choice)
  }

  function takeOver(next: PlayerId) {
    setMessage(null)
    setPending(null)
    setSeat(next)
  }

  const controls: ChoiceControls = {
    pending,
    onX: (x) => setPending((current) => current && setX(current, x)),
    onProduction: (index) => setPending((current) => current && setProductionOption(current, index)),
    onToggle: (cardId) => setPending((current) => current && togglePick(current, cardId)),
    onConfirm: () => {
      if (pending !== null) {
        void send(pending.option, toChoice(pending))
      }
    },
    onCancel: () => setPending(null),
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
        <Table
          game={game.value}
          seat={seat}
          catalog={catalog}
          busy={busy}
          message={message}
          controls={controls}
          onChoose={choose}
          onTakeOver={takeOver}
          onLeave={onLeave}
        />
      )}
    </section>
  )
}

interface ChoiceControls {
  pending: PendingChoice | null
  onX: (x: number) => void
  onProduction: (index: number) => void
  onToggle: (cardId: string) => void
  onConfirm: () => void
  onCancel: () => void
}

interface TableProps {
  game: SeatedGame
  seat: PlayerId | null
  catalog: Catalog
  busy: boolean
  message: string | null
  controls: ChoiceControls
  onChoose: (option: ActionOptionView, choice?: Choice) => void
  onTakeOver: (seat: PlayerId) => void
  onLeave: () => void
}

function Table({ game, seat, catalog, busy, message, controls, onChoose, onTakeOver, onLeave }: TableProps) {
  const { view, options } = game
  const next = seatToAct(view)

  if (next === null) {
    return (
      <div className="table">
        <GameOverPanel view={view} onNewGame={onLeave} />
        <Board view={view} catalog={catalog} />
      </div>
    )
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
  const pending = controls.pending
  const choosing = pending !== null

  function renderActions(cardId: string) {
    const cardOptions = byCard.get(cardId)
    if (cardOptions === undefined) {
      return null
    }
    return <CardActions options={cardOptions} buildings={buildings} catalog={catalog} busy={busy || choosing} onChoose={(option) => onChoose(option)} />
  }

  return (
    <div className="table">
      {pending === null && <TurnBar pass={findOption(options, 'Pass')} message={message} busy={busy} onChoose={(option) => onChoose(option)} />}
      {pending !== null && (
        <>
          <ChoicePanel
            choice={pending}
            definition={definitionOf(view, catalog, pending.option.cardId)}
            busy={busy}
            onX={controls.onX}
            onProduction={controls.onProduction}
            onConfirm={controls.onConfirm}
            onCancel={controls.onCancel}
          />
          {message !== null && (
            <p className="error" role="alert">
              {message}
            </p>
          )}
        </>
      )}
      <TargetingContext.Provider value={targetingFor(pending, controls.onToggle)}>
        <Board view={view} catalog={catalog} renderActions={renderActions} />
      </TargetingContext.Provider>
    </div>
  )
}

function targetingFor(pending: PendingChoice | null, onToggle: (cardId: string) => void): Targeting | null {
  if (pending === null || pending.option.targets === null) {
    return null
  }
  return { legal: new Set(pending.option.targets.legalTargetIds), picked: new Set(pending.picks), onToggle }
}

// The definition of the card an option acts on, looked up among the cards the viewer can see.
function definitionOf(view: GameView, catalog: Catalog, cardId: string | null): CardDefinitionView | undefined {
  for (const player of view.players) {
    const cards = [...(player.hand ?? []), ...player.townsfolk, ...player.buildings]
    const card = cards.find((candidate) => candidate.instanceId === cardId)
    if (card !== undefined && card.definitionId !== null) {
      return catalog.cards.get(card.definitionId)
    }
  }
  return undefined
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
