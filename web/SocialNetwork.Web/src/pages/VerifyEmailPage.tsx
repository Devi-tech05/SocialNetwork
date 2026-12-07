import type { ChangeEvent, SubmitEvent } from 'react';
import { useEffect, useState } from 'react';
import { Navigate, useLocation, useNavigate } from 'react-router-dom';
import { resendCode, verifyEmail } from '../api/auth';
import { useAuth } from '../auth/AuthContext';

const codeLength = 6;
const resendCooldownSeconds = 40;
const genericError = 'დაფიქსირდა შეცდომა. სცადეთ მოგვიანებით.';

export function VerifyEmailPage()
{
    const [code, setCode] = useState('');
    const [formError, setFormError] = useState<string | null>(null);
    const [info, setInfo] = useState<string | null>(null);
    const [submitting, setSubmitting] = useState(false);
    const [resending, setResending] = useState(false);
    const [secondsLeft, setSecondsLeft] = useState(resendCooldownSeconds);
    const navigate = useNavigate();
    const { session, signIn } = useAuth();
    const email = (useLocation().state as { email?: string; } | null)?.email;
    const coolingDown = secondsLeft > 0;

    useEffect(() =>
    {
        if (!coolingDown)
        {
            return;
        }

        const timer = setInterval(() => setSecondsLeft((s) => s - 1), 1000);
        return () => clearInterval(timer);
    }, [coolingDown]);

    if (session)
    {
        return <Navigate to={`/profile/${session.userId}`} replace />;
    }

    if (!email)
    {
        return <Navigate to="/login" replace />;
    }

    const handleChange = (e: ChangeEvent<HTMLInputElement>) =>
    {
        setCode(e.target.value.replace(/\D/g, '').slice(0, codeLength));
    };

    const handleSubmit = async (e: SubmitEvent<HTMLFormElement>) =>
    {
        e.preventDefault();
        if (submitting || code.length !== codeLength)
        {
            return;
        }

        setSubmitting(true);
        setFormError(null);
        setInfo(null);

        const result = await verifyEmail(email, code);

        if (result.kind === 'success')
        {
            signIn(result.session);
            navigate(`/profile/${result.session.userId}`);
            return;
        }
        else if (result.kind === 'invalidCode')
        {
            setFormError('კოდი არასწორია ან ვადა გაუვიდა');
        }
        else if (result.kind === 'forbidden')
        {
            setFormError('ანგარიში დაბლოკილია');
        }
        else
        {
            setFormError(genericError);
        }

        setSubmitting(false);
    };

    const handleResend = async () =>
    {
        setResending(true);
        setFormError(null);
        setInfo(null);

        if (await resendCode(email))
        {
            setInfo('ახალი კოდი გაიგზავნა');
            setCode('');
            setSecondsLeft(resendCooldownSeconds);
        }
        else
        {
            setFormError(genericError);
        }

        setResending(false);
    };

    return (
        <main className="card">
            <h1>ელფოსტის დადასტურება</h1>

            <p>დადასტურების კოდი გამოგზავნილია {email}-ზე. კოდი მოქმედებს 5 წუთი.</p>
            <p><small>თუ კოდს 24 საათში არ დაადასტურებთ, რეგისტრაცია გაუქმდება.</small></p>

            {formError && <div className="alert error">{formError}</div>}
            {info && <div className="alert success">{info}</div>}

            <form onSubmit={handleSubmit} noValidate>
                <label className="field">
                    <span>კოდი</span>
                    <input
                        name="code"
                        type="text"
                        inputMode="numeric"
                        autoComplete="one-time-code"
                        maxLength={codeLength}
                        value={code}
                        onChange={handleChange}
                        disabled={submitting}
                    />
                </label>

                <button type="submit" disabled={submitting || code.length !== codeLength}>
                    {submitting ? 'იგზავნება...' : 'დადასტურება'}
                </button>

                {coolingDown && <p>ხელახლა გაგზავნა შესაძლებელია {secondsLeft} წამში</p>}

                <button type="button" onClick={handleResend} disabled={coolingDown || resending || submitting}>
                    კოდის ხელახლა გაგზავნა
                </button>
            </form>
        </main>
    );
}
