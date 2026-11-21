export interface RegisterRequest {
  email: string
  firstName: string
  lastName: string
  password: string
  confirmPassword: string
  dateOfBirth: string
}

export interface RegisterResponse {
  userId: string
}

interface ProblemDetails {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

export type RegisterResult =
  | { kind: 'success'; data: RegisterResponse }
  | { kind: 'validation'; errors: Record<string, string[]> }
  | { kind: 'conflict'; message: string }
  | { kind: 'error' }

export async function register(request: RegisterRequest): Promise<RegisterResult> {
  try {
    const response = await fetch('/api/auth/register', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ ...request, dateOfBirth: request.dateOfBirth || null }),
    })

    if (response.status === 201) {
      return { kind: 'success', data: (await response.json()) as RegisterResponse }
    }

    if (response.status === 400) {
      const problem = (await response.json()) as ProblemDetails
      return { kind: 'validation', errors: problem.errors ?? {} }
    }

    if (response.status === 409) {
      const problem = (await response.json()) as ProblemDetails
      return { kind: 'conflict', message: problem.detail ?? 'ეს ელფოსტა უკვე დაკავებულია.' }
    }

    return { kind: 'error' }
  } catch {
    return { kind: 'error' }
  }
}
