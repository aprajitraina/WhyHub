import { useSearchParams } from 'react-router-dom';
import { invitationsApi } from '../lib/api';
import { getTokens } from '../lib/auth-storage';
import { useState } from 'react';
import { Link } from 'react-router-dom';

export function AcceptInvitationPage() {
  const [searchParams] = useSearchParams();
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);

  async function accept() {
    const tokens = getTokens();
    const token = searchParams.get('token');

    if (!tokens || !token) {
      setError('Sign in first, then open the invitation link again.');
      return;
    }

    try {
      const result = await invitationsApi.accept(tokens.accessToken, token);
      setMessage(result.message);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Could not accept invitation');
    }
  }

  return (
    <div className="mx-auto max-w-lg px-6 py-16 text-center">
      <h1 className="text-2xl font-semibold text-white">Space invitation</h1>
      <p className="mt-3 text-slate-300">Accept the invitation to join this workspace.</p>
      <button
        type="button"
        onClick={() => void accept()}
        className="mt-6 rounded-xl bg-blue-500 px-5 py-3 font-medium text-white hover:bg-blue-400"
      >
        Accept invitation
      </button>
      {error ? <p className="mt-4 text-sm text-red-300">{error}</p> : null}
      {message ? <p className="mt-4 text-sm text-emerald-300">{message}</p> : null}
      <p className="mt-6 text-sm">
        <Link to="/spaces" className="text-blue-300 hover:text-blue-200">
          Go to spaces
        </Link>
      </p>
    </div>
  );
}
