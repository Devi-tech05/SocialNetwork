import type { ReactNode } from 'react';
import { createContext, useContext, useEffect, useState } from 'react';
import type { AuthSession } from '../api/auth';
import { me } from '../api/auth';

interface AuthContextValue
{
    session: AuthSession | null;
    loading: boolean;
    signIn: (session: AuthSession) => void;
    signOut: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode; })
{
    const [session, setSession] = useState<AuthSession | null>(null);
    const [loading, setLoading] = useState(true);

    const signIn = (newSession: AuthSession) => setSession(newSession);
    const signOut = () => setSession(null);

    // გაშვებისას cookie-ით ვკითხულობთ სერვერს, შესულია თუ არა მომხმარებელი
    useEffect(() =>
    {
        me().then((result) =>
        {
            setSession(result.kind === 'success' ? { userId: result.userId } : null);
            setLoading(false);
        });
    }, []);

    return (
        <AuthContext.Provider value={{ session, loading, signIn, signOut }}>
            {children}
        </AuthContext.Provider>
    );
}

// eslint-disable-next-line react-refresh/only-export-components
export function useAuth(): AuthContextValue
{
    const context = useContext(AuthContext);
    if (!context)
    {
        throw new Error('useAuth must be used inside AuthProvider');
    }
    return context;
}
