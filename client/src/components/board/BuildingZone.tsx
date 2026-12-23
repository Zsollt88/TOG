import type { Catalog } from '../../types/cards'
import type { BuildingLevel, BuildingView } from '../../types/game'
import { CardTile } from './CardTile'

interface BuildingZoneProps {
  buildings: BuildingView[]
  catalog: Catalog
}

const levels: BuildingLevel[] = ['I', 'II', 'III']

// The building zone grouped by level; the level of a hidden building is public.
export function BuildingZone({ buildings, catalog }: BuildingZoneProps) {
  return (
    <section className="zone" aria-label="Buildings">
      <h4>Buildings</h4>
      <div className="zone__levels">
        {levels.map((level) => (
          <div key={level} className="zone__level" aria-label={`Level ${level}`}>
            <span className="zone__level-name">Level {level}</span>
            <div className="zone__cards">
              {buildings
                .filter((building) => building.level === level)
                .map((building) => (
                  <CardTile
                    key={building.instanceId}
                    definition={lookup(catalog, building.definitionId)}
                    isUsed={building.isUsed}
                    isBlocked={building.isBlocked}
                    isFaceDown={!building.isFaceUp}
                  />
                ))}
            </div>
          </div>
        ))}
      </div>
    </section>
  )
}

function lookup(catalog: Catalog, definitionId: string | null) {
  if (definitionId === null) {
    return undefined
  }
  return catalog.cards.get(definitionId)
}
