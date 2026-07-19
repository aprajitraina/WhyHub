import { useEffect, useRef, useState } from 'react';
import { Link } from 'react-router-dom';
import { notificationsApi, type NotificationItem } from '../lib/api';
import { getTokens } from '../lib/auth-storage';

export function NotificationBell() {
  const [open, setOpen] = useState(false);
  const [unreadCount, setUnreadCount] = useState(0);
  const [items, setItems] = useState<NotificationItem[]>([]);
  const [error, setError] = useState<string | null>(null);
  const containerRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    void refreshUnreadCount();

    const interval = window.setInterval(() => {
      void refreshUnreadCount();
    }, 30_000);

    return () => window.clearInterval(interval);
  }, []);

  useEffect(() => {
    function handleClickOutside(event: MouseEvent) {
      if (!containerRef.current?.contains(event.target as Node)) {
        setOpen(false);
      }
    }

    if (open) {
      document.addEventListener('mousedown', handleClickOutside);
    }

    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, [open]);

  async function refreshUnreadCount() {
    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    try {
      const result = await notificationsApi.unreadCount(tokens.accessToken);
      setUnreadCount(result.count);
    } catch {
      // Ignore polling errors in the header widget.
    }
  }

  async function openPanel() {
    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    setOpen((current) => !current);
    setError(null);

    if (!open) {
      try {
        const [page, count] = await Promise.all([
          notificationsApi.list(tokens.accessToken, 1, 10, true),
          notificationsApi.unreadCount(tokens.accessToken),
        ]);
        setItems(page.items);
        setUnreadCount(count.count);
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to load notifications');
      }
    }
  }

  async function markRead(notification: NotificationItem) {
    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    await notificationsApi.markRead(tokens.accessToken, notification.id);
    setItems((current) => current.filter((item) => item.id !== notification.id));
    setUnreadCount((current) => Math.max(0, current - 1));
  }

  async function markAllRead() {
    const tokens = getTokens();
    if (!tokens) {
      return;
    }

    await notificationsApi.markAllRead(tokens.accessToken);
    setItems([]);
    setUnreadCount(0);
  }

  return (
    <div ref={containerRef} className="relative">
      <button
        type="button"
        onClick={() => void openPanel()}
        className="relative rounded-xl border border-white/10 px-3 py-2 text-sm text-white hover:bg-white/5"
        aria-label="Notifications"
      >
        Bell
        {unreadCount > 0 ? (
          <span className="absolute -right-1 -top-1 flex h-5 min-w-5 items-center justify-center rounded-full bg-blue-500 px-1 text-xs font-semibold text-white">
            {unreadCount > 9 ? '9+' : unreadCount}
          </span>
        ) : null}
      </button>

      {open ? (
        <div className="absolute right-0 z-50 mt-2 w-96 rounded-2xl border border-white/10 bg-slate-950 p-4 shadow-xl">
          <div className="mb-3 flex items-center justify-between">
            <h2 className="text-sm font-semibold text-white">Notifications</h2>
            {items.length > 0 ? (
              <button
                type="button"
                onClick={() => void markAllRead()}
                className="text-xs text-blue-300 hover:text-blue-200"
              >
                Mark all read
              </button>
            ) : null}
          </div>

          {error ? <p className="mb-2 text-xs text-red-300">{error}</p> : null}

          {items.length === 0 ? (
            <p className="text-sm text-slate-400">No unread notifications.</p>
          ) : (
            <ul className="max-h-80 space-y-2 overflow-y-auto">
              {items.map((notification) => (
                <li key={notification.id} className="rounded-xl border border-white/10 px-3 py-3 text-sm">
                  <div className="font-medium text-white">{notification.title}</div>
                  <p className="mt-1 text-slate-400">{notification.message}</p>
                  <div className="mt-2 flex items-center gap-3">
                    {notification.actionUrl ? (
                      <Link
                        to={toAppPath(notification.actionUrl)}
                        onClick={() => void markRead(notification)}
                        className="text-xs text-blue-300 hover:text-blue-200"
                      >
                        Open
                      </Link>
                    ) : null}
                    <button
                      type="button"
                      onClick={() => void markRead(notification)}
                      className="text-xs text-slate-400 hover:text-slate-200"
                    >
                      Mark read
                    </button>
                  </div>
                </li>
              ))}
            </ul>
          )}
        </div>
      ) : null}
    </div>
  );
}

function toAppPath(actionUrl: string) {
  try {
    const url = new URL(actionUrl);
    return `${url.pathname}${url.search}`;
  } catch {
    return actionUrl;
  }
}
