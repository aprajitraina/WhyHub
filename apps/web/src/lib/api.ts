export type AuthTokens = {
  accessToken: string;
  refreshToken: string;
  sessionId: string;
  accessTokenExpiresAt: string;
  refreshTokenExpiresAt: string;
};

export type UserProfile = {
  id: string;
  email: string;
  displayName: string;
  bio?: string | null;
  avatarUrl?: string | null;
  timeZoneId: string;
  locale: string;
  emailVerified: boolean;
  createdAt: string;
  updatedAt: string;
};

export type UserSession = {
  id: string;
  deviceInfo?: string | null;
  createdAt: string;
  expiresAt: string;
  isCurrent: boolean;
};

export type UserActivity = {
  id: string;
  eventType: string;
  description: string;
  occurredAt: string;
};

export type PagedResult<T> = {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
};

export type SpaceSummary = {
  id: string;
  name: string;
  slug: string;
  description?: string | null;
  currentUserRole: string;
  createdAt: string;
  updatedAt: string;
};

export type SpaceDetail = SpaceSummary & {
  ownerId: string;
};

export type SpaceMember = {
  userId: string;
  email: string;
  displayName: string;
  role: string;
  joinedAt: string;
};

export type ChatMessage = {
  id: string;
  spaceId: string;
  senderId: string;
  senderDisplayName: string;
  content: string;
  attachmentFileId?: string | null;
  editedAt?: string | null;
  isDeleted: boolean;
  createdAt: string;
};

export type MessageReadReceipt = {
  messageId: string;
  userId: string;
  readAt: string;
};

export type FolderItem = {
  id: string;
  spaceId: string;
  parentFolderId?: string | null;
  name: string;
  createdAt: string;
};

export type SpaceFileItem = {
  id: string;
  spaceId: string;
  folderId?: string | null;
  uploadedBy: string;
  uploadedByDisplayName: string;
  name: string;
  contentType: string;
  sizeBytes: number;
  currentVersion: number;
  createdAt: string;
};

export type FileVersionItem = {
  id: string;
  fileItemId: string;
  versionNumber: number;
  sizeBytes: number;
  uploadedBy: string;
  uploadedByDisplayName: string;
  createdAt: string;
};

export type NoteSummary = {
  id: string;
  spaceId: string;
  authorId: string;
  authorDisplayName: string;
  title: string;
  currentVersion: number;
  createdAt: string;
  updatedAt: string;
};

export type NoteDetail = NoteSummary & {
  contentMarkdown: string;
};

export type NoteVersionItem = {
  id: string;
  noteId: string;
  versionNumber: number;
  contentMarkdown: string;
  editedBy: string;
  editedByDisplayName: string;
  createdAt: string;
};

export type TaskStatus = 'Todo' | 'InProgress' | 'Done';
export type TaskPriority = 'None' | 'Low' | 'Medium' | 'High';

export type BoardTask = {
  id: string;
  spaceId: string;
  title: string;
  description?: string | null;
  status: TaskStatus;
  priority: TaskPriority;
  assigneeId?: string | null;
  assigneeDisplayName?: string | null;
  createdBy: string;
  createdByDisplayName: string;
  dueDate?: string | null;
  sortOrder: number;
  createdAt: string;
  updatedAt: string;
};

export type AuditEventItem = {
  id: string;
  spaceId: string;
  actorId: string;
  action: string;
  resourceType: string;
  resourceId: string;
  contentHash: string;
  chainTxId?: string | null;
  chainBlockHash?: string | null;
  metadataJson: string;
  occurredAt: string;
};

export type BlockchainBlockSummary = {
  index: number;
  hash: string;
  previousHash: string;
  timestamp: string;
  transactionCount: number;
};

export type BlockchainTransaction = {
  id: string;
  contentHash: string;
  signature: string;
  blockHash: string;
  anchoredAt: string;
  metadataJson: string;
};

export type BlockchainBlockDetail = {
  index: number;
  hash: string;
  previousHash: string;
  timestamp: string;
  transactions: BlockchainTransaction[];
};

