import type { ReactNode } from 'react'

// Draws the action buttons for one card by its instance id; the board stays read-only without it.
export type RenderActions = (cardId: string) => ReactNode
