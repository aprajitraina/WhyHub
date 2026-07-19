import { useMemo, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { AuthLayout, AuthLink, Field, SubmitButton, useFormSubmit } from '../components/AuthLayout';
import { authApi } from '../lib/api';

export function VerifyEmailPage() {
  const [searchParams] = useSearchParams();
  const initialEmail = useMemo(() => searchParams.get('email') ?? '', [searchParams]);
  const initialToken = useMemo(() => searchParams.get('token') ?? '', [searchParams]);

  const [email, setEmail] = useState(initialEmail);
  const [token, setToken] = useState(initialToken);
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const onSubmit = useFormSubmit(async () => {
    setLoading(true);
    setError(null);
    setMessage(null);

    try {
      await authApi.verifyEmail({ email, token });
      setMessage('Email verified. You can sign in now.');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Verification failed');
    } finally {
      setLoading(false);
    }
  });

  const onResend = async () => {
    setLoading(true);
    setError(null);
    setMessage(null);

    try {
      const response = await authApi.resendVerification({ email });
      setMessage(response.message);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Could not resend verification email');
    } finally {
      setLoading(false);
    }
  };

  return (
    <AuthLayout
      title="Verify email"
      subtitle="Paste the token from your verification link or open the link directly."
      footer={<AuthLink to="/login">Back to sign in</AuthLink>}
    >
      <form className="space-y-5" onSubmit={onSubmit}>
        <Field id="email" label="Email" type="email" value={email} onChange={setEmail} autoComplete="email" />
        <Field id="token" label="Verification token" value={token} onChange={setToken} />
        {error ? <p className="text-sm text-red-300">{error}</p> : null}
        {message ? <p className="text-sm text-emerald-300">{message}</p> : null}
        <SubmitButton disabled={loading}>{loading ? 'Verifying…' : 'Verify email'}</SubmitButton>
      </form>
      <button
        type="button"
        onClick={onResend}
        disabled={loading || !email}
        className="mt-4 w-full text-sm text-blue-300 hover:text-blue-200 disabled:opacity-60"
      >
        Resend verification email
      </button>
    </AuthLayout>
  );
}
