import { useEffect, useState } from 'react';
import { Link, Navigate, Route, Routes, useNavigate } from 'react-router-dom';
import { logout } from './api/auth';
import type { UserProfile } from './api/profiles';
import { getProfile } from './api/profiles';
import { useAuth } from './auth/AuthContext';
import { LanguageSwitcher } from './components/LanguageSwitcher';
import { LoginPage } from './pages/LoginPage';
import { ProfilePage } from './pages/ProfilePage';
import { RegisterPage } from './pages/RegisterPage';
import { VerifyEmailPage } from './pages/VerifyEmailPage';

function getInitials(profile: UserProfile | null): string
{
    if (!profile)
    {
        return '?';
    }
    return (profile.firstName[0] + profile.lastName[0]).toUpperCase();
}

function UserMenu({ userId }: { userId: string; })
{
    const [profile, setProfile] = useState<UserProfile | null>(null);
    const { signOut } = useAuth();
    const navigate = useNavigate();

    useEffect(() =>
    {
        getProfile(userId).then((result) =>
        {
            setProfile(result.kind === 'success' ? result.data : null);
        });
    }, [userId]);

    const handleLogout = async () =>
    {
        await logout();
        signOut();
        navigate('/login');
    };

    return (
        <div className="user-menu">
            <Link to={`/profile/${userId}`} className="avatar">
                {profile?.avatarUrl
                    ? <img src={profile.avatarUrl} alt="პროფილი" />
                    : getInitials(profile)}
            </Link>
            <button onClick={handleLogout}>გასვლა</button>
        </div>
    );
}

export default function App()
{
    const { session, loading } = useAuth();

    return (
        <>
            <header className="app-header">
                <strong>სოციალური ქსელი</strong>
                <div className="header-actions">
                    <LanguageSwitcher />
                    {loading
                        ? null
                        : session
                        ? <UserMenu userId={session.userId} />
                        : (
                            <nav>
                                <Link to="/login">შესვლა</Link>
                                <Link to="/register">რეგისტრაცია</Link>
                            </nav>
                        )}
                </div>
            </header>
            {loading ? <p>იტვირთება...</p> : (
                <Routes>
                    <Route path="/register" element={<RegisterPage />} />
                    <Route path="/profile/:userId" element={<ProfilePage />} />
                    <Route path="/login" element={<LoginPage />} />
                    <Route path="/verify-email" element={<VerifyEmailPage />} />
                    <Route path="*" element={<Navigate to="/register" replace />} />
                </Routes>
            )}
        </>
    );
}
