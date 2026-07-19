const ACCESS_TOKEN_KEY = 'whyhub.accessToken';
const REFRESH_TOKEN_KEY = 'whyhub.refreshToken';

export type StoredTokens = {
  accessToken: string;
  refreshToken: string;
};

function readFromStorage(storage: Storage): StoredTokens | null {
  const accessToken = storage.getItem(ACCESS_TOKEN_KEY);
  const refreshToken = storage.getItem(REFRESH_TOKEN_KEY);

  if (!accessToken || !refreshToken) {
    return null;
  }

  return { accessToken, refreshToken };
}

export function saveTokens(tokens: StoredTokens, remember = true): void {
  clearTokens();
  const storage = remember ? localStorage : sessionStorage;
  storage.setItem(ACCESS_TOKEN_KEY, tokens.accessToken);
  storage.setItem(REFRESH_TOKEN_KEY, tokens.refreshToken);
}

export function getTokens(): StoredTokens | null {
  return readFromStorage(localStorage) ?? readFromStorage(sessionStorage);
}

export function clearTokens(): void {
  localStorage.removeItem(ACCESS_TOKEN_KEY);
  localStorage.removeItem(REFRESH_TOKEN_KEY);
  sessionStorage.removeItem(ACCESS_TOKEN_KEY);
  sessionStorage.removeItem(REFRESH_TOKEN_KEY);
}

export function isAuthenticated(): boolean {
  return getTokens() !== null;
}
