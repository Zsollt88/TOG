import { createContext, useContext } from 'react'

// While a choice is open, legal targets on either side of the table become clickable.
export interface Targeting {
  legal: ReadonlySet<string>
  picked: ReadonlySet<string>
  onToggle: (cardId: string) => void
}

export const TargetingContext = createContext<Targeting | null>(null)

// Extra props for a card tile: highlight, pressed state and click, or nothing when not a target.
export function useTargetable(instanceId: string | undefined) {
  const targeting = useContext(TargetingContext)
  if (targeting === null || instanceId === undefined || !targeting.legal.has(instanceId)) {
    return { className: '', props: {} }
  }

  const picked = targeting.picked.has(instanceId)
  let className = 'card--target'
  if (picked) {
    className += ' card--picked'
  }

  return {
    className,
    props: {
      role: 'button',
      tabIndex: 0,
      'aria-pressed': picked,
      onClick: () => targeting.onToggle(instanceId),
      onKeyDown: (event: { key: string; preventDefault: () => void }) => {
        if (event.key === 'Enter' || event.key === ' ') {
          event.preventDefault()
          targeting.onToggle(instanceId)
        }
      },
    },
  }
}
