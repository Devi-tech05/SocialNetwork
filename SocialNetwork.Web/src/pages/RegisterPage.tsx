import type { ChangeEvent, SubmitEvent } from 'react';
import { useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import type { RegisterRequest } from '../api/auth';
import { register } from '../api/auth';
import { useAuth } from '../auth/AuthContext';

type FieldName = keyof RegisterRequest;

const fields: { name: FieldName; label: string; type: string; }[] = [
    { name: 'email', label: 'ელფოსტა', type: 'email' },
    { name: 'firstName', label: 'სახელი', type: 'text' },
    { name: 'lastName', label: 'გვარი', type: 'text' },
    { name: 'dateOfBirth', label: 'დაბადების თარიღი', type: 'date' },
    { name: 'password', label: 'პაროლი', type: 'password' },
    { name: 'confirmPassword', label: 'გაიმეორეთ პაროლი', type: 'password' },
];

const emptyForm: RegisterRequest = {
    email: '',
    firstName: '',
    lastName: '',
    dateOfBirth: '',
    password: '',
    confirmPassword: '',
};

export function RegisterPage()
{
    const [form, setForm] = useState<RegisterRequest>(emptyForm);
    const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({});
    const [formError, setFormError] = useState<string | null>(null);
    const navigate = useNavigate();
    const { session, signIn } = useAuth();
    const [submitting, setSubmitting] = useState(false);

    const handleChange = (e: ChangeEvent<HTMLInputElement>) =>
    {
        setForm({ ...form, [e.target.name]: e.target.value });
    };

    const errorsFor = (name: FieldName): string[] =>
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

        const result = await register(form);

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
        else if (result.kind === 'conflict')
        {
            setFormError(result.message);
        }
        else
        {
            setFormError('დაფიქსირდა შეცდომა. სცადეთ მოგვიანებით.');
        }

        setSubmitting(false);
    };

    if (session)
    {
        return <Navigate to={`/profile/${session.userId}`} replace />;
    }

    return (
        <main className="card">
            <h1>რეგისტრაცია</h1>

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
                    {submitting ? 'იგზავნება...' : 'რეგისტრაცია'}
                </button>
            </form>
        </main>
    );
}
