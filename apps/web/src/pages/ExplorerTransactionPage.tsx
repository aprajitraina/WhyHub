import { useEffect, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { explorerApi, type BlockchainTransaction } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

export function ExplorerTransactionPage() {
  const { transactionId } = useParams();
  const navigate = useNavigate();
  const [transaction, setTransaction] = useState<BlockchainTransaction | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!isAuthenticated() || !transactionId) {
      navigate('/login');
      return;
    }

    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    void load(tokens.accessToken, transactionId);
  }, [navigate, transactionId]);

  async function load(accessToken: string, id: string) {
    setError(null);
    try {
      const data = await explorerApi.getTransaction(accessToken, id);
      setTransaction(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load transaction');
    }
  }

  if (!transaction && !error) {
    return <div className="px-6 py-16 text-slate-300">Loading transaction…</div>;
  }

  if (!transaction) {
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
          <h1 className="text-3xl font-semibold text-white">Transaction</h1>
          <p className="mt-2 font-mono text-xs text-slate-400">{transaction.id}</p>
        </div>
        <Link to="/explorer" className="text-sm text-blue-300 hover:text-blue-200">
          Explorer home
        </Link>
      </div>

      <section className="space-y-4 rounded-2xl border border-white/10 bg-white/5 p-6 text-sm text-slate-200">
        <p>
          Content hash: <span className="font-mono text-xs">{transaction.contentHash}</span>
        </p>
        <p>
          Block:{' '}
          <Link
            to={`/explorer/blocks/${encodeURIComponent(transaction.blockHash)}`}
            className="font-mono text-xs text-blue-300 hover:text-blue-200"
          >
            {transaction.blockHash}
          </Link>
        </p>
        <p>
          Signature: <span className="font-mono text-xs">{transaction.signature}</span>
        </p>
        <p>Anchored at: {new Date(transaction.anchoredAt).toLocaleString()}</p>
        <div>
          <p className="mb-2 text-white">Metadata</p>
          <pre className="overflow-x-auto rounded-xl border border-white/10 bg-slate-950/60 p-4 text-xs text-slate-300">
            {formatMetadata(transaction.metadataJson)}
          </pre>
        </div>
      </section>
    </div>
  );
}

function formatMetadata(metadataJson: string) {
  try {
    return JSON.stringify(JSON.parse(metadataJson), null, 2);
  } catch {
    return metadataJson;
  }
}
