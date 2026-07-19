import { useState } from 'react';
import { AuthLayout, AuthLink, Field, SubmitButton, useFormSubmit } from '../components/AuthLayout';
import { authApi } from '../lib/api';

export function ForgotPasswordPage() {
  const [email, setEmail] = useState('');
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const onSubmit = useFormSubmit(async () => {
    setLoading(true);
    setError(null);
    setMessage(null);

    try {
      const response = await authApi.forgotPassword({ email });
      setMessage(response.message);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Request failed');
    } finally {
      setLoading(false);
    }
  });

  return (
    <AuthLayout
      title="Forgot password"
      subtitle="We will email a reset link if the account exists."
      footer={<AuthLink to="/login">Back to sign in</AuthLink>}
    >
      <form className="space-y-5" onSubmit={onSubmit}>
        <Field id="email" label="Email" type="email" value={email} onChange={setEmail} autoComplete="email" />
        {error ? <p className="text-sm text-red-300">{error}</p> : null}
        {message ? <p className="text-sm text-emerald-300">{message}</p> : null}
        <SubmitButton disabled={loading}>{loading ? 'Sending…' : 'Send reset link'}</SubmitButton>
      </form>
    </AuthLayout>
  );
}
