import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { filesApi, spacesApi, type FolderItem, type SpaceFileItem } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

export function SpaceFilesPage() {
  const { spaceId } = useParams();
  const navigate = useNavigate();
  const [spaceName, setSpaceName] = useState('');
  const [canUpload, setCanUpload] = useState(true);
  const [currentFolderId, setCurrentFolderId] = useState<string | null>(null);
  const [folders, setFolders] = useState<FolderItem[]>([]);
  const [files, setFiles] = useState<SpaceFileItem[]>([]);
  const [newFolderName, setNewFolderName] = useState('');
  const [uploadProgress, setUploadProgress] = useState<number | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [message, setMessage] = useState<string | null>(null);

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
  }, [currentFolderId, navigate, spaceId]);

  async function load(accessToken: string) {
    if (!spaceId) {
      return;
    }

    setError(null);

    try {
      const [space, folderData, fileData] = await Promise.all([
        spacesApi.get(accessToken, spaceId),
        filesApi.listFolders(accessToken, spaceId, currentFolderId),
        filesApi.listFiles(accessToken, spaceId, currentFolderId),
      ]);

      setSpaceName(space.name);
      setCanUpload(space.currentUserRole !== 'Guest');
      setFolders(folderData);
      setFiles(fileData.items);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load files');
    }
  }

  async function createFolder(event: React.FormEvent) {
    event.preventDefault();
    const tokens = getTokens();
    if (!tokens || !spaceId || !newFolderName.trim()) {
      return;
    }

    setError(null);
    try {
      await filesApi.createFolder(tokens.accessToken, spaceId, {
        name: newFolderName.trim(),
        parentFolderId: currentFolderId,
      });
      setNewFolderName('');
      await load(tokens.accessToken);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to create folder');
    }
  }

  async function handleUpload(event: React.ChangeEvent<HTMLInputElement>) {
    const tokens = getTokens();
    const file = event.target.files?.[0];

    if (!tokens || !spaceId || !file || !canUpload) {
      return;
    }

    setError(null);
    setMessage(null);
    setUploadProgress(0);

    try {
      await filesApi.uploadFile(tokens.accessToken, spaceId, file, currentFolderId, setUploadProgress);
      setMessage(`Uploaded ${file.name}`);
      await load(tokens.accessToken);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to upload file');
    } finally {
      setUploadProgress(null);
      event.target.value = '';
    }
  }

  async function handleDownload(file: SpaceFileItem) {
    const tokens = getTokens();
    if (!tokens || !spaceId) {
      return;
    }

    const response = await filesApi.download(tokens.accessToken, spaceId, file.id);
    if (!response.ok) {
      setError('Failed to download file');
      return;
    }

    const blob = await response.blob();
    const url = URL.createObjectURL(blob);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = file.name;
    anchor.click();
    URL.revokeObjectURL(url);
  }

  async function handleNewVersion(fileId: string, event: React.ChangeEvent<HTMLInputElement>) {
    const tokens = getTokens();
    const file = event.target.files?.[0];

    if (!tokens || !spaceId || !file || !canUpload) {
      return;
    }

    setUploadProgress(0);
    setError(null);

    try {
      await filesApi.uploadVersion(tokens.accessToken, spaceId, fileId, file, setUploadProgress);
      setMessage(`Uploaded new version of ${file.name}`);
      await load(tokens.accessToken);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to upload version');
    } finally {
      setUploadProgress(null);
      event.target.value = '';
    }
  }

  return (
    <div className="mx-auto max-w-5xl px-6 py-12">
      <div className="mb-8 flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-semibold text-white">{spaceName || 'Files'}</h1>
          <p className="text-slate-400">
            {currentFolderId ? 'Inside folder' : 'Space root'}
            {uploadProgress !== null ? ` · uploading ${uploadProgress}%` : ''}
          </p>
        </div>
        <div className="flex items-center gap-4">
          {currentFolderId ? (
            <button
              type="button"
              onClick={() => setCurrentFolderId(null)}
              className="text-sm text-blue-300 hover:text-blue-200"
            >
              Back to root
            </button>
          ) : null}
          <Link to={`/spaces/${spaceId}`} className="text-sm text-blue-300 hover:text-blue-200">
            Space settings
          </Link>
        </div>
      </div>

      {error ? <p className="mb-4 text-sm text-red-300">{error}</p> : null}
      {message ? <p className="mb-4 text-sm text-emerald-300">{message}</p> : null}

      <section className="mb-8 grid gap-6 md:grid-cols-2">
        <div className="rounded-2xl border border-white/10 bg-white/5 p-6">
          <h2 className="text-lg font-semibold text-white">New folder</h2>
          <form onSubmit={createFolder} className="mt-4 flex gap-3">
            <input
              value={newFolderName}
              onChange={(event) => setNewFolderName(event.target.value)}
              placeholder="Folder name"
              disabled={!canUpload}
              className="flex-1 rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white disabled:opacity-60"
            />
            <button
              type="submit"
              disabled={!canUpload}
              className="rounded-xl bg-blue-500 px-4 py-3 font-medium text-white hover:bg-blue-400 disabled:opacity-60"
            >
              Create
            </button>
          </form>
        </div>

        <div className="rounded-2xl border border-white/10 bg-white/5 p-6">
          <h2 className="text-lg font-semibold text-white">Upload file</h2>
          <label className="mt-4 inline-flex cursor-pointer rounded-xl bg-blue-500 px-4 py-3 font-medium text-white hover:bg-blue-400 disabled:opacity-60">
            Choose file
            <input type="file" className="hidden" onChange={handleUpload} disabled={!canUpload} />
          </label>
        </div>
      </section>

      <section className="mb-8 rounded-2xl border border-white/10 bg-white/5 p-6">
        <h2 className="text-lg font-semibold text-white">Folders</h2>
        <ul className="mt-4 space-y-3">
          {folders.map((folder) => (
            <li key={folder.id}>
              <button
                type="button"
                onClick={() => setCurrentFolderId(folder.id)}
                className="w-full rounded-xl border border-white/10 px-4 py-3 text-left text-white hover:bg-white/5"
              >
                {folder.name}
              </button>
            </li>
          ))}
          {folders.length === 0 ? <li className="text-sm text-slate-400">No folders here.</li> : null}
        </ul>
      </section>

      <section className="rounded-2xl border border-white/10 bg-white/5 p-6">
        <h2 className="text-lg font-semibold text-white">Files</h2>
        <ul className="mt-4 space-y-3">
          {files.map((file) => (
            <li key={file.id} className="rounded-xl border border-white/10 px-4 py-3">
              <div className="flex flex-wrap items-center justify-between gap-3">
                <div>
                  <div className="font-medium text-white">{file.name}</div>
                  <div className="text-sm text-slate-400">
                    {file.uploadedByDisplayName} · v{file.currentVersion} · {(file.sizeBytes / 1024).toFixed(1)} KB
                  </div>
                </div>
                <div className="flex items-center gap-3">
                  <button
                    type="button"
                    onClick={() => void handleDownload(file)}
                    className="text-sm text-blue-300 hover:text-blue-200"
                  >
                    Download
                  </button>
                  {canUpload ? (
                    <label className="cursor-pointer text-sm text-blue-300 hover:text-blue-200">
                      New version
                      <input
                        type="file"
                        className="hidden"
                        onChange={(event) => void handleNewVersion(file.id, event)}
                      />
                    </label>
                  ) : null}
                </div>
              </div>
            </li>
          ))}
          {files.length === 0 ? <li className="text-sm text-slate-400">No files here.</li> : null}
        </ul>
      </section>
    </div>
  );
}
