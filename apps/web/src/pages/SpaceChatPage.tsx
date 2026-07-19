import { useCallback, useEffect, useRef, useState } from 'react';
import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { chatApi, spacesApi, type ChatMessage } from '../lib/api';
import { getTokens, isAuthenticated } from '../lib/auth-storage';

const API_BASE = import.meta.env.VITE_API_BASE_URL ?? '';

export function SpaceChatPage() {
  const { spaceId } = useParams();
  const navigate = useNavigate();
  const [spaceName, setSpaceName] = useState('');
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [draft, setDraft] = useState('');
  const [connectionState, setConnectionState] = useState<HubConnectionState>(HubConnectionState.Disconnected);
  const [typingUsers, setTypingUsers] = useState<string[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [canSend, setCanSend] = useState(true);
  const connectionRef = useRef<HubConnection | null>(null);
  const messagesEndRef = useRef<HTMLDivElement | null>(null);
  const typingTimeoutRef = useRef<number | null>(null);

  const scrollToBottom = useCallback(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, []);

  useEffect(() => {
    if (!isAuthenticated() || !spaceId) {
      navigate('/login');
      return;
    }

    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    let cancelled = false;
    let connection: HubConnection | null = null;

    async function bootstrap() {
      try {
        const [space, page] = await Promise.all([
          spacesApi.get(tokens!.accessToken, spaceId!),
          chatApi.listMessages(tokens!.accessToken, spaceId!),
        ]);

        if (cancelled) {
          return;
        }

        setSpaceName(space.name);
        setCanSend(space.currentUserRole !== 'Guest');
        setMessages(page.items);

        connection = new HubConnectionBuilder()
          .withUrl(`${API_BASE}/hubs/v1/chat`, {
            accessTokenFactory: () => tokens!.accessToken,
          })
          .withAutomaticReconnect()
          .build();

        connection.on('ReceiveMessage', (message: ChatMessage) => {
          setMessages((current) => {
            const existingIndex = current.findIndex((item) => item.id === message.id);
            if (existingIndex >= 0) {
              const next = [...current];
              next[existingIndex] = message;
              return next;
            }

            return [...current, message];
          });
        });

        connection.on('UserTyping', (payload: { userId: string; displayName: string; isTyping: boolean }) => {
          setTypingUsers((current) => {
            if (payload.isTyping) {
              return current.includes(payload.displayName) ? current : [...current, payload.displayName];
            }

            return current.filter((name) => name !== payload.displayName);
          });
        });

        connection.on('MessageRead', () => {
          // Read receipts can be surfaced in a later iteration.
        });

        connection.onreconnecting(() => setConnectionState(HubConnectionState.Reconnecting));
        connection.onreconnected(async () => {
          setConnectionState(HubConnectionState.Connected);
          await connection?.invoke('JoinSpace', spaceId);
        });
        connection.onclose(() => setConnectionState(HubConnectionState.Disconnected));

        await connection.start();
        setConnectionState(connection.state);
        await connection.invoke('JoinSpace', spaceId);
        connectionRef.current = connection;
      } catch (err) {
        if (!cancelled) {
          setError(err instanceof Error ? err.message : 'Failed to connect to chat');
        }
      }
    }

    void bootstrap();

    return () => {
      cancelled = true;
      if (typingTimeoutRef.current) {
        window.clearTimeout(typingTimeoutRef.current);
      }

      if (connection) {
        void connection.invoke('LeaveSpace', spaceId).finally(() => connection?.stop());
      }
    };
  }, [navigate, spaceId]);

  useEffect(() => {
    scrollToBottom();
  }, [messages, scrollToBottom]);

  async function sendMessage(event: React.FormEvent) {
    event.preventDefault();
    const tokens = getTokens();
    const trimmed = draft.trim();

    if (!tokens || !spaceId || !trimmed || !canSend) {
      return;
    }

    setError(null);
    setDraft('');

    const connection = connectionRef.current;
    if (connection?.state === HubConnectionState.Connected) {
      try {
        await connection.invoke('SendMessage', spaceId, trimmed);
        return;
      } catch {
        // Fall back to REST when the hub is unavailable.
      }
    }

    try {
      const message = await chatApi.sendMessage(tokens.accessToken, spaceId, trimmed);
      setMessages((current) => [...current, message]);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to send message');
      setDraft(trimmed);
    }
  }

  function handleDraftChange(value: string) {
    setDraft(value);

    const connection = connectionRef.current;
    if (!connection || connection.state !== HubConnectionState.Connected || !spaceId) {
      return;
    }

    void connection.invoke('Typing', spaceId, true);

    if (typingTimeoutRef.current) {
      window.clearTimeout(typingTimeoutRef.current);
    }

    typingTimeoutRef.current = window.setTimeout(() => {
      void connection.invoke('Typing', spaceId, false);
    }, 1200);
  }

  return (
    <div className="mx-auto flex h-[calc(100vh-4rem)] max-w-4xl flex-col px-6 py-8">
      <div className="mb-4 flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-semibold text-white">{spaceName || 'Chat'}</h1>
          <p className="text-sm text-slate-400">
            {connectionState === HubConnectionState.Connected ? 'Live' : 'Connecting…'}
            {typingUsers.length > 0 ? ` · ${typingUsers.join(', ')} typing…` : ''}
          </p>
        </div>
        <Link to={`/spaces/${spaceId}`} className="text-sm text-blue-300 hover:text-blue-200">
          Space settings
        </Link>
      </div>

      {error ? <p className="mb-3 text-sm text-red-300">{error}</p> : null}

      <div className="flex-1 space-y-3 overflow-y-auto rounded-2xl border border-white/10 bg-white/5 p-4">
        {messages.map((message) => (
          <article key={message.id} className="rounded-xl border border-white/10 px-4 py-3">
            <div className="text-sm font-medium text-white">{message.senderDisplayName}</div>
            <p className="mt-1 text-slate-200">{message.isDeleted ? 'Message deleted' : message.content}</p>
            <time className="mt-2 block text-xs text-slate-500">
              {new Date(message.createdAt).toLocaleString()}
            </time>
          </article>
        ))}
        <div ref={messagesEndRef} />
      </div>

      <form onSubmit={sendMessage} className="mt-4 flex gap-3">
        <input
          type="text"
          value={draft}
          onChange={(event) => handleDraftChange(event.target.value)}
          placeholder={canSend ? 'Type a message…' : 'Guests can only read messages'}
          disabled={!canSend}
          className="flex-1 rounded-xl border border-white/10 bg-slate-950/60 px-4 py-3 text-white disabled:opacity-60"
        />
        <button
          type="submit"
          disabled={!canSend || !draft.trim()}
          className="rounded-xl bg-blue-500 px-5 py-3 font-medium text-white hover:bg-blue-400 disabled:opacity-60"
        >
          Send
        </button>
      </form>
    </div>
  );
}
