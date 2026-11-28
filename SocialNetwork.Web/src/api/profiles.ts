export interface UserProfile
{
    firstName: string;
    lastName: string;
    description: string | null;
    avatarUrl: string | null;
    dateOfBirth: string | null;
    city: string | null;
    country: string | null;
    isActive: boolean;
    registeredAt: string;
}

export type ProfileResult = { kind: 'success'; data: UserProfile; } | { kind: 'notFound'; } | {
    kind: 'error';
};

export async function getProfile(userId: string): Promise<ProfileResult>
{
    try
    {
        const response = await fetch(`/api/profiles/${encodeURIComponent(userId)}`);
        if (response.status === 200)
        {
            return { kind: 'success', data: (await response.json()) as UserProfile };
        }
        if (response.status === 404)
        {
            return { kind: 'notFound' };
        }
        return { kind: 'error' };
    }
    catch
    {
        return { kind: 'error' };
    }
}
