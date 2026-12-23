import type { Catalog, CardDefinitionView } from '../types/cards'
import { card } from './fakeServer'

// A small catalog for board tests, with one card of every shape the board draws.
export function testCatalog(extra: CardDefinitionView[] = []): Catalog {
  const cards = [
    card('furnace', { name: 'Furnace', production: [{ gold: 0, common: 1, rare: 0 }] }),
    card('alloy', { name: 'Alloy', level: 'II', production: [{ gold: 1, common: 2, rare: 0 }, { gold: 1, common: 0, rare: 1 }] }),
    card('engineer', {
      name: 'Engineer',
      category: 'Person',
      level: null,
      capacityCost: 2,
      playCost: { gold: 2, common: 0, rare: 0, variable: null },
      abilityText: 'Reveal a building for free.',
    }),
    card('hunter', { name: 'Hunter', category: 'Person', level: null, pending: true, abilityText: 'Hunt.' }),
    ...extra,
  ]
  const byId = new Map<string, CardDefinitionView>()
  for (const definition of cards) {
    byId.set(definition.id, definition)
  }
  return { towns: ['8th', 'Ice Tusk'], cards: byId }
}
