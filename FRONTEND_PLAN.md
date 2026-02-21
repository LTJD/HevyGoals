# Frontend Development Plan: Login & Goals Management

This plan outlines how to build the React frontend for HevyGoals with Google OAuth authentication and full CRUD operations for Goals.

## Stack Decisions

- ✅ **UI Components**: Shadcn/ui (Tailwind-based, copy-paste components)
- ✅ **Styling**: Tailwind CSS
- ✅ **Routing**: React Router v7
- ✅ **Forms**: React Hook Form + Zod validation
- ✅ **Data Fetching**: React Query (TanStack Query - already installed)
- ✅ **State Management**: React Context for auth + React Query for server state
- ✅ **Auth Flow**: Redirect-based Google OAuth

## Current Status

**What's Already Built:**
- ✅ API client service ([services/api.ts](HevyGoalsApp/src/services/api.ts))
- ✅ Goal service with query hook ([services/goalService.ts](HevyGoalsApp/src/services/goalService.ts))
- ✅ TypeScript types ([types/goal.ts](HevyGoalsApp/src/types/goal.ts))
- ✅ React Query integration
- ✅ Vite build configuration
- ✅ Routing system with React Router v7
- ✅ Authentication flow (Google OAuth + JWT)
- ✅ Auth context, protected routes, login/logout
- ✅ Layout components (MainLayout, Header, UserBar)
- ✅ GoalCard and GoalList components (basic)
- ✅ Pages: Home (placeholder), Login, Goals, Auth, AuthSuccess, Logout

**What Needs to Be Built:**
- ❌ Goal service mutations (create, update, delete)
- ❌ Forms for creating/editing goals (GoalForm, GoalDialog, Zod schema)
- ❌ Delete confirmation dialog
- ❌ Toast notifications
- ❌ Home page content (currently placeholder)
- ❌ Goal filtering/sorting
- ❌ Dark mode toggle

---

## Phase 1: Setup Foundation

### 1.1 Install Dependencies
```bash
cd HevyGoalsApp

# Routing
pnpm add react-router react-router-dom

# Forms & Validation
pnpm add react-hook-form zod @hookform/resolvers

# Tailwind CSS
pnpm add -D tailwindcss postcss autoprefixer
npx tailwindcss init -p

# Shadcn/ui
pnpm dlx shadcn@latest init

# Utilities
pnpm add date-fns
```

**Tasks:**
- [x] Install all dependencies
- [x] Answer Shadcn prompts (choose TypeScript, Tailwind, etc.)

### 1.2 Configure Tailwind CSS
- [x] Create/update `tailwind.config.js` with theme
- [x] Update [index.css](HevyGoalsApp/src/styles/index.css) with Tailwind directives
- [x] Remove default Vite styles from [App.css](HevyGoalsApp/src/styles/App.css)
- [x] Test Tailwind is working

### 1.3 Setup Routing Structure
- [x] Create [router.tsx](HevyGoalsApp/src/router.tsx) with route definitions
- [x] Create [pages/HomePage.tsx](HevyGoalsApp/src/pages/HomePage.tsx)
- [x] Create [pages/LoginPage.tsx](HevyGoalsApp/src/pages/LoginPage.tsx)
- [x] Create [pages/GoalsPage.tsx](HevyGoalsApp/src/pages/GoalsPage.tsx)
- [x] Create [pages/AuthCallback.tsx](HevyGoalsApp/src/pages/AuthCallback.tsx)
- [x] Update [App.tsx](HevyGoalsApp/src/App.tsx) to use RouterProvider

**Key Routes:**
- `/` - Home page (landing)
- `/login` - Login page with Google OAuth button
- `/goals` - Goals list (protected)
- `/auth/callback` - OAuth callback handler

---

## Phase 2: Authentication

### 2.1 Create Auth Service Layer
- [x] Create [services/authService.ts](HevyGoalsApp/src/services/authService.ts)
- [x] Implement `initiateLogin()` → redirects to API `/auth/login`
- [x] Implement `logout()` → calls API `/auth/logout`
- [x] Implement `getCurrentUser()` → fetches from `/auth/me`
- [x] Implement `handleAuthCallback()` → processes OAuth redirect

### 2.2 Build Auth Context
- [x] Create [contexts/AuthContext.tsx](HevyGoalsApp/src/contexts/AuthContext.tsx)
- [x] Provide: `user`, `isAuthenticated`, `isLoading`, `login()`, `logout()`
- [x] Use React Query to fetch/cache current user
- [x] Add `AuthProvider` wrapper in [App.tsx](HevyGoalsApp/src/App.tsx)