export type BlockchainVerifyResult = {
  valid: boolean;
  txId?: string | null;
  blockHash?: string | null;
  signature?: string | null;
};

export type NotificationItem = {
  id: string;
  type: string;
  title: string;
  message: string;
  actionUrl?: string | null;
  spaceId?: string | null;
  resourceType?: string | null;
  resourceId?: string | null;
  isRead: boolean;
  createdAt: string;
  readAt?: string | null;
};

export type RegisterResponse = {
  userId: string;
  email: string;
  displayName: string;
  emailVerificationRequired: boolean;
  message: string;
};

export type ProblemDetails = {
  title?: string;
  detail?: string;
  status?: number;
  type?: string;
};

const API_BASE = import.meta.env.VITE_API_BASE_URL ?? '';

async function parseError(response: Response): Promise<string> {
  try {
    const problem = (await response.json()) as ProblemDetails;
    return problem.detail ?? problem.title ?? `Request failed (${response.status})`;
  } catch {
    return `Request failed (${response.status})`;
  }
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const headers = new Headers(init?.headers);
  if (!headers.has('Content-Type') && !(init?.body instanceof FormData)) {
    headers.set('Content-Type', 'application/json');
  }

  const response = await fetch(`${API_BASE}${path}`, {
    ...init,
    headers,
  });

  if (!response.ok) {
    throw new Error(await parseError(response));
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

function authHeaders(accessToken: string): HeadersInit {
  return { Authorization: `Bearer ${accessToken}` };
}

export const authApi = {
  register: (body: { email: string; password: string; displayName: string }) =>
    request<RegisterResponse>('/api/v1/auth/register', {
      method: 'POST',
      body: JSON.stringify(body),
    }),

  login: (body: { email: string; password: string }) =>
    request<AuthTokens>('/api/v1/auth/login', {
      method: 'POST',
      body: JSON.stringify(body),
    }),

  verifyEmail: (body: { email: string; token: string }) =>
    request<void>('/api/v1/auth/verify-email', {
      method: 'POST',
      body: JSON.stringify(body),
    }),

  resendVerification: (body: { email: string }) =>
    request<{ message: string }>('/api/v1/auth/resend-verification', {
      method: 'POST',
      body: JSON.stringify(body),
    }),

  forgotPassword: (body: { email: string }) =>
    request<{ message: string }>('/api/v1/auth/forgot-password', {
      method: 'POST',
      body: JSON.stringify(body),
    }),

  resetPassword: (body: { email: string; token: string; newPassword: string }) =>
    request<void>('/api/v1/auth/reset-password', {
      method: 'POST',
      body: JSON.stringify(body),
    }),

  logout: (accessToken: string, refreshToken: string) =>
    request<void>('/api/v1/auth/logout', {
      method: 'POST',
      headers: { Authorization: `Bearer ${accessToken}` },
      body: JSON.stringify({ refreshToken }),
    }),
};

export const userApi = {
  getProfile: (accessToken: string) =>
    request<UserProfile>('/api/v1/users/me', { headers: authHeaders(accessToken) }),

  updateProfile: (accessToken: string, body: { displayName: string; bio?: string | null }) =>
    request<UserProfile>('/api/v1/users/me/profile', {
      method: 'PUT',
      headers: authHeaders(accessToken),
      body: JSON.stringify(body),
    }),

  updateSettings: (accessToken: string, body: { timeZoneId: string; locale: string }) =>
    request<UserProfile>('/api/v1/users/me/settings', {
      method: 'PUT',
      headers: authHeaders(accessToken),
      body: JSON.stringify(body),
    }),

  uploadAvatar: (accessToken: string, file: File) => {
    const formData = new FormData();
    formData.append('file', file);

    return request<UserProfile>('/api/v1/users/me/avatar', {
      method: 'POST',
      headers: authHeaders(accessToken),
      body: formData,
    });
  },

  listSessions: (accessToken: string) =>
    request<UserSession[]>('/api/v1/users/me/sessions', { headers: authHeaders(accessToken) }),

  revokeOtherSessions: (accessToken: string) =>
    request<{ revokedCount: number }>('/api/v1/users/me/sessions/revoke-others', {
      method: 'POST',
      headers: authHeaders(accessToken),
    }),

  listActivity: (accessToken: string, page = 1, pageSize = 10) =>
    request<PagedResult<UserActivity>>(`/api/v1/users/me/activity?page=${page}&pageSize=${pageSize}`, {
      headers: authHeaders(accessToken),
    }),
};

export const spacesApi = {
  list: (accessToken: string) =>
    request<SpaceSummary[]>('/api/v1/spaces', { headers: authHeaders(accessToken) }),

  get: (accessToken: string, spaceId: string) =>
    request<SpaceDetail>(`/api/v1/spaces/${spaceId}`, { headers: authHeaders(accessToken) }),

  create: (accessToken: string, body: { name: string; description?: string | null }) =>
    request<SpaceDetail>('/api/v1/spaces', {
      method: 'POST',
      headers: authHeaders(accessToken),
      body: JSON.stringify(body),
    }),

  listMembers: (accessToken: string, spaceId: string) =>
    request<SpaceMember[]>(`/api/v1/spaces/${spaceId}/members`, { headers: authHeaders(accessToken) }),

  invite: (accessToken: string, spaceId: string, body: { email: string; role: string }) =>
    request<void>(`/api/v1/spaces/${spaceId}/invitations`, {
      method: 'POST',
      headers: authHeaders(accessToken),
      body: JSON.stringify(body),
    }),
};

export const invitationsApi = {
  accept: (accessToken: string, token: string) =>
    request<{ message: string }>('/api/v1/invitations/accept', {
      method: 'POST',
      headers: authHeaders(accessToken),
      body: JSON.stringify({ token }),
    }),
};

export const chatApi = {
  listMessages: (accessToken: string, spaceId: string, page = 1, pageSize = 50) =>
    request<PagedResult<ChatMessage>>(
      `/api/v1/spaces/${spaceId}/messages?page=${page}&pageSize=${pageSize}`,
      { headers: authHeaders(accessToken) },
    ),

  sendMessage: (accessToken: string, spaceId: string, content: string) =>
    request<ChatMessage>(`/api/v1/spaces/${spaceId}/messages`, {
      method: 'POST',
      headers: authHeaders(accessToken),
      body: JSON.stringify({ content }),
    }),

  markRead: (accessToken: string, spaceId: string, messageId: string) =>
    request<MessageReadReceipt>(`/api/v1/spaces/${spaceId}/messages/${messageId}/read`, {
      method: 'POST',
      headers: authHeaders(accessToken),
      body: JSON.stringify({}),
    }),
};

export const filesApi = {
  listFolders: (accessToken: string, spaceId: string, parentFolderId?: string | null) => {
    const query = parentFolderId ? `?parentFolderId=${parentFolderId}` : '';
    return request<FolderItem[]>(`/api/v1/spaces/${spaceId}/folders${query}`, {
      headers: authHeaders(accessToken),
    });
  },

  createFolder: (accessToken: string, spaceId: string, body: { name: string; parentFolderId?: string | null }) =>
    request<FolderItem>(`/api/v1/spaces/${spaceId}/folders`, {
      method: 'POST',
      headers: authHeaders(accessToken),
      body: JSON.stringify(body),
    }),

  listFiles: (accessToken: string, spaceId: string, folderId?: string | null, page = 1, pageSize = 50) => {
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) });
    if (folderId) {
      params.set('folderId', folderId);
    }

    return request<PagedResult<SpaceFileItem>>(`/api/v1/spaces/${spaceId}/files?${params}`, {
      headers: authHeaders(accessToken),
    });
  },

  listVersions: (accessToken: string, spaceId: string, fileId: string) =>
    request<FileVersionItem[]>(`/api/v1/spaces/${spaceId}/files/${fileId}/versions`, {
      headers: authHeaders(accessToken),
    }),

  uploadFile: (
    accessToken: string,
    spaceId: string,
    file: File,
    folderId?: string | null,
    onProgress?: (percent: number) => void,
  ) => {
    const formData = new FormData();
    formData.append('file', file);
    const query = folderId ? `?folderId=${folderId}` : '';

    return uploadWithProgress<SpaceFileItem>(
      `${API_BASE}/api/v1/spaces/${spaceId}/files${query}`,
      accessToken,
      formData,
      onProgress,
    );
  },

  uploadVersion: (
    accessToken: string,
    spaceId: string,
    fileId: string,
    file: File,
    onProgress?: (percent: number) => void,
  ) => {
    const formData = new FormData();
    formData.append('file', file);

    return uploadWithProgress<SpaceFileItem>(
      `${API_BASE}/api/v1/spaces/${spaceId}/files/${fileId}/versions`,
      accessToken,
      formData,
      onProgress,
    );
  },

  download: (accessToken: string, spaceId: string, fileId: string, version?: number) => {
    const query = version ? `?version=${version}` : '';
    return fetch(`${API_BASE}/api/v1/spaces/${spaceId}/files/${fileId}/download${query}`, {
      headers: authHeaders(accessToken),
    });
  },

  deleteFile: (accessToken: string, spaceId: string, fileId: string) =>
    request<void>(`/api/v1/spaces/${spaceId}/files/${fileId}`, {
      method: 'DELETE',
      headers: authHeaders(accessToken),
    }),
};

