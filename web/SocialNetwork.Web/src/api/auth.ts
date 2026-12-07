import { getLanguage } from '../language';

export interface RegisterRequest
{
    email: string;
    firstName: string;
    lastName: string;
    password: string;
    confirmPassword: string;
    dateOfBirth: string;
}

export interface AuthSession
{
    userId: string;
    expiresAt?: string;
}

interface ProblemDetails
{
    title?: string;
    detail?: string;
    errors?: Record<string, string[]>;
}

export type RegisterResult =
    | { kind: 'success'; email: string; }
    | { kind: 'validation'; errors: Record<string, string[]>; }
    | { kind: 'conflict'; message: string; }
    | { kind: 'error'; };

export async function register(request: RegisterRequest): Promise<RegisterResult>
{
    try
    {
        const response = await fetch('/api/auth/register', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'Accept-Language': getLanguage() },
            body: JSON.stringify({ ...request, dateOfBirth: request.dateOfBirth || null }),
        });

        if (response.status === 202)
        {
            const body = (await response.json()) as { email: string; };
            return { kind: 'success', email: body.email };
        }

        if (response.status === 400)
        {
            const problem = (await response.json()) as ProblemDetails;
            return { kind: 'validation', errors: problem.errors ?? {} };
        }

        if (response.status === 409)
        {
            const problem = (await response.json()) as ProblemDetails;
            return { kind: 'conflict', message: problem.detail ?? 'ეს ელფოსტა უკვე დაკავებულია.' };
        }

        return { kind: 'error' };
    }
    catch
    {
        return { kind: 'error' };
    }
}

export type LoginResult =
    | { kind: 'success'; session: AuthSession; }
    | { kind: 'validation'; errors: Record<string, string[]>; }
    | { kind: 'invalidCredentials'; }
    | { kind: 'forbidden'; }
    | { kind: 'locked'; }
    | { kind: 'error'; };

export async function login(email: string, password: string): Promise<LoginResult>
{
    try
    {
        const response = await fetch('/api/auth/login', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, password }),
        });

        if (response.status === 200)
        {
            return { kind: 'success', session: (await response.json()) as AuthSession };
        }

        if (response.status === 400)
        {
            const problem = (await response.json()) as ProblemDetails;
            return { kind: 'validation', errors: problem.errors ?? {} };
        }

        if (response.status === 401)
        {
            return { kind: 'invalidCredentials' };
        }

        if (response.status === 403)
        {
            return { kind: 'forbidden' };
        }

        if (response.status === 423)
        {
            return { kind: 'locked' };
        }

        return { kind: 'error' };
    }
    catch
    {
        return { kind: 'error' };
    }
}

export type VerifyEmailResult =
    | { kind: 'success'; session: AuthSession; }
    | { kind: 'invalidCode'; }
    | { kind: 'forbidden'; }
    | { kind: 'error'; };

export async function verifyEmail(email: string, code: string): Promise<VerifyEmailResult>
{
    try
    {
        const response = await fetch('/api/auth/verify-email', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, code }),
        });

        if (response.status === 200)
        {
            return { kind: 'success', session: (await response.json()) as AuthSession };
        }

        if (response.status === 400)
        {
            return { kind: 'invalidCode' };
        }

        if (response.status === 403)
        {
            return { kind: 'forbidden' };
        }

        return { kind: 'error' };
    }
    catch
    {
        return { kind: 'error' };
    }
}

export async function resendCode(email: string): Promise<boolean>
{
    try
    {
        const response = await fetch('/api/auth/resend-code', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'Accept-Language': getLanguage() },
            body: JSON.stringify({ email }),
        });

        return response.status === 204;
    }
    catch
    {
        return false;
    }
}

export async function logout(): Promise<void>
{
    try
    {
        await fetch('/api/auth/logout', { method: 'POST' });
    }
    catch
    {
        // გასვლისას სერვერის შეცდომას არ ვითვალისწინებთ
    }
}

export type MeResult =
    | { kind: 'success'; userId: string; email: string; }
    | { kind: 'unauthorized'; }
    | { kind: 'error'; };

export async function me(): Promise<MeResult>
{
    try
    {
        const response = await fetch('/api/auth/me');

        if (response.status === 200)
        {
            const body = (await response.json()) as { userId: string; email: string; };
            return { kind: 'success', ...body };
        }

        if (response.status === 401)
        {
            return { kind: 'unauthorized' };
        }

        return { kind: 'error' };
    }
    catch
    {
        return { kind: 'error' };
    }
}