### 2.3 Create Protected Route Component
- [x] Create [components/common/ProtectedRoute.tsx](HevyGoalsApp/src/components/common/ProtectedRoute.tsx)
- [x] Check auth status from context
- [x] Redirect to `/login` if not authenticated
- [x] Show loading spinner while checking

### 2.4 Build Login UI
- [x] Install Shadcn/ui `button` component: `pnpm dlx shadcn@latest add button`
- [x] Update [pages/LoginPage.tsx](HevyGoalsApp/src/pages/LoginPage.tsx) with Google login button
- [x] Add click handler that calls `login()` from auth context
- [x] Update [pages/AuthCallback.tsx](HevyGoalsApp/src/pages/AuthCallback.tsx) to handle redirect

**Login Flow:**
1. User clicks "Login with Google"
2. Frontend redirects to API: `http://localhost:7000/auth/login`
3. API redirects to Google OAuth
4. Google redirects back to API: `/auth/google-callback`
5. API redirects to frontend: `/auth/callback?userId={id}`
6. Frontend verifies user and redirects to `/goals`

### 2.5 Build Layout Components
- [x] Install Shadcn/ui `avatar`: `pnpm dlx shadcn@latest add avatar`
- [x] Create [components/layout/Header.tsx](HevyGoalsApp/src/components/layout/Header.tsx)
  - Show app logo/name
  - Display user info (if authenticated)
  - Logout button
- [x] Create [components/layout/Layout.tsx](HevyGoalsApp/src/components/layout/Layout.tsx)
  - Wraps Header + main content
  - Used in authenticated pages

**Test Checkpoint:**
- [x] Can login with Google and see authenticated state
- [x] Can logout and return to login page
- [x] Protected routes redirect to login when not authenticated

---

## Phase 3: Goals Feature - Display

### 3.1 Install UI Components for Goals
```bash
pnpm dlx shadcn@latest add card
pnpm dlx shadcn@latest add badge
pnpm dlx shadcn@latest add progress
pnpm dlx shadcn@latest add skeleton
```

- [x] Install all Shadcn components listed above

### 3.2 Build Goal Card Component
- [x] Create [features/goals/components/GoalCard.tsx](HevyGoalsApp/src/features/goals/components/GoalCard.tsx)
- [x] Display goal name and description
- [x] Show goal type as a badge
- [x] Show progress bar (currentValue / targetValue)
- [x] Format and display target date (use date-fns)
- [x] Add Edit and Delete buttons (handlers as props)

**Goal Card Layout:**
```
┌─────────────────────────────────┐
│ Goal Name              [Type]   │
│ Description text here...        │
│                                 │
│ Progress: ████████░░░░ 60%     │
│ Target: Jan 15, 2026            │
│                                 │
│ [Edit] [Delete]                 │
└─────────────────────────────────┘
```

### 3.3 Build Goal List Component
- [x] Create [features/goals/components/GoalList.tsx](HevyGoalsApp/src/features/goals/components/GoalList.tsx)
- [x] Use `useGoals()` hook from [goalService.ts](HevyGoalsApp/src/services/goalService.ts)
- [x] Map goals to `GoalCard` components
- [x] Show loading skeletons while fetching
- [x] Show empty state when no goals exist
- [x] Use responsive grid layout (3 cols desktop, 2 tablet, 1 mobile)

### 3.4 Update Goals Page
- [x] Update [pages/GoalsPage.tsx](HevyGoalsApp/src/pages/GoalsPage.tsx)
- [x] Wrap in `Layout` component
- [x] Add page header with title
- [x] Add "Create Goal" button
- [x] Render `GoalList` component
- [x] Make route protected with `ProtectedRoute`

**Test Checkpoint:**
- [x] Can see list of goals after login
- [x] Loading state shows skeleton cards
- [x] Empty state shows "No goals yet" message

---

## Phase 4: Goals Feature - Create

### 4.1 Install Form Components
```bash
pnpm dlx shadcn@latest add form
pnpm dlx shadcn@latest add input
pnpm dlx shadcn@latest add textarea
pnpm dlx shadcn@latest add select
pnpm dlx shadcn@latest add calendar
pnpm dlx shadcn@latest add popover
pnpm dlx shadcn@latest add label
```

- [x] Install all Shadcn form components

### 4.2 Create Form Schema
- [x] Create [features/goals/schemas/goalSchema.ts](HevyGoalsApp/src/features/goals/schemas/goalSchema.ts)
- [x] Define Zod schema with validation rules:
  - Name: required, min 2 chars
  - Description: required, max 500 chars
  - TargetDate: required, date in future
  - StartDate: optional, must be before target date (cross-field validation via .refine())
  - Type: required, one of enum values
  - TargetValue: required, positive number