function uploadWithProgress<T>(
  url: string,
  accessToken: string,
  formData: FormData,
  onProgress?: (percent: number) => void,
): Promise<T> {
  return new Promise((resolve, reject) => {
    const xhr = new XMLHttpRequest();
    xhr.open('POST', url);
    xhr.setRequestHeader('Authorization', `Bearer ${accessToken}`);

    xhr.upload.onprogress = (event) => {
      if (!event.lengthComputable || !onProgress) {
        return;
      }

      onProgress(Math.round((event.loaded / event.total) * 100));
    };

    xhr.onload = () => {
      if (xhr.status >= 200 && xhr.status < 300) {
        resolve(JSON.parse(xhr.responseText) as T);
        return;
      }

      reject(new Error(`Upload failed (${xhr.status})`));
    };

    xhr.onerror = () => reject(new Error('Upload failed'));
    xhr.send(formData);
  });
}

export const notesApi = {
  list: (accessToken: string, spaceId: string, page = 1, pageSize = 50) =>
    request<PagedResult<NoteSummary>>(`/api/v1/spaces/${spaceId}/notes?page=${page}&pageSize=${pageSize}`, {
      headers: authHeaders(accessToken),
    }),

  get: (accessToken: string, spaceId: string, noteId: string) =>
    request<NoteDetail>(`/api/v1/spaces/${spaceId}/notes/${noteId}`, { headers: authHeaders(accessToken) }),

  create: (accessToken: string, spaceId: string, body: { title: string; contentMarkdown: string }) =>
    request<NoteDetail>(`/api/v1/spaces/${spaceId}/notes`, {
      method: 'POST',
      headers: authHeaders(accessToken),
      body: JSON.stringify(body),
    }),

  update: (accessToken: string, spaceId: string, noteId: string, body: { title: string; contentMarkdown: string }) =>
    request<NoteDetail>(`/api/v1/spaces/${spaceId}/notes/${noteId}`, {
      method: 'PATCH',
      headers: authHeaders(accessToken),
      body: JSON.stringify(body),
    }),

  listVersions: (accessToken: string, spaceId: string, noteId: string) =>
    request<NoteVersionItem[]>(`/api/v1/spaces/${spaceId}/notes/${noteId}/versions`, {
      headers: authHeaders(accessToken),
    }),

  delete: (accessToken: string, spaceId: string, noteId: string) =>
    request<void>(`/api/v1/spaces/${spaceId}/notes/${noteId}`, {
      method: 'DELETE',
      headers: authHeaders(accessToken),
    }),
};

