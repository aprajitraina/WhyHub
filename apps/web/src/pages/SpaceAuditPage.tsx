import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { auditApi, spacesApi, type AuditEventItem, type BlockchainVerifyResult } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

export function SpaceAuditPage() {
  const { spaceId } = useParams();
  const navigate = useNavigate();
  const [spaceName, setSpaceName] = useState('');
  const [events, setEvents] = useState<AuditEventItem[]>([]);
  const [verifyByEventId, setVerifyByEventId] = useState<Record<string, BlockchainVerifyResult>>({});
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

    setError(null);

    try {
      const [space, auditPage] = await Promise.all([
        spacesApi.get(accessToken, spaceId),
        auditApi.list(accessToken, spaceId),
      ]);

      setSpaceName(space.name);
      setEvents(auditPage.items);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load audit log');
    }
  }

  async function verifyEvent(auditEventId: string) {
    const tokens = getTokens();
    if (!tokens || !spaceId) {
      return;
    }

    try {
      const result = await auditApi.verify(tokens.accessToken, spaceId, auditEventId);
      setVerifyByEventId((current) => ({ ...current, [auditEventId]: result }));
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Verification failed');
    }
  }

  return (
    <div className="mx-auto max-w-5xl px-6 py-12">
      <div className="mb-8 flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-3xl font-semibold text-white">Audit log</h1>
          <p className="mt-2 text-slate-400">{spaceName}</p>
        </div>
        <div className="flex items-center gap-4 text-sm">
          <Link to={`/spaces/${spaceId}`} className="text-blue-300 hover:text-blue-200">
            Space home
          </Link>
          <Link to="/explorer" className="text-blue-300 hover:text-blue-200">
            Explorer
          </Link>
        </div>
      </div>

      {error ? <p className="mb-4 text-sm text-red-300">{error}</p> : null}

      <section className="rounded-2xl border border-white/10 bg-white/5 p-6">
        {events.length === 0 ? (
          <p className="text-slate-400">No audit events yet.</p>
        ) : (
          <ul className="space-y-4">
            {events.map((event) => {
              const verification = verifyByEventId[event.id];

              return (
                <li key={event.id} className="rounded-xl border border-white/10 px-4 py-4 text-sm text-slate-200">
                  <div className="flex flex-wrap items-start justify-between gap-3">
                    <div>
                      <div className="font-medium text-white">{event.action}</div>
                      <div className="mt-1 text-slate-400">
                        {event.resourceType} · {new Date(event.occurredAt).toLocaleString()}
                      </div>
                      <div className="mt-2 font-mono text-xs text-slate-500">{event.contentHash}</div>
                    </div>
                    <div className="text-right">
                      {event.chainTxId ? (
                        <Link
                          to={`/explorer/transactions/${event.chainTxId}`}
                          className="text-blue-300 hover:text-blue-200"
                        >
                          View on chain
                        </Link>
                      ) : (
                        <span className="text-amber-300">Pending anchor</span>
                      )}
                    </div>
                  </div>

                  {event.chainBlockHash ? (
                    <p className="mt-2">
                      Block:{' '}
                      <Link
                        to={`/explorer/blocks/${encodeURIComponent(event.chainBlockHash)}`}
                        className="font-mono text-xs text-blue-300 hover:text-blue-200"
                      >
                        {event.chainBlockHash}
                      </Link>
                    </p>
                  ) : null}

                  <div className="mt-3 flex flex-wrap items-center gap-3">
                    <button
                      type="button"
                      onClick={() => void verifyEvent(event.id)}
                      className="rounded-lg border border-white/10 px-3 py-2 text-xs text-white hover:bg-white/5"
                    >
                      Verify integrity
                    </button>
                    {verification ? (
                      <span className={verification.valid ? 'text-emerald-300' : 'text-amber-300'}>
                        {verification.valid ? 'Verified on chain' : 'Not verified'}
                      </span>
                    ) : null}
                  </div>
                </li>
              );
            })}
          </ul>
        )}
      </section>
    </div>
  );
}
