# Agents Guide - HevyGoals

## Project Overview

HevyGoals is a fullstack goal-tracking application integrated with the Hevy fitness platform. This is a **learning project** for modern React development.

## Critical Rule: Frontend Changes

**DO NOT directly modify frontend code.** This project exists for the user to learn modern React. When encountering frontend issues or implementing frontend features:

1. **Explain** what needs to change and why
2. **Suggest** the code the user should write, with clear explanations of the patterns involved
3. **Guide** the user through the fix step-by-step
4. **Teach** the underlying React/TypeScript concepts

This applies to all files under `HevyGoalsApp/src/` — components, hooks, services, pages, contexts, styles, config, types, and routing.

Backend code (`HevyGoalsApi/`) may be modified directly when needed.

## Architecture

### Backend — .NET 10.0 (C#)

- **Framework:** ASP.NET Core with Minimal APIs
- **Database:** MongoDB via Entity Framework Core (`MongoDB.EntityFrameworkCore`)
- **Auth:** JWT + Google OAuth 2.0
- **Key packages:** `Microsoft.AspNetCore.Authentication.Google`, `Microsoft.AspNetCore.Authentication.JwtBearer`
- **Patterns:** Strongly-typed IDs (record types), custom BSON serializers, upsert on OAuth login
- **MongoDB collection naming:** camelCase (e.g., `users`, `goals`, `userSettings`). This convention is defined in `HevyGoalsDbContext` and must be used consistently in all `GetCollection<T>()` calls throughout `Program.cs`.
- **Runs on:** `https://localhost:7243`

### Frontend — React 19 + TypeScript

- **Build tool:** Vite 7 with HTTPS (mkcert)
- **Routing:** React Router 7
- **Server state:** TanStack React Query 5 (5-min stale time, 1 retry, no refetch on window focus)
- **Auth state:** React Context (`UserProvider`) storing JWT in localStorage
- **Forms:** React Hook Form + Zod validation
- **UI:** Shadcn/ui + Tailwind CSS 4 + Radix UI primitives
- **Icons:** Lucide React, React Icons
- **Runs on:** `https://localhost:5173`

### Communication

- Frontend calls backend via a generic `apiClient<T>()` fetch wrapper (`src/services/api.ts`)
- JWT sent as `Authorization: Bearer {token}` header
- API base URL configured via `VITE_API_URL` env var
- CORS configured on the backend for localhost origins

## Project Structure

```
HevyGoals/
├── HevyGoalsApi/              # .NET backend
│   ├── Models/                # User, Goal, UserSettings (strongly-typed IDs)
│   ├── Program.cs             # Minimal API endpoints + auth config
│   └── appsettings.json       # JWT secrets, MongoDB connection, Google OAuth
├── HevyGoalsApp/              # React frontend
│   └── src/
│       ├── components/
│       │   ├── common/        # Header, UserBar
│       │   ├── layout/        # MainLayout
│       │   └── ui/            # Shadcn components (button, card, avatar, etc.)
│       ├── config/            # API endpoint constants
│       ├── contexts/          # UserContext, ProtectedRoute
│       ├── features/goals/    # Goal components and hooks
│       ├── pages/             # Home, Login, Goals, Auth, AuthSuccess, Logout
│       ├── services/          # api.ts, authService.ts, goalService.ts
│       ├── types/             # goal.ts, user.ts
│       ├── router.tsx         # Route definitions
│       ├── App.tsx            # Root component with providers
│       └── main.tsx           # Entry point
├── HevyGoalsApi.Tests/        # Backend tests
└── FRONTEND_PLAN.md           # Development roadmap
```

## API Endpoints

### Auth
- `GET /auth/login` — Initiate Google OAuth
- `GET /auth/google-callback` — OAuth redirect handler
- `GET /auth/complete` — Finalize login, issue JWT, redirect to frontend
- `POST /auth/logout` — Client-side logout
- `GET /auth/me` — Get current user (requires JWT)

### Goals (all require JWT)
- `GET /goals` — List user's goals
- `GET /goals/{id}` — Get goal by ID
- `POST /goals` — Create goal
- `PUT /goals/{id}` — Update goal
- `DELETE /goals/{id}` — Delete goal

### User Settings (all require JWT)
- `GET /users/{userId}/settings`
- `PUT /users/{userId}/settings`
- `PATCH /users/{userId}/settings/ui-preferences`

## Auth Flow

1. User clicks "Login with Google" → frontend redirects to `/auth/login`
2. Backend challenges with Google OAuth → Google consent screen
3. Google redirects to `/auth/google-callback` → backend upserts user in MongoDB
4. Backend generates JWT → redirects to `https://localhost:5173/auth-success?token={JWT}`
5. `AuthSuccess` page stores token in localStorage, invalidates React Query cache
6. `UserContext` fetches `/auth/me` to hydrate auth state

## Key Patterns

- **React Query hooks** in service files (e.g., `useGoals()`, `useCreateGoal()`) with query key conventions
- **Protected routes** via `ProtectedRoute` component wrapping React Router outlets
- **Container/Presentational** split (e.g., `GoalList` → `GoalCard`)
- **Skeleton loading** states for perceived performance
- **Path alias** `@` → `src/` in imports

## Development Status

See `FRONTEND_PLAN.md` for the detailed roadmap. Phases 1-2 are complete (setup + auth). Phase 3 (goals display) is partially done. Phases 4-6 (create/edit/delete goals, polish) are planned.
