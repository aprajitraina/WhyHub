import { useState } from 'react';
import { Link } from 'react-router-dom';
import { NotificationBell } from '../components/NotificationBell';
import { authApi } from '../lib/api';
import { clearTokens, getTokens, isAuthenticated } from '../lib/auth-storage';

export function HomePage() {
  const [signedIn, setSignedIn] = useState(isAuthenticated());
  const [status, setStatus] = useState<string | null>(null);

  const onLogout = async () => {
    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    try {
      await authApi.logout(tokens.accessToken, tokens.refreshToken);
      setStatus('Signed out successfully.');
    } catch {
      setStatus('Local session cleared.');
    } finally {
      clearTokens();
      setSignedIn(false);
    }
  };

  return (
    <div className="mx-auto flex min-h-screen max-w-3xl flex-col justify-center px-6 py-16">
      <p className="text-sm font-semibold uppercase tracking-[0.2em] text-blue-300">WhyHub</p>
      <h1 className="mt-3 text-4xl font-semibold text-white">Collaboration with verifiable context.</h1>
      <p className="mt-4 max-w-2xl text-slate-300">
        Milestone 4 authentication is wired end to end. Register, verify your email, sign in, and manage your session from
        here.
      </p>

      <div className="mt-8 flex flex-wrap items-center gap-3">
        {signedIn ? <NotificationBell /> : null}
        {signedIn ? (
          <>
            <Link
              to="/profile"
              className="rounded-xl bg-blue-500 px-5 py-3 font-medium text-white hover:bg-blue-400"
            >
              Profile
            </Link>
            <Link
              to="/spaces"
              className="rounded-xl border border-white/10 px-5 py-3 font-medium text-white hover:bg-white/5"
            >
              Spaces
            </Link>
            <Link
              to="/explorer"
              className="rounded-xl border border-white/10 px-5 py-3 font-medium text-white hover:bg-white/5"
            >
              Explorer
            </Link>
            <button
            type="button"
            onClick={onLogout}
            className="rounded-xl bg-white/10 px-5 py-3 font-medium text-white hover:bg-white/15"
          >
            Sign out
          </button>
          </>
        ) : (
          <>
            <Link
              to="/login"
              className="rounded-xl bg-blue-500 px-5 py-3 font-medium text-white hover:bg-blue-400"
            >
              Sign in
            </Link>
            <Link
              to="/register"
              className="rounded-xl border border-white/10 px-5 py-3 font-medium text-white hover:bg-white/5"
            >
              Create account
            </Link>
          </>
        )}
      </div>

      {status ? <p className="mt-6 text-sm text-emerald-300">{status}</p> : null}
    </div>
  );
}
