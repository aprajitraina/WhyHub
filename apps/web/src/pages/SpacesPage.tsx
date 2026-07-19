import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { NotificationBell } from '../components/NotificationBell';
import { spacesApi, type SpaceSummary } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

export function SpacesPage() {
  const navigate = useNavigate();
  const [spaces, setSpaces] = useState<SpaceSummary[]>([]);
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!isAuthenticated()) {
      navigate('/login');
      return;
    }

    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    void spacesApi.list(tokens.accessToken).then(setSpaces).catch((err: Error) => setError(err.message));
  }, [navigate]);

  async function createSpace(event: React.FormEvent) {
    event.preventDefault();
    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    setError(null);
    try {
      const created = await spacesApi.create(tokens.accessToken, { name, description: description || null });
      navigate(`/spaces/${created.id}`);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to create space');
    }
  }

  return (
    <div className="mx-auto max-w-4xl px-6 py-12">
      <div className="mb-8 flex items-center justify-between">
        <h1 className="text-3xl font-semibold text-white">Spaces</h1>
        <div className="flex items-center gap-3">
          <NotificationBell />
          <Link to="/" className="text-sm text-blue-300 hover:text-blue-200">
            Home
          </Link>
        </div>
      </div>

      <form onSubmit={createSpace} className="mb-10 rounded-2xl border border-white/10 bg-white/5 p-6 space-y-4">
        <h2 className="text-lg font-semibold text-white">Create a space</h2>
        <input
          value={name}
          onChange={(event) => setName(event.target.value)}
          placeholder="Space name"
          className="w-full rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white"
          required
        />
        <textarea
          value={description}
          onChange={(event) => setDescription(event.target.value)}
          placeholder="Description (optional)"
          rows={3}
          className="w-full rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white"
        />
        {error ? <p className="text-sm text-red-300">{error}</p> : null}
        <button type="submit" className="rounded-xl bg-blue-500 px-4 py-2 font-medium text-white hover:bg-blue-400">
          Create space
        </button>
      </form>

      <ul className="space-y-3">
        {spaces.map((space) => (
          <li key={space.id}>
            <Link
              to={`/spaces/${space.id}`}
              className="block rounded-2xl border border-white/10 bg-white/5 px-5 py-4 hover:bg-white/10"
            >
              <div className="font-medium text-white">{space.name}</div>
              <div className="text-sm text-slate-400">
                {space.slug} · {space.currentUserRole}
              </div>
            </Link>
          </li>
        ))}
      </ul>
    </div>
  );
}
