import { act, fireEvent, render, screen, waitFor, within } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import App from '../App'

// Opt-in: plays a whole hot-seat game through the real UI against a running server.
//   E2E_API=http://localhost:5000 npm test -- e2e
// E2E_SEED and E2E_PASS (chance to pass, 0..1) vary the bot's play.
// Only clicks what the UI offers, so it proves the screens lead from new game to game over.
// Read without Node types: the app's tsconfig is browser-only.
const env = (globalThis as { process?: { env: Record<string, string | undefined> } }).process?.env ?? {}
const api = env.E2E_API
const botSeed = Number(env.E2E_SEED ?? '7')
const passChance = Number(env.E2E_PASS ?? '0.35')

describe.skipIf(api === undefined)('full play-through against the real server', () => {
  it('reaches the game-over screen using only enabled controls', { timeout: 600_000 }, async () => {
    const realFetch = globalThis.fetch
    vi.stubGlobal('fetch', (input: RequestInfo | URL, init?: RequestInit) => realFetch(`${api}${String(input)}`, init))
    const random = seeded(botSeed)
    render(<App />)

    fireEvent.click(await screen.findByRole('button', { name: 'Start game' }, { timeout: 10_000 }))

    let steps = 0
    let handovers = 0
    while (screen.queryByRole('region', { name: 'Game over' }) === null) {
      expect(steps).toBeLessThan(4000)
      steps++
      await settle()

      const handover = screen.queryByRole('region', { name: 'Pass the device' })
      if (handover !== null) {
        // While the device changes hands no card may be on screen.
        expect(screen.queryAllByRole('article')).toHaveLength(0)
        handovers++
        await click(within(handover).getByRole('button'))
        continue
      }

      const opening = screen.queryByRole('region', { name: 'Opening hand' })
      if (opening !== null) {
        await click(within(opening).getByRole('button', { name: 'Keep hand' }))
        continue
      }

      const choice = screen.queryByRole('region', { name: 'Make your choice' })
      if (choice !== null) {
        await completeChoice(choice)
        continue
      }

      const refusal = screen.queryByRole('alert')
      expect(refusal?.textContent ?? '').toBe('')

      const enabled = screen.queryAllByRole('button').filter(isEnabledAction)
      const pass = screen.queryByRole('button', { name: 'Pass' })
      if (pass !== null && (enabled.length === 0 || random() < passChance)) {
        await click(pass)
        continue
      }
      if (enabled.length > 0) {
        await click(enabled[Math.floor(random() * enabled.length)])
      }
    }

    const over = screen.getByRole('region', { name: 'Game over' })
    expect(over.textContent).toMatch(/wins|Draw/)
    expect(handovers).toBeGreaterThan(2)
    console.info(`play-through: ${steps} steps, ${handovers} handovers. ${over.querySelector('h2')?.textContent}; ${over.querySelector('p')?.textContent} ${over.querySelector('ul')?.textContent}`)
  })
})

function isEnabledAction(button: HTMLElement): boolean {
  return button.classList.contains('action') && !button.hasAttribute('disabled') && button.getAttribute('aria-disabled') !== 'true'
}

// Keep X at 0, take the first production option, pick highlighted targets until Confirm unlocks.
async function completeChoice(choice: HTMLElement) {
  const confirm = within(choice).getByRole('button', { name: 'Confirm' })
  for (const target of document.querySelectorAll<HTMLElement>('[aria-pressed="false"].card--target')) {
    if (!confirm.hasAttribute('disabled')) {
      break
    }
    await click(target)
  }
  if (confirm.hasAttribute('disabled')) {
    await click(within(choice).getByRole('button', { name: 'Cancel' }))
    return
  }
  await click(confirm)
}

async function click(element: HTMLElement) {
  await act(async () => {
    fireEvent.click(element)
  })
}

// Waits until no request is in flight: nothing says "Loading" and no button is busy.
async function settle() {
  await waitFor(
    () => {
      expect(screen.queryByText(/Loading/)).toBeNull()
    },
    { timeout: 10_000 },
  )
  await act(async () => {
    await new Promise((resolve) => setTimeout(resolve, 5))
  })
}

function seeded(seed: number): () => number {
  let state = seed
  return () => {
    state = (state * 1103515245 + 12345) % 2147483648
    return state / 2147483648
  }
}
