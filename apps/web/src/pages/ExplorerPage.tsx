import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { explorerApi, type BlockchainBlockSummary, type BlockchainVerifyResult } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

export function ExplorerPage() {
  const navigate = useNavigate();
  const [blocks, setBlocks] = useState<BlockchainBlockSummary[]>([]);
  const [contentHash, setContentHash] = useState('');
  const [verifyResult, setVerifyResult] = useState<BlockchainVerifyResult | null>(null);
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

    void loadBlocks(tokens.accessToken);
  }, [navigate]);

  async function loadBlocks(accessToken: string) {
    setError(null);
    try {
      const page = await explorerApi.listBlocks(accessToken);
      setBlocks(page.items);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load blocks');
    }
  }

  async function verify(event: React.FormEvent) {
    event.preventDefault();
    const tokens = getTokens();
    if (!tokens || !contentHash.trim()) {
      return;
    }

    setError(null);
    setVerifyResult(null);

    try {
      const result = await explorerApi.verify(tokens.accessToken, contentHash.trim());
      setVerifyResult(result);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Verification failed');
    }
  }

  return (
    <div className="mx-auto max-w-5xl px-6 py-12">
      <div className="mb-8 flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-semibold text-white">Blockchain Explorer</h1>
          <p className="mt-2 text-slate-400">Browse anchored audit blocks and verify content hashes.</p>
        </div>
        <Link to="/spaces" className="text-sm text-blue-300 hover:text-blue-200">
          Back to spaces
        </Link>
      </div>

      {error ? <p className="mb-4 text-sm text-red-300">{error}</p> : null}

      <section className="mb-8 rounded-2xl border border-white/10 bg-white/5 p-6">
        <h2 className="text-lg font-semibold text-white">Verify content hash</h2>
        <form onSubmit={verify} className="mt-4 flex flex-wrap gap-3">
          <input
            type="text"
            value={contentHash}
            onChange={(event) => setContentHash(event.target.value)}
            placeholder="sha256:..."
            className="min-w-[320px] flex-1 rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 font-mono text-sm text-white"
            required
          />
          <button type="submit" className="rounded-xl bg-blue-500 px-4 py-3 font-medium text-white hover:bg-blue-400">
            Verify
          </button>
        </form>

        {verifyResult ? (
          <div className="mt-4 rounded-xl border border-white/10 bg-slate-950/40 p-4 text-sm text-slate-200">
            <p className={verifyResult.valid ? 'text-emerald-300' : 'text-amber-300'}>
              {verifyResult.valid ? 'Valid anchor on chain' : 'Hash not found or signature invalid'}
            </p>
            {verifyResult.txId ? (
              <p className="mt-2">
                Transaction:{' '}
                <Link to={`/explorer/transactions/${verifyResult.txId}`} className="text-blue-300 hover:text-blue-200">
                  {verifyResult.txId}
                </Link>
              </p>
            ) : null}
            {verifyResult.blockHash ? (
              <p className="mt-1">
                Block:{' '}
                <Link to={`/explorer/blocks/${encodeURIComponent(verifyResult.blockHash)}`} className="text-blue-300 hover:text-blue-200">
                  {verifyResult.blockHash}
                </Link>
              </p>
            ) : null}
          </div>
        ) : null}
      </section>

      <section className="rounded-2xl border border-white/10 bg-white/5 p-6">
        <h2 className="text-lg font-semibold text-white">Blocks</h2>
        <ul className="mt-4 space-y-3">
          {blocks.map((block) => (
            <li key={block.hash} className="rounded-xl border border-white/10 px-4 py-3 text-sm">
              <div className="flex flex-wrap items-center justify-between gap-2">
                <div>
                  <div className="font-medium text-white">Block #{block.index}</div>
                  <div className="mt-1 font-mono text-xs text-slate-400">{block.hash}</div>
                </div>
                <div className="text-right text-slate-300">
                  <div>{block.transactionCount} transaction(s)</div>
                  <div className="text-xs text-slate-500">{block.timestamp}</div>
                </div>
              </div>
              <Link
                to={`/explorer/blocks/${encodeURIComponent(block.hash)}`}
                className="mt-2 inline-block text-blue-300 hover:text-blue-200"
              >
                View block
              </Link>
            </li>
          ))}
        </ul>
      </section>
    </div>
  );
}
