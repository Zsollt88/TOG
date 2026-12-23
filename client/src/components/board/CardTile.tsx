import type { ReactNode } from 'react'
import type { CardDefinitionView } from '../../types/cards'
import { formatCost, formatProduction } from './format'
import { useTargetable } from './targeting'

interface CardTileProps {
  // Needed to pick the card as a target; hand backs have none.
  instanceId?: string
  // Undefined when the card is hidden (an opponent's face-down building or hand card).
  definition: CardDefinitionView | undefined
  isUsed?: boolean
  isBlocked?: boolean
  isFaceDown?: boolean
  // Action buttons for this card, drawn under its text.
  children?: ReactNode
}

// One card as it lies on the table. Hidden cards render as a back with no details.
export function CardTile({ instanceId, definition, isUsed = false, isBlocked = false, isFaceDown = false, children }: CardTileProps) {
  const target = useTargetable(instanceId)
  if (definition === undefined) {
    return <div className={`card card--back ${target.className}`} aria-label="Hidden card" {...target.props} />
  }

  const classes = ['card']
  if (target.className !== '') {
    classes.push(target.className)
  }
  if (isUsed) {
    classes.push('card--used')
  }
  if (isBlocked) {
    classes.push('card--blocked')
  }
  if (isFaceDown) {
    classes.push('card--face-down')
  }

  return (
    <article className={classes.join(' ')} aria-label={definition.name} {...target.props}>
      <header className="card__head">
        <strong className="card__name">{definition.name}</strong>
        {definition.level !== null && <span className="card__level">{definition.level}</span>}
      </header>
      <p className="card__meta">{metaLine(definition)}</p>
      {definition.playCost !== null && <p className="card__cost">Cost: {formatCost(definition.playCost)}</p>}
      {definition.production !== null && definition.production.length > 0 && (
        <p className="card__production">Produces: {formatProduction(definition.production)}</p>
      )}
      {definition.abilityText !== '' && <p className="card__ability">{definition.abilityText}</p>}
      <ul className="card__flags">
        {isFaceDown && <li>Face down</li>}
        {isUsed && <li>Used</li>}
        {isBlocked && <li>Blocked</li>}
        {definition.pending && <li className="card__pending">Ability not implemented yet</li>}
      </ul>
      {children}
    </article>
  )
}

// "Person · Worker · capacity 2": the category plus whatever the card prints.
function metaLine(definition: CardDefinitionView): string {
  const parts: string[] = [definition.category]
  if (definition.faction !== null) {
    parts.push(definition.faction)
  }
  if (definition.capacityCost !== null) {
    parts.push(`capacity ${definition.capacityCost}`)
  }
  return parts.join(' · ')
}
