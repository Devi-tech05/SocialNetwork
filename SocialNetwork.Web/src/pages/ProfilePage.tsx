import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import type { UserProfile } from '../api/profiles';
import { getProfile } from '../api/profiles';

const MAX_ATTEMPTS = 10;
const RETRY_DELAY_MS = 1000;

type State = { status: 'loading'; } | { status: 'ready'; profile: UserProfile; } | { status: 'failed'; };

const fmt = (iso: string) => new Date(iso).toLocaleDateString('ka-GE');

export function ProfilePage()
{
    const { userId } = useParams<{ userId: string; }>();
    return <ProfileView key={userId} userId={userId} />;
}

function ProfileView({ userId }: { userId: string | undefined; })
{
    const [state, setState] = useState<State>({ status: 'loading' });

    useEffect(() =>
    {
        if (!userId) return;
        let cancelled = false;
        let timer: ReturnType<typeof setTimeout>;

        const attempt = async (n: number) =>
        {
            const result = await getProfile(userId);
            if (cancelled) return;
            if (result.kind === 'success')
            {
                setState({ status: 'ready', profile: result.data });
            }
            else if (result.kind === 'notFound' && n < MAX_ATTEMPTS)
            {
                timer = setTimeout(() => attempt(n + 1), RETRY_DELAY_MS);
            }
            else
            {
                setState({ status: 'failed' });
            }
        };

        attempt(1);
        return () =>
        {
            cancelled = true;
            clearTimeout(timer);
        };
    }, [userId]);

    if (state.status === 'loading')
    {
        return (
            <main className="card">
                <p>პროფილი იქმნება...</p>
            </main>
        );
    }

    if (state.status === 'failed')
    {
        return (
            <main className="card">
                <div className="alert error">პროფილი ვერ მოიძებნა. სცადეთ მოგვიანებით.</div>
            </main>
        );
    }

    const p = state.profile;
    const location = [p.city, p.country].filter(Boolean).join(', ');

    return (
        <main className="card">
            <h1>
                {p.firstName} {p.lastName}
            </h1>
            {p.avatarUrl && (
                <p style={{ textAlign: 'center' }}>
                    <img
                        src={p.avatarUrl}
                        alt="ავატარი"
                        width={96}
                        height={96}
                        style={{ borderRadius: '50%' }}
                    />
                </p>
            )}
            {p.description && <p>{p.description}</p>}
            {p.dateOfBirth && <p>დაბადების თარიღი: {fmt(p.dateOfBirth)}</p>}
            {location && <p>მდებარეობა: {location}</p>}
            <p>რეგისტრაციის თარიღი: {fmt(p.registeredAt)}</p>
        </main>
    );
}