### 4.3 Build Goal Form Component
- [x] Create [features/goals/components/GoalForm.tsx](HevyGoalsApp/src/features/goals/components/GoalForm.tsx)
- [x] Use React Hook Form with Zod resolver
- [x] Add form fields:
  - Name (text input)
  - Description (textarea)
  - Target Date (date picker with calendar)
  - Start Date (optional date picker with clear button)
  - Type (select dropdown with GoalType options)
  - Target Value (number input)
- [x] Add form validation with error messages
- [x] Handle submit: create new goal via mutation
- [ ] Accept optional `goal` prop for edit mode
- [ ] Show loading state on submit button

### 4.4 Create Goal Dialog
- [x] Install Shadcn `dialog`: `pnpm dlx shadcn@latest add dialog`
- [x] Create [features/goals/components/GoalDialog.tsx](HevyGoalsApp/src/features/goals/components/GoalDialog.tsx)
- [x] Wrap `GoalForm` in modal
- [x] Accept `open`, `onClose` props
- [ ] Title: "Create Goal" or "Edit Goal" based on mode
- [x] Close dialog on successful submission

### 4.5 Wire Up Create Flow
- [x] Update [pages/Goals.tsx](HevyGoalsApp/src/pages/Goals.tsx)
- [x] Add state for dialog open/close
- [x] "Create Goal" button opens dialog
- [x] Use `createGoal` mutation from goalService
- [ ] Show success toast on creation
- [x] List auto-refreshes via React Query

**Test Checkpoint:**
- [x] Click "Create Goal" opens modal with empty form
- [ ] Fill form with valid data and submit → new goal appears
- [ ] Form validation shows errors for invalid input
- [ ] Can't submit with missing required fields

---

## Phase 5: Goals Feature - Edit & Delete

### 5.1 Add Edit Functionality
- [ ] Update `GoalCard` edit button to pass goal to dialog
- [ ] Update `GoalDialog` to accept goal prop
- [ ] `GoalForm` pre-fills fields when goal provided
- [ ] Submit calls `updateGoal` mutation instead of `createGoal`
- [ ] Show success toast on update
- [ ] List auto-refreshes after update

### 5.2 Add Delete Functionality
- [ ] Install Shadcn `alert-dialog`: `pnpm dlx shadcn@latest add alert-dialog`
- [ ] Create [features/goals/components/DeleteGoalDialog.tsx](HevyGoalsApp/src/features/goals/components/DeleteGoalDialog.tsx)
- [ ] Show confirmation: "Are you sure you want to delete '{goalName}'?"
- [ ] Add Cancel and Delete buttons
- [ ] Update `GoalCard` delete button to open confirmation
- [ ] On confirm, call `deleteGoal` mutation
- [ ] Show success toast on deletion
- [ ] List auto-refreshes after deletion

### 5.3 Error Handling & Toasts
- [ ] Install Shadcn `toast`: `pnpm dlx shadcn@latest add toast`
- [ ] Install `sonner` for better toast UI: `pnpm add sonner`
- [ ] Add `Toaster` component to [App.tsx](HevyGoalsApp/src/App.tsx)
- [ ] Show success toasts for create/update/delete
- [ ] Show error toasts on API failures
- [ ] Disable buttons during mutations (show loading spinner)

**Test Checkpoint:**
- [ ] Click edit on goal → form pre-filled with data
- [ ] Update goal → changes reflected in list
- [ ] Click delete → shows confirmation dialog
- [ ] Confirm delete → goal removed from list
- [ ] All actions show success/error toasts

---

## Phase 6: Polish & Enhancements

### 6.1 Build Home Page
- [ ] Update [pages/HomePage.tsx](HevyGoalsApp/src/pages/HomePage.tsx)
- [ ] Add hero section with app description
- [ ] Add "Get Started" button
  - Redirects to `/goals` if authenticated
  - Redirects to `/login` if not authenticated
- [ ] Add feature highlights section
- [ ] Make it responsive and visually appealing

### 6.2 Improve Goal Display
- [ ] Add filter by goal type (dropdown or tabs)
- [ ] Add sorting options (by date, name, progress)
- [ ] Separate completed vs in-progress goals
- [ ] Add goal statistics dashboard:
  - Total goals count
  - Completed goals count
  - Average progress
  - Goals due soon

### 6.3 Mobile Responsiveness
- [ ] Test all pages on mobile viewport (< 640px)
- [ ] Adjust grid to single column on mobile
- [ ] Make dialogs full-screen on mobile
- [ ] Ensure touch targets are 44px+ for mobile
- [ ] Test navigation on mobile
- [ ] Test forms on mobile (keyboard behavior)

