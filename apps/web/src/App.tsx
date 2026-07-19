import { Navigate, Route, Routes } from 'react-router-dom';
import { HomePage } from './pages/HomePage';
import { LoginPage } from './pages/LoginPage';
import { RegisterPage } from './pages/RegisterPage';
import { VerifyEmailPage } from './pages/VerifyEmailPage';
import { ForgotPasswordPage } from './pages/ForgotPasswordPage';
import { ResetPasswordPage } from './pages/ResetPasswordPage';
import { ProfilePage } from './pages/ProfilePage';
import { SpacesPage } from './pages/SpacesPage';
import { SpaceDetailPage } from './pages/SpaceDetailPage';
import { SpaceChatPage } from './pages/SpaceChatPage';
import { SpaceFilesPage } from './pages/SpaceFilesPage';
import { SpaceNotesPage } from './pages/SpaceNotesPage';
import { SpaceNoteEditorPage } from './pages/SpaceNoteEditorPage';
import { SpaceTasksPage } from './pages/SpaceTasksPage';
import { SpaceAuditPage } from './pages/SpaceAuditPage';
import { ExplorerPage } from './pages/ExplorerPage';
import { ExplorerBlockPage } from './pages/ExplorerBlockPage';
import { ExplorerTransactionPage } from './pages/ExplorerTransactionPage';
import { AcceptInvitationPage } from './pages/AcceptInvitationPage';

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<HomePage />} />
      <Route path="/login" element={<LoginPage />} />
      <Route path="/register" element={<RegisterPage />} />
      <Route path="/verify-email" element={<VerifyEmailPage />} />
      <Route path="/forgot-password" element={<ForgotPasswordPage />} />
      <Route path="/reset-password" element={<ResetPasswordPage />} />
      <Route path="/profile" element={<ProfilePage />} />
      <Route path="/spaces" element={<SpacesPage />} />
      <Route path="/spaces/:spaceId" element={<SpaceDetailPage />} />
      <Route path="/spaces/:spaceId/chat" element={<SpaceChatPage />} />
      <Route path="/spaces/:spaceId/files" element={<SpaceFilesPage />} />
      <Route path="/spaces/:spaceId/notes" element={<SpaceNotesPage />} />
      <Route path="/spaces/:spaceId/notes/:noteId" element={<SpaceNoteEditorPage />} />
      <Route path="/spaces/:spaceId/tasks" element={<SpaceTasksPage />} />
      <Route path="/spaces/:spaceId/audit" element={<SpaceAuditPage />} />
      <Route path="/explorer" element={<ExplorerPage />} />
      <Route path="/explorer/blocks/:hash" element={<ExplorerBlockPage />} />
      <Route path="/explorer/transactions/:transactionId" element={<ExplorerTransactionPage />} />
      <Route path="/invitations/accept" element={<AcceptInvitationPage />} />
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}
