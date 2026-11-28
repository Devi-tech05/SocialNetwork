import type { ChangeEvent, SubmitEvent } from 'react';
import { useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { login } from '../api/auth';
import { useAuth } from '../auth/AuthContext';

export function LoginPage()
{
    const [form, setForm] = useState({ email: '', password: '' });
    const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({});
    const [formError, setFormError] = useState<string | null>(null);
    const [submitting, setSubmitting] = useState(false);
    const navigate = useNavigate();
    const { session, signIn } = useAuth();

    if (session)
    {
        return <Navigate to={`/profile/${session.userId}`} replace />;
    }

    const handleChange = (e: ChangeEvent<HTMLInputElement>) =>
    {
        setForm({ ...form, [e.target.name]: e.target.value });
    };

    const errorsFor = (name: string): string[] =>
    {
        const key = Object.keys(fieldErrors).find((k) => k.toLowerCase() === name.toLowerCase());
        return key ? fieldErrors[key] : [];
    };

    const handleSubmit = async (e: SubmitEvent<HTMLFormElement>) =>
    {
        e.preventDefault();
        setSubmitting(true);
        setFieldErrors({});
        setFormError(null);

        const result = await login(form.email, form.password);

        if (result.kind === 'success')
        {
            signIn(result.session);
            navigate(`/profile/${result.session.userId}`);
            return;
        }
        else if (result.kind === 'validation')
        {
            setFieldErrors(result.errors);
        }
        else if (result.kind === 'invalidCredentials')
        {
            setFormError('ელფოსტა ან პაროლი არასწორია');
        }
        else if (result.kind === 'forbidden')
        {
            setFormError('ანგარიში დაბლოკილია');
        }
        else if (result.kind === 'locked')
        {
            setFormError('ძალიან ბევრი მცდელობა, სცადეთ 15 წუთში');
        }
        else
        {
            setFormError('დაფიქსირდა შეცდომა. სცადეთ მოგვიანებით.');
        }

        setSubmitting(false);
    };

    const fields = [
        { name: 'email', label: 'ელფოსტა', type: 'email' },
        { name: 'password', label: 'პაროლი', type: 'password' },
    ] as const;

    return (
        <main className="card">
            <h1>შესვლა</h1>

            {formError && <div className="alert error">{formError}</div>}

            <form onSubmit={handleSubmit} noValidate>
                {fields.map(({ name, label, type }) => (
                    <label key={name} className="field">
                        <span>{label}</span>
                        <input
                            name={name}
                            type={type}
                            value={form[name]}
                            onChange={handleChange}
                            disabled={submitting}
                        />
                        {errorsFor(name).map((message) => (
                            <small key={message} className="field-error">
                                {message}
                            </small>
                        ))}
                    </label>
                ))}

                <button type="submit" disabled={submitting}>
                    {submitting ? 'იგზავნება...' : 'შესვლა'}
                </button>
            </form>
        </main>
    );
}
