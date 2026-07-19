import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { notesApi, spacesApi, type NoteSummary } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

export function SpaceNotesPage() {
  const { spaceId } = useParams();
  const navigate = useNavigate();
  const [spaceName, setSpaceName] = useState('');
  const [canCreate, setCanCreate] = useState(true);
  const [notes, setNotes] = useState<NoteSummary[]>([]);
  const [title, setTitle] = useState('');
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!isAuthenticated() || !spaceId) {
      navigate('/login');
      return;
    }

    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    void load(tokens.accessToken);
  }, [navigate, spaceId]);

  async function load(accessToken: string) {
    if (!spaceId) {
      return;
    }

    try {
      const [space, page] = await Promise.all([
        spacesApi.get(accessToken, spaceId),
        notesApi.list(accessToken, spaceId),
      ]);
      setSpaceName(space.name);
      setCanCreate(space.currentUserRole !== 'Guest');
      setNotes(page.items);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load notes');
    }
  }

  async function createNote(event: React.FormEvent) {
    event.preventDefault();
    const tokens = getTokens();
    if (!tokens || !spaceId || !title.trim() || !canCreate) {
      return;
    }

    setError(null);
    try {
      const note = await notesApi.create(tokens.accessToken, spaceId, {
        title: title.trim(),
        contentMarkdown: '',
      });
      navigate(`/spaces/${spaceId}/notes/${note.id}`);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to create note');
    }
  }

  return (
    <div className="mx-auto max-w-4xl px-6 py-12">
      <div className="mb-8 flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-semibold text-white">{spaceName || 'Notes'}</h1>
          <p className="text-slate-400">Collaborative markdown notes</p>
        </div>
        <Link to={`/spaces/${spaceId}`} className="text-sm text-blue-300 hover:text-blue-200">
          Space settings
        </Link>
      </div>

      {error ? <p className="mb-4 text-sm text-red-300">{error}</p> : null}

      {canCreate ? (
        <form onSubmit={createNote} className="mb-8 flex gap-3">
          <input
            value={title}
            onChange={(event) => setTitle(event.target.value)}
            placeholder="New note title"
            className="flex-1 rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white"
            required
          />
          <button type="submit" className="rounded-xl bg-blue-500 px-5 py-3 font-medium text-white hover:bg-blue-400">
            Create
          </button>
        </form>
      ) : null}

      <ul className="space-y-3">
        {notes.map((note) => (
          <li key={note.id}>
            <Link
              to={`/spaces/${spaceId}/notes/${note.id}`}
              className="block rounded-xl border border-white/10 bg-white/5 px-4 py-3 hover:bg-white/10"
            >
              <div className="font-medium text-white">{note.title}</div>
              <div className="text-sm text-slate-400">
                {note.authorDisplayName} · v{note.currentVersion} · updated {new Date(note.updatedAt).toLocaleString()}
              </div>
            </Link>
          </li>
        ))}
        {notes.length === 0 ? <li className="text-sm text-slate-400">No notes yet.</li> : null}
      </ul>
    </div>
  );
}
