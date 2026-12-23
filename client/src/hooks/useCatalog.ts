import { useEffect, useState } from 'react'
import { fetchCards, fetchTowns } from '../api/cardsClient'
import { errorMessage } from '../api/http'
import type { Catalog, CardDefinitionView } from '../types/cards'
import type { Remote } from '../types/remote'

// Loads the towns and every card once; the catalog is static for the server's lifetime.
export function useCatalog(): Remote<Catalog> {
  const [state, setState] = useState<Remote<Catalog>>({ kind: 'loading' })

  useEffect(() => {
    const controller = new AbortController()

    Promise.all([fetchTowns(controller.signal), fetchCards(controller.signal)])
      .then(([towns, cards]) => {
        setState({ kind: 'ready', value: { towns, cards: indexById(cards) } })
      })
      .catch((error: unknown) => {
        // StrictMode unmounts once in dev; ignore that cancelled request.
        if (controller.signal.aborted) {
          return
        }
        setState({ kind: 'error', message: errorMessage(error) })
      })

    return () => {
      controller.abort()
    }
  }, [])

  return state
}

function indexById(cards: CardDefinitionView[]): ReadonlyMap<string, CardDefinitionView> {
  const byId = new Map<string, CardDefinitionView>()
  for (const card of cards) {
    byId.set(card.id, card)
  }
  return byId
}
