import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { explorerApi, type BlockchainBlockDetail } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

export function ExplorerBlockPage() {
  const { hash } = useParams();
  const navigate = useNavigate();
  const [block, setBlock] = useState<BlockchainBlockDetail | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!isAuthenticated() || !hash) {
      navigate('/login');
      return;
    }

    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    void load(tokens.accessToken, decodeURIComponent(hash));
  }, [hash, navigate]);

  async function load(accessToken: string, blockHash: string) {
    setError(null);
    try {
      const data = await explorerApi.getBlock(accessToken, blockHash);
      setBlock(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load block');
    }
  }

  if (!block && !error) {
    return <div className="px-6 py-16 text-slate-300">Loading block…</div>;
  }

  if (!block) {
    return (
      <div className="mx-auto max-w-4xl px-6 py-12">
        <p className="text-red-300">{error}</p>
        <Link to="/explorer" className="mt-4 inline-block text-blue-300 hover:text-blue-200">
          Back to explorer
        </Link>
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-4xl px-6 py-12">
      <div className="mb-8 flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-semibold text-white">Block #{block.index}</h1>
          <p className="mt-2 font-mono text-xs text-slate-400">{block.hash}</p>
        </div>
        <Link to="/explorer" className="text-sm text-blue-300 hover:text-blue-200">
          Explorer home
        </Link>
      </div>

      <section className="mb-8 rounded-2xl border border-white/10 bg-white/5 p-6 text-sm text-slate-200">
        <p>Previous hash: <span className="font-mono text-xs">{block.previousHash}</span></p>
        <p className="mt-2">Timestamp: {block.timestamp}</p>
        <p className="mt-2">Transactions: {block.transactions.length}</p>
      </section>

      <section className="rounded-2xl border border-white/10 bg-white/5 p-6">
        <h2 className="text-lg font-semibold text-white">Transactions</h2>
        <ul className="mt-4 space-y-3">
          {block.transactions.map((transaction) => (
            <li key={transaction.id} className="rounded-xl border border-white/10 px-4 py-3 text-sm">
              <div className="font-mono text-xs text-slate-400">{transaction.contentHash}</div>
              <Link
                to={`/explorer/transactions/${transaction.id}`}
                className="mt-2 inline-block text-blue-300 hover:text-blue-200"
              >
                View transaction
              </Link>
            </li>
          ))}
        </ul>
      </section>
    </div>
  );
}