### 6.4 Additional Polish
- [ ] Add page transitions/animations
- [ ] Add loading states for all async operations
- [ ] Add error boundary for React errors
- [ ] Improve accessibility (a11y):
  - Keyboard navigation
  - ARIA labels
  - Focus management
- [ ] Add dark mode support (Shadcn has built-in support)
- [ ] Optimize images and assets

**Final Test Checkpoint:**
- [ ] Complete user flow works end-to-end
- [ ] All features work on mobile
- [ ] No console errors or warnings
- [ ] Forms are user-friendly and intuitive
- [ ] App is visually polished and professional

---

## Testing Checklist

### Manual Testing
- [ ] **Login Flow**: Click login → Google redirect → callback → see goals page
- [ ] **Create Goal**: Fill form → submit → appears in list
- [ ] **Edit Goal**: Click edit → modify → save → changes shown
- [ ] **Delete Goal**: Click delete → confirm → removed from list
- [ ] **Logout**: Click logout → redirected to home/login
- [ ] **Protected Routes**: Access `/goals` without login → redirect to login
- [ ] **Empty State**: Delete all goals → see "No goals yet" message
- [ ] **Form Validation**: Submit incomplete form → see error messages
- [ ] **Mobile View**: All features work and look good on mobile
- [ ] **Error Handling**: Network error → shows error message/toast

### Commands
```bash
# Development
pnpm dev                 # Start dev server at http://localhost:5173

# Production
pnpm build               # Build for production
pnpm preview             # Preview production build

# Code Quality
pnpm lint                # Run ESLint
```

### Browser DevTools
- [ ] Check Network tab for API calls to `http://localhost:7000`
- [ ] Verify React Query DevTools shows queries and mutations
- [ ] Check Console for errors or warnings
- [ ] Test responsiveness with device toolbar

---

## Backend API Reference

**Base URL:** `http://localhost:7000`

### Authentication Endpoints
- `GET /auth/login` - Initiates Google OAuth (redirects)
- `GET /auth/google-callback` - OAuth callback (handled by API)
- `GET /auth/me` - Get current user
- `POST /auth/logout` - Logout user

### Goals Endpoints
- `GET /goals` - Get all goals
- `GET /goals/{id}` - Get specific goal
- `POST /goals` - Create new goal
- `PUT /goals/{id}` - Update goal
- `DELETE /goals/{id}` - Delete goal

### User Settings Endpoints
- `GET /users/{userId}/settings` - Get user settings
- `PUT /users/{userId}/settings` - Update settings
- `PATCH /users/{userId}/settings/ui-preferences` - Update UI preferences only

---

## Resources

### Documentation
- [React Router](https://reactrouter.com/)
- [React Hook Form](https://react-hook-form.com/)
- [Zod](https://zod.dev/)
- [Shadcn/ui](https://ui.shadcn.com/)
- [Tailwind CSS](https://tailwindcss.com/)
- [TanStack Query](https://tanstack.com/query/latest)

### Shadcn Component Reference
```bash
# View all available components
pnpm dlx shadcn@latest add

# Add specific components
pnpm dlx shadcn@latest add button
pnpm dlx shadcn@latest add card
pnpm dlx shadcn@latest add dialog
pnpm dlx shadcn@latest add form
pnpm dlx shadcn@latest add input
```

### Project Structure Reference
See [HevyGoalsApp/FILE_ORGANIZATION.md](HevyGoalsApp/FILE_ORGANIZATION.md) for:
- Folder structure guidelines
- File naming conventions
- Code organization patterns
- Decision trees for where to place code

---

## Notes

- **API Service**: Already built and ready to use in [services/api.ts](HevyGoalsApp/src/services/api.ts)
- **Goal Service**: CRUD operations with React Query hooks in [services/goalService.ts](HevyGoalsApp/src/services/goalService.ts)
- **Types**: TypeScript definitions in [types/goal.ts](HevyGoalsApp/src/types/goal.ts)
- **Environment**: Set `VITE_API_URL=http://localhost:7000` in `.env` file

## Progress Tracking

- [x] Phase 1: Setup Foundation
- [x] Phase 2: Authentication
- [x] Phase 3: Goals Display
- [ ] Phase 4: Goals Create (in progress — form, schema, dialog, and mutation done; remaining: edit mode, loading state, toast, testing)
- [ ] Phase 5: Goals Edit & Delete (not started)
- [ ] Phase 6: Polish & Enhancements (not started)
- [ ] Final Testing