export const tasksApi = {
  list: (accessToken: string, spaceId: string, status?: TaskStatus) => {
    const query = status ? `?status=${status}` : '';
    return request<BoardTask[]>(`/api/v1/spaces/${spaceId}/tasks${query}`, {
      headers: authHeaders(accessToken),
    });
  },

  create: (
    accessToken: string,
    spaceId: string,
    body: {
      title: string;
      description?: string | null;
      status?: TaskStatus;
      priority?: TaskPriority;
      assigneeId?: string | null;
      dueDate?: string | null;
    },
  ) =>
    request<BoardTask>(`/api/v1/spaces/${spaceId}/tasks`, {
      method: 'POST',
      headers: authHeaders(accessToken),
      body: JSON.stringify(body),
    }),

  update: (accessToken: string, spaceId: string, taskId: string, body: BoardTask) =>
    request<BoardTask>(`/api/v1/spaces/${spaceId}/tasks/${taskId}`, {
      method: 'PATCH',
      headers: authHeaders(accessToken),
      body: JSON.stringify({
        title: body.title,
        description: body.description,
        status: body.status,
        priority: body.priority,
        assigneeId: body.assigneeId,
        dueDate: body.dueDate,
        sortOrder: body.sortOrder,
      }),
    }),

  move: (accessToken: string, spaceId: string, taskId: string, body: { status: TaskStatus; sortOrder: number }) =>
    request<BoardTask>(`/api/v1/spaces/${spaceId}/tasks/${taskId}/move`, {
      method: 'POST',
      headers: authHeaders(accessToken),
      body: JSON.stringify(body),
    }),

  delete: (accessToken: string, spaceId: string, taskId: string) =>
    request<void>(`/api/v1/spaces/${spaceId}/tasks/${taskId}`, {
      method: 'DELETE',
      headers: authHeaders(accessToken),
    }),
};

