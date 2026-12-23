import { useState } from 'react'
import { GameScreen } from './components/GameScreen'
import { HealthStatus } from './components/HealthStatus'
import { NewGameScreen } from './components/NewGameScreen'
import { useCatalog } from './hooks/useCatalog'
import { useCreateGame } from './hooks/useCreateGame'
import { useHealth } from './hooks/useHealth'
import type { Screen } from './state/screen'
import type { CreateGameRequest } from './types/game'

function App() {
  const health = useHealth()
  const catalog = useCatalog()
  const creation = useCreateGame()
  const [screen, setScreen] = useState<Screen>({ kind: 'new-game' })

  async function startGame(request: CreateGameRequest) {
    const gameId = await creation.create(request)
    if (gameId !== null) {
      setScreen({ kind: 'playing', gameId })
    }
  }

  function leaveGame() {
    setScreen({ kind: 'new-game' })
  }

  return (
    <main>
      <h1>Towns of G'yul</h1>
      {health.kind === 'error' && <HealthStatus state={health} />}
      {catalog.kind === 'loading' && <p>Loading cards…</p>}
      {catalog.kind === 'error' && (
        <p className="error" role="alert">
          Couldn't load the card catalog: <code>{catalog.message}</code>
        </p>
      )}
      {catalog.kind === 'ready' && screen.kind === 'new-game' && (
        <NewGameScreen towns={catalog.value.towns} state={creation.state} onStart={startGame} />
      )}
      {catalog.kind === 'ready' && screen.kind === 'playing' && <GameScreen gameId={screen.gameId} catalog={catalog.value} onLeave={leaveGame} />}
    </main>
  )
}

export default App
