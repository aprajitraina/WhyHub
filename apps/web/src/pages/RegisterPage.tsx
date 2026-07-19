import { useState } from 'react';
import { AuthLayout, AuthLink, Field, SubmitButton, useFormSubmit } from '../components/AuthLayout';
import { authApi } from '../lib/api';

export function RegisterPage() {
  const [displayName, setDisplayName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const onSubmit = useFormSubmit(async () => {
    setLoading(true);
    setError(null);
    setMessage(null);

    try {
      const response = await authApi.register({ email, password, displayName });
      setMessage(response.message);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Registration failed');
    } finally {
      setLoading(false);
    }
  });

  return (
    <AuthLayout
      title="Create account"
      subtitle="Start with email verification before your first sign in."
      footer={<AuthLink to="/login">Already have an account?</AuthLink>}
    >
      <form className="space-y-5" onSubmit={onSubmit}>
        <Field id="displayName" label="Display name" value={displayName} onChange={setDisplayName} autoComplete="name" />
        <Field id="email" label="Email" type="email" value={email} onChange={setEmail} autoComplete="email" />
        <Field
          id="password"
          label="Password"
          type="password"
          value={password}
          onChange={setPassword}
          autoComplete="new-password"
        />
        {error ? <p className="text-sm text-red-300">{error}</p> : null}
        {message ? <p className="text-sm text-emerald-300">{message}</p> : null}
        <SubmitButton disabled={loading}>{loading ? 'Creating account…' : 'Create account'}</SubmitButton>
      </form>
    </AuthLayout>
  );
}
