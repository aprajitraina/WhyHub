# Web Application

React + TypeScript + Vite SPA for WhyHub.

## Stack

- React 19 + TypeScript
- Vite 6
- Tailwind CSS 4
- React Router + React Query

## Run Locally

```bash
# Terminal 1 — API
cd apps/api
dotnet run --project src/WhyHub.Api/WhyHub.Api.csproj

# Terminal 2 — Web
cd apps/web
npm install
npm run dev
```

- Web: http://localhost:5173
- API (proxied): http://localhost:5173/api/v1/...

Verification and password-reset links from the API point to `http://localhost:5173` (see `Auth:AppBaseUrl` in API settings).

## Pages

| Route | Purpose |
|-------|---------|
| `/register` | Create account |
| `/login` | Sign in |
| `/verify-email` | Confirm email (`?token=&email=`) |
| `/forgot-password` | Request reset link |
| `/reset-password` | Set new password (`?token=&email=`) |
| `/profile` | Profile, settings, sessions, activity (requires sign-in) |
| `/spaces` | List and create spaces |
| `/spaces/:id` | Space detail, members, invite |
| `/invitations/accept` | Accept invitation (`?token=`) |

## Configuration

Copy `.env.example` to `.env` if you need a custom API base URL. By default the Vite dev server proxies `/api` to `http://localhost:5080`.