export const auditApi = {
  list: (accessToken: string, spaceId: string, page = 1, pageSize = 20) =>
    request<PagedResult<AuditEventItem>>(`/api/v1/spaces/${spaceId}/audit-events?page=${page}&pageSize=${pageSize}`, {
      headers: authHeaders(accessToken),
    }),

  verify: (accessToken: string, spaceId: string, auditEventId: string) =>
    request<BlockchainVerifyResult>(`/api/v1/spaces/${spaceId}/audit-events/${auditEventId}/verify`, {
      method: 'POST',
      headers: authHeaders(accessToken),
    }),
};

export const explorerApi = {
  listBlocks: (accessToken: string, page = 1, pageSize = 20) =>
    request<PagedResult<BlockchainBlockSummary>>(`/api/v1/explorer/blocks?page=${page}&pageSize=${pageSize}`, {
      headers: authHeaders(accessToken),
    }),

  getBlock: (accessToken: string, hash: string) =>
    request<BlockchainBlockDetail>(`/api/v1/explorer/blocks/${encodeURIComponent(hash)}`, {
      headers: authHeaders(accessToken),
    }),

  getTransaction: (accessToken: string, transactionId: string) =>
    request<BlockchainTransaction>(`/api/v1/explorer/transactions/${encodeURIComponent(transactionId)}`, {
      headers: authHeaders(accessToken),
    }),

  verify: (accessToken: string, contentHash: string) =>
    request<BlockchainVerifyResult>('/api/v1/explorer/verify', {
      method: 'POST',
      headers: authHeaders(accessToken),
      body: JSON.stringify({ contentHash }),
    }),
};

export const notificationsApi = {
  list: (accessToken: string, page = 1, pageSize = 20, unreadOnly = false) =>
    request<PagedResult<NotificationItem>>(
      `/api/v1/notifications?page=${page}&pageSize=${pageSize}&unreadOnly=${unreadOnly}`,
      { headers: authHeaders(accessToken) },
    ),

  unreadCount: (accessToken: string) =>
    request<{ count: number }>('/api/v1/notifications/unread-count', { headers: authHeaders(accessToken) }),

  markRead: (accessToken: string, notificationId: string) =>
    request<void>(`/api/v1/notifications/${notificationId}/read`, {
      method: 'POST',
      headers: authHeaders(accessToken),
    }),

  markAllRead: (accessToken: string) =>
    request<void>('/api/v1/notifications/read-all', {
      method: 'POST',
      headers: authHeaders(accessToken),
    }),
};
