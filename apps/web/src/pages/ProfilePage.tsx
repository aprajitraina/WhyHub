import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { userApi, type UserActivity, type UserProfile, type UserSession } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

export function ProfilePage() {
  const navigate = useNavigate();
  const [profile, setProfile] = useState<UserProfile | null>(null);
  const [sessions, setSessions] = useState<UserSession[]>([]);
  const [activity, setActivity] = useState<UserActivity[]>([]);
  const [displayName, setDisplayName] = useState('');
  const [bio, setBio] = useState('');
  const [timeZoneId, setTimeZoneId] = useState('UTC');
  const [locale, setLocale] = useState('en-US');
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!isAuthenticated()) {
      navigate('/login');
      return;
    }

    const tokens = getTokens();
    if (!tokens) {
      navigate('/login');
      return;
    }

    void loadData(tokens.accessToken);
  }, [navigate]);

  async function loadData(accessToken: string) {
    setLoading(true);
    setError(null);

    try {
      const [profileData, sessionData, activityData] = await Promise.all([
        userApi.getProfile(accessToken),
        userApi.listSessions(accessToken),
        userApi.listActivity(accessToken),
      ]);

      setProfile(profileData);
      setDisplayName(profileData.displayName);
      setBio(profileData.bio ?? '');
      setTimeZoneId(profileData.timeZoneId);
      setLocale(profileData.locale);
      setSessions(sessionData);
      setActivity(activityData.items);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load profile');
    } finally {
      setLoading(false);
    }
  }

  async function withToken(action: (accessToken: string) => Promise<void>) {
    const tokens = getTokens();
    if (!tokens) {
      navigate('/login');
      return;
    }

    setError(null);
    setMessage(null);

    try {
      await action(tokens.accessToken);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Request failed');
    }
  }

  if (loading) {
    return <div className="mx-auto max-w-4xl px-6 py-16 text-slate-300">Loading profile…</div>;
  }

  return (
    <div className="mx-auto max-w-4xl px-6 py-12">
      <div className="mb-8 flex items-center justify-between">
        <div>
          <p className="text-sm font-semibold uppercase tracking-[0.2em] text-blue-300">Account</p>
          <h1 className="mt-2 text-3xl font-semibold text-white">Profile & settings</h1>
        </div>
        <Link to="/" className="text-sm text-blue-300 hover:text-blue-200">
          Back home
        </Link>
      </div>

      {error ? <p className="mb-4 text-sm text-red-300">{error}</p> : null}
      {message ? <p className="mb-4 text-sm text-emerald-300">{message}</p> : null}

      <div className="grid gap-6 lg:grid-cols-2">
        <section className="rounded-2xl border border-white/10 bg-white/5 p-6">
          <h2 className="text-lg font-semibold text-white">Profile</h2>
          <p className="mt-1 text-sm text-slate-300">{profile?.email}</p>

          {profile?.avatarUrl ? (
            <img src={profile.avatarUrl} alt="Avatar" className="mt-4 h-20 w-20 rounded-full object-cover" />
          ) : null}

          <form
            className="mt-6 space-y-4"
            onSubmit={(event) => {
              event.preventDefault();
              void withToken(async (accessToken) => {
                const updated = await userApi.updateProfile(accessToken, { displayName, bio });
                setProfile(updated);
                setMessage('Profile updated.');
              });
            }}
          >
            <label className="block space-y-2">
              <span className="text-sm text-slate-200">Display name</span>
              <input
                value={displayName}
                onChange={(event) => setDisplayName(event.target.value)}
                className="w-full rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white"
              />
            </label>
            <label className="block space-y-2">
              <span className="text-sm text-slate-200">Bio</span>
              <textarea
                value={bio}
                onChange={(event) => setBio(event.target.value)}
                rows={4}
                className="w-full rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white"
              />
            </label>
            <button type="submit" className="rounded-xl bg-blue-500 px-4 py-2 font-medium text-white hover:bg-blue-400">
              Save profile
            </button>
          </form>

          <label className="mt-6 block">
            <span className="text-sm text-slate-200">Avatar</span>
            <input
              type="file"
              accept="image/png,image/jpeg,image/webp"
              className="mt-2 block w-full text-sm text-slate-300"
              onChange={(event) => {
                const file = event.target.files?.[0];
                if (!file) {
                  return;
                }

                void withToken(async (accessToken) => {
                  const updated = await userApi.uploadAvatar(accessToken, file);
                  setProfile(updated);
                  setMessage('Avatar uploaded.');
                });
              }}
            />
          </label>
        </section>

        <section className="rounded-2xl border border-white/10 bg-white/5 p-6">
          <h2 className="text-lg font-semibold text-white">Settings</h2>
          <form
            className="mt-6 space-y-4"
            onSubmit={(event) => {
              event.preventDefault();
              void withToken(async (accessToken) => {
                const updated = await userApi.updateSettings(accessToken, { timeZoneId, locale });
                setProfile(updated);
                setMessage('Settings updated.');
              });
            }}
          >
            <label className="block space-y-2">
              <span className="text-sm text-slate-200">Time zone</span>
              <input
                value={timeZoneId}
                onChange={(event) => setTimeZoneId(event.target.value)}
                className="w-full rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white"
              />
            </label>
            <label className="block space-y-2">
              <span className="text-sm text-slate-200">Locale</span>
              <input
                value={locale}
                onChange={(event) => setLocale(event.target.value)}
                className="w-full rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white"
              />
            </label>
            <button type="submit" className="rounded-xl bg-blue-500 px-4 py-2 font-medium text-white hover:bg-blue-400">
              Save settings
            </button>
          </form>
        </section>

        <section className="rounded-2xl border border-white/10 bg-white/5 p-6">
          <div className="flex items-center justify-between">
            <h2 className="text-lg font-semibold text-white">Sessions</h2>
            <button
              type="button"
              className="text-sm text-blue-300 hover:text-blue-200"
              onClick={() =>
                void withToken(async (accessToken) => {
                  const result = await userApi.revokeOtherSessions(accessToken);
                  const sessionData = await userApi.listSessions(accessToken);
                  setSessions(sessionData);
                  setMessage(`Revoked ${result.revokedCount} other session(s).`);
                })
              }
            >
              Revoke others
            </button>
          </div>
          <ul className="mt-4 space-y-3">
            {sessions.map((session) => (
              <li key={session.id} className="rounded-xl border border-white/10 px-4 py-3 text-sm text-slate-200">
                <div className="font-medium text-white">
                  {session.deviceInfo ?? 'Unknown device'}
                  {session.isCurrent ? ' · current' : ''}
                </div>
                <div className="text-slate-400">Created {new Date(session.createdAt).toLocaleString()}</div>
              </li>
            ))}
          </ul>
        </section>

        <section className="rounded-2xl border border-white/10 bg-white/5 p-6">
          <h2 className="text-lg font-semibold text-white">Recent activity</h2>
          <ul className="mt-4 space-y-3">
            {activity.map((item) => (
              <li key={item.id} className="rounded-xl border border-white/10 px-4 py-3 text-sm">
                <div className="font-medium text-white">{item.description}</div>
                <div className="text-slate-400">
                  {item.eventType} · {new Date(item.occurredAt).toLocaleString()}
                </div>
              </li>
            ))}
          </ul>
        </section>
      </div>
    </div>
  );
}
