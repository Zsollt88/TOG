// Shared fetch helpers. Every non-2xx answer becomes an ApiError carrying the server's
// ProblemDetails text, so callers show the engine's own reason ("It is not your turn.").

interface ProblemDetails {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

export class ApiError extends Error {
  readonly status: number
  // Every validation message, e.g. all setup problems from POST /api/games.
  readonly problems: string[]

  constructor(status: number, message: string, problems: string[]) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.problems = problems
  }
}

const jsonHeaders = { Accept: 'application/json', 'Content-Type': 'application/json' }

export async function getJson<T>(url: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(url, { headers: { Accept: 'application/json' }, signal })
  return readJson<T>(response)
}

export async function postJson<T>(url: string, body: unknown, signal?: AbortSignal): Promise<T> {
  const response = await fetch(url, { method: 'POST', headers: jsonHeaders, body: JSON.stringify(body), signal })
  return readJson<T>(response)
}

async function readJson<T>(response: Response): Promise<T> {
  if (response.ok) {
    return (await response.json()) as T
  }

  throw await toApiError(response)
}

async function toApiError(response: Response): Promise<ApiError> {
  const fallback = `Request failed (HTTP ${response.status})`
  let problem: ProblemDetails = {}
  try {
    problem = (await response.json()) as ProblemDetails
  } catch {
    // Not a JSON body, e.g. the dev proxy can't reach the server.
    return new ApiError(response.status, fallback, [])
  }

  const problems = Object.values(problem.errors ?? {}).flat()
  const message = problem.detail ?? problems[0] ?? problem.title ?? fallback
  return new ApiError(response.status, message, problems)
}

// A readable message for anything a request can throw.
export function errorMessage(error: unknown): string {
  if (error instanceof Error) {
    return error.message
  }

  return String(error)
}
