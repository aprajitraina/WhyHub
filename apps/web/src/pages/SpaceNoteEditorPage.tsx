import { useEffect, useMemo, useRef, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { marked } from 'marked';
import { notesApi, type NoteDetail, type NoteVersionItem } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

export function SpaceNoteEditorPage() {
  const { spaceId, noteId } = useParams();
  const navigate = useNavigate();
  const [note, setNote] = useState<NoteDetail | null>(null);
  const [title, setTitle] = useState('');
  const [content, setContent] = useState('');
  const [versions, setVersions] = useState<NoteVersionItem[]>([]);
  const [saveState, setSaveState] = useState<'idle' | 'saving' | 'saved' | 'error'>('idle');
  const [error, setError] = useState<string | null>(null);
  const [selectedVersion, setSelectedVersion] = useState<number | null>(null);
  const debounceRef = useRef<number | null>(null);
  const latestPayloadRef = useRef({ title: '', content: '' });

  const previewHtml = useMemo(() => {
    const markdown = selectedVersion
      ? versions.find((version) => version.versionNumber === selectedVersion)?.contentMarkdown ?? content
      : content;

    return marked.parse(markdown, { async: false }) as string;
  }, [content, selectedVersion, versions]);

  useEffect(() => {
    if (!isAuthenticated() || !spaceId || !noteId) {
      navigate('/login');
      return;
    }

    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    void load(tokens.accessToken);
  }, [navigate, noteId, spaceId]);

  useEffect(() => {
    latestPayloadRef.current = { title, content };

    if (!note) {
      return;
    }

    if (title === note.title && content === note.contentMarkdown) {
      return;
    }

    if (debounceRef.current) {
      window.clearTimeout(debounceRef.current);
    }

    debounceRef.current = window.setTimeout(() => {
      void autosave();
    }, 1000);

    return () => {
      if (debounceRef.current) {
        window.clearTimeout(debounceRef.current);
      }
    };
  }, [title, content, note]);

  async function load(accessToken: string) {
    if (!spaceId || !noteId) {
      return;
    }

    try {
      const [noteData, versionData] = await Promise.all([
        notesApi.get(accessToken, spaceId, noteId),
        notesApi.listVersions(accessToken, spaceId, noteId),
      ]);

      setNote(noteData);
      setTitle(noteData.title);
      setContent(noteData.contentMarkdown);
      setVersions(versionData);
      setSelectedVersion(null);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load note');
    }
  }

  async function autosave() {
    const tokens = getTokens();
    if (!tokens || !spaceId || !noteId) {
      return;
    }

    const payload = latestPayloadRef.current;
    setSaveState('saving');
    setError(null);

    try {
      const updated = await notesApi.update(tokens.accessToken, spaceId, noteId, {
        title: payload.title,
        contentMarkdown: payload.content,
      });

      const versionData = await notesApi.listVersions(tokens.accessToken, spaceId, noteId);
      setNote(updated);
      setVersions(versionData);
      setSaveState('saved');
      setSelectedVersion(null);
    } catch (err) {
      setSaveState('error');
      setError(err instanceof Error ? err.message : 'Autosave failed');
    }
  }

  if (!note) {
    return <div className="px-6 py-16 text-slate-300">Loading note…</div>;
  }

  return (
    <div className="mx-auto max-w-6xl px-6 py-10">
      <div className="mb-6 flex items-center justify-between">
        <div>
          <p className="text-sm text-slate-400">
            {saveState === 'saving' ? 'Saving…' : saveState === 'saved' ? 'Saved' : 'Autosave enabled'}
            {' · '}v{note.currentVersion}
          </p>
        </div>
        <Link to={`/spaces/${spaceId}/notes`} className="text-sm text-blue-300 hover:text-blue-200">
          All notes
        </Link>
      </div>

      {error ? <p className="mb-4 text-sm text-red-300">{error}</p> : null}

      <input
        value={title}
        onChange={(event) => setTitle(event.target.value)}
        className="mb-4 w-full rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-2xl font-semibold text-white"
      />

      <div className="grid gap-6 lg:grid-cols-[2fr_1fr]">
        <div className="grid gap-6 md:grid-cols-2">
          <textarea
            value={content}
            onChange={(event) => setContent(event.target.value)}
            className="min-h-[420px] rounded-2xl border border-white/10 bg-slate-950/60 p-4 font-mono text-sm text-slate-100"
            placeholder="Write markdown…"
          />
          <article
            className="prose prose-invert min-h-[420px] max-w-none rounded-2xl border border-white/10 bg-white/5 p-4"
            dangerouslySetInnerHTML={{ __html: previewHtml }}
          />
        </div>

        <aside className="rounded-2xl border border-white/10 bg-white/5 p-4">
          <h2 className="text-lg font-semibold text-white">Version history</h2>
          <ul className="mt-4 space-y-2">
            {versions.map((version) => (
              <li key={version.id}>
                <button
                  type="button"
                  onClick={() => setSelectedVersion(version.versionNumber)}
                  className={`w-full rounded-xl border px-3 py-2 text-left text-sm ${
                    selectedVersion === version.versionNumber
                      ? 'border-blue-400 bg-blue-500/10 text-white'
                      : 'border-white/10 text-slate-200 hover:bg-white/5'
                  }`}
                >
                  <div>Version {version.versionNumber}</div>
                  <div className="text-xs text-slate-400">
                    {version.editedByDisplayName} · {new Date(version.createdAt).toLocaleString()}
                  </div>
                </button>
              </li>
            ))}
          </ul>
          {selectedVersion ? (
            <button
              type="button"
              onClick={() => setSelectedVersion(null)}
              className="mt-4 text-sm text-blue-300 hover:text-blue-200"
            >
              Back to current draft
            </button>
          ) : null}
        </aside>
      </div>
    </div>
  );
}
