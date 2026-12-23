import { useState } from 'react'
import type { FormEvent } from 'react'
import type { CreateGameState } from '../hooks/useCreateGame'
import type { CreateGameRequest, PlayerId } from '../types/game'

interface NewGameScreenProps {
  towns: string[]
  state: CreateGameState
  onStart: (request: CreateGameRequest) => void
}

// Pick a town for each seat (towns are not exclusive, D5) and who opens every round.
export function NewGameScreen({ towns, state, onStart }: NewGameScreenProps) {
  const [townOne, setTownOne] = useState(towns[0] ?? '')
  const [townTwo, setTownTwo] = useState(towns[1] ?? towns[0] ?? '')
  const [startingPlayer, setStartingPlayer] = useState<PlayerId>('One')
  const submitting = state.kind === 'submitting'

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    onStart({ playerOne: { townId: townOne }, playerTwo: { townId: townTwo }, startingPlayer })
  }

  return (
    <form className="new-game" onSubmit={handleSubmit}>
      <h2>New hot-seat game</h2>
      <TownPicker label="Player one's town" value={townOne} towns={towns} onChange={setTownOne} />
      <TownPicker label="Player two's town" value={townTwo} towns={towns} onChange={setTownTwo} />

      <fieldset>
        <legend>Starting player</legend>
        <SeatOption seat="One" checked={startingPlayer === 'One'} onSelect={setStartingPlayer} />
        <SeatOption seat="Two" checked={startingPlayer === 'Two'} onSelect={setStartingPlayer} />
      </fieldset>

      <p className="hint">Each town plays its ready-made starting zone and deck.</p>

      {state.kind === 'failed' && (
        <ul className="problems" role="alert">
          {state.problems.map((problem) => (
            <li key={problem}>{problem}</li>
          ))}
        </ul>
      )}

      <button type="submit" disabled={submitting || towns.length === 0}>
        {submitting ? 'Starting…' : 'Start game'}
      </button>
    </form>
  )
}

interface TownPickerProps {
  label: string
  value: string
  towns: string[]
  onChange: (town: string) => void
}

function TownPicker({ label, value, towns, onChange }: TownPickerProps) {
  return (
    <label className="field">
      <span>{label}</span>
      <select value={value} onChange={(event) => onChange(event.target.value)}>
        {towns.map((town) => (
          <option key={town} value={town}>
            {town}
          </option>
        ))}
      </select>
    </label>
  )
}

interface SeatOptionProps {
  seat: PlayerId
  checked: boolean
  onSelect: (seat: PlayerId) => void
}

function SeatOption({ seat, checked, onSelect }: SeatOptionProps) {
  return (
    <label className="radio">
      <input type="radio" name="starting-player" checked={checked} onChange={() => onSelect(seat)} />
      Player {seat.toLowerCase()}
    </label>
  )
}
