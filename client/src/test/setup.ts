import '@testing-library/jest-dom/vitest'
import { cleanup } from '@testing-library/react'
import { afterEach, vi } from 'vitest'

// Each test starts with a fresh DOM and no fetch stub left over.
afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})
