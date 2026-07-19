import { useMemo, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { AuthLayout, AuthLink, Field, SubmitButton, useFormSubmit } from '../components/AuthLayout';
import { authApi } from '../lib/api';

export function ResetPasswordPage() {
  const [searchParams] = useSearchParams();
  const initialEmail = useMemo(() => searchParams.get('email') ?? '', [searchParams]);
  const initialToken = useMemo(() => searchParams.get('token') ?? '', [searchParams]);

  const [email, setEmail] = useState(initialEmail);
  const [token, setToken] = useState(initialToken);
  const [newPassword, setNewPassword] = useState('');
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const onSubmit = useFormSubmit(async () => {
    setLoading(true);
    setError(null);
    setMessage(null);

    try {
      await authApi.resetPassword({ email, token, newPassword });
      setMessage('Password updated. You can sign in with your new password.');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Password reset failed');
    } finally {
      setLoading(false);
    }
  });

  return (
    <AuthLayout
      title="Reset password"
      subtitle="Use the token from your reset email to choose a new password."
      footer={<AuthLink to="/login">Back to sign in</AuthLink>}
    >
      <form className="space-y-5" onSubmit={onSubmit}>
        <Field id="email" label="Email" type="email" value={email} onChange={setEmail} autoComplete="email" />
        <Field id="token" label="Reset token" value={token} onChange={setToken} />
        <Field
          id="newPassword"
          label="New password"
          type="password"
          value={newPassword}
          onChange={setNewPassword}
          autoComplete="new-password"
        />
        {error ? <p className="text-sm text-red-300">{error}</p> : null}
        {message ? <p className="text-sm text-emerald-300">{message}</p> : null}
        <SubmitButton disabled={loading}>{loading ? 'Updating…' : 'Update password'}</SubmitButton>
      </form>
    </AuthLayout>
  );
}
