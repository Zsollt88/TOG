// Any value loaded from the server; the UI switches on `kind` (client/CLAUDE.md).
export type Remote<T> =
  | { kind: 'loading' }
  | { kind: 'ready'; value: T }
  | { kind: 'error'; message: string }
