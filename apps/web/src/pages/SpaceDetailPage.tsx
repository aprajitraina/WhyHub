import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { NotificationBell } from '../components/NotificationBell';
import { invitationsApi, spacesApi, type SpaceDetail, type SpaceMember } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

export function SpaceDetailPage() {
  const { spaceId } = useParams();
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const [space, setSpace] = useState<SpaceDetail | null>(null);
  const [members, setMembers] = useState<SpaceMember[]>([]);
  const [inviteEmail, setInviteEmail] = useState('');
  const [inviteRole, setInviteRole] = useState<'Member' | 'Admin' | 'Guest'>('Member');
  const [message, setMessage] = useState<string | null>(null);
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

    const token = searchParams.get('token');
    if (token) {
      void invitationsApi.accept(tokens.accessToken, token).then((result) => setMessage(result.message));
    }
  }, [navigate, searchParams, spaceId]);

  async function load(accessToken: string) {
    if (!spaceId) {
      return;
    }

    try {
      const [spaceData, memberData] = await Promise.all([
        spacesApi.get(accessToken, spaceId),
        spacesApi.listMembers(accessToken, spaceId),
      ]);
      setSpace(spaceData);
      setMembers(memberData);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load space');
    }
  }

  async function invite(event: React.FormEvent) {
    event.preventDefault();
    const tokens = getTokens();
    if (!tokens || !spaceId) {
      return;
    }

    setError(null);
    try {
      await spacesApi.invite(tokens.accessToken, spaceId, { email: inviteEmail, role: inviteRole });
      setMessage(`Invitation sent to ${inviteEmail}`);
      setInviteEmail('');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to send invitation');
    }
  }

  if (!space) {
    return <div className="px-6 py-16 text-slate-300">Loading space…</div>;
  }

  return (
    <div className="mx-auto max-w-4xl px-6 py-12">
      <div className="mb-8 flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-semibold text-white">{space.name}</h1>
          <p className="text-slate-400">{space.slug} · your role: {space.currentUserRole}</p>
        </div>
        <div className="flex items-center gap-4">
          <NotificationBell />
          <Link to={`/spaces/${spaceId}/chat`} className="text-sm text-blue-300 hover:text-blue-200">
            Open chat
          </Link>
          <Link to={`/spaces/${spaceId}/files`} className="text-sm text-blue-300 hover:text-blue-200">
            Browse files
          </Link>
          <Link to={`/spaces/${spaceId}/notes`} className="text-sm text-blue-300 hover:text-blue-200">
            Open notes
          </Link>
          <Link to={`/spaces/${spaceId}/tasks`} className="text-sm text-blue-300 hover:text-blue-200">
            Task board
          </Link>
          {(space.currentUserRole === 'Owner' || space.currentUserRole === 'Admin') && (
            <Link to={`/spaces/${spaceId}/audit`} className="text-sm text-blue-300 hover:text-blue-200">
              Audit log
            </Link>
          )}
          <Link to="/explorer" className="text-sm text-blue-300 hover:text-blue-200">
            Explorer
          </Link>
          <Link to="/spaces" className="text-sm text-blue-300 hover:text-blue-200">
            All spaces
          </Link>
        </div>
      </div>

      {space.description ? <p className="mb-6 text-slate-300">{space.description}</p> : null}
      {error ? <p className="mb-4 text-sm text-red-300">{error}</p> : null}
      {message ? <p className="mb-4 text-sm text-emerald-300">{message}</p> : null}

      <section className="mb-8 rounded-2xl border border-white/10 bg-white/5 p-6">
        <h2 className="text-lg font-semibold text-white">Invite member</h2>
        <form onSubmit={invite} className="mt-4 flex flex-wrap gap-3">
          <input
            type="email"
            value={inviteEmail}
            onChange={(event) => setInviteEmail(event.target.value)}
            placeholder="email@example.com"
            className="min-w-[240px] flex-1 rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white"
            required
          />
          <select
            value={inviteRole}
            onChange={(event) => setInviteRole(event.target.value as 'Member' | 'Admin' | 'Guest')}
            className="rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white"
          >
            <option value="Member">Member</option>
            <option value="Admin">Admin</option>
            <option value="Guest">Guest</option>
          </select>
          <button type="submit" className="rounded-xl bg-blue-500 px-4 py-3 font-medium text-white hover:bg-blue-400">
            Send invite
          </button>
        </form>
      </section>

      <section className="rounded-2xl border border-white/10 bg-white/5 p-6">
        <h2 className="text-lg font-semibold text-white">Members</h2>
        <ul className="mt-4 space-y-3">
          {members.map((member) => (
            <li key={member.userId} className="rounded-xl border border-white/10 px-4 py-3 text-sm text-slate-200">
              <div className="font-medium text-white">{member.displayName}</div>
              <div className="text-slate-400">
                {member.email} · {member.role}
              </div>
            </li>
          ))}
        </ul>
      </section>
    </div>
  );
}
