# Folder Structure Guide

This document explains what type of files belong in each folder of your React application.

---

## 📁 Root Level

### `/public`
**What goes here:** Static files that are served as-is without processing by Vite
- `index.html` - Main HTML template
- `favicon.ico`, `robots.txt`, `manifest.json`
- Static assets that need exact URLs (rarely used)

**Don't put here:** Images/assets you'll import in components (use `src/assets` instead)

---

## 📁 `/src` - Main Source Code

### `/src/assets`
**What goes here:** Static assets like images, fonts, icons, SVGs

#### `/src/assets/images`
- Product images, photos, illustrations
- Logo files (`.png`, `.jpg`, `.svg`)
- Background images

#### `/src/assets/icons`
- Icon files (`.svg` preferred)
- Icon fonts if used

**Example:**
```
assets/
  images/
    logo.svg
    hero-background.jpg
  icons/
    check-mark.svg
    close.svg
```

---

### `/src/components`
**What goes here:** Reusable UI components used across multiple features

#### `/src/components/common`
**Generic, reusable components:**
- `Button.tsx` - Reusable button component
- `Input.tsx` - Form input component
- `Card.tsx` - Card container
- `Modal.tsx` - Modal/dialog
- `Spinner.tsx` - Loading spinner
- `Badge.tsx` - Badge/label component

**Characteristics:**
- No business logic
- Highly reusable
- Accept props for customization
- No API calls
- No direct state management

#### `/src/components/layout`
**Layout and structural components:**
- `Header.tsx` - App header/navbar
- `Footer.tsx` - App footer
- `Sidebar.tsx` - Side navigation
- `Layout.tsx` - Main layout wrapper
- `Navigation.tsx` - Navigation menu

**Example:**
```tsx
// components/common/Button.tsx
export function Button({ children, onClick, variant = 'primary' }) {
  return <button className={variant} onClick={onClick}>{children}</button>;
}

// components/layout/Header.tsx
export function Header() {
  return <header><nav>...</nav></header>;
}
```

---

### `/src/features`
**What goes here:** Feature-based modules that group related functionality

**Structure:** Each feature has its own folder with these subfolders:

#### `/src/features/{feature-name}/components`
**Feature-specific components** that aren't reusable across the app
- `GoalCard.tsx` - Display a single goal
- `GoalForm.tsx` - Form to create/edit goals
- `GoalList.tsx` - List of goals
- `GoalFilters.tsx` - Filter controls for goals

**When to use:**
- Component is specific to this feature
- Unlikely to be reused elsewhere
- Contains feature-specific business logic

#### `/src/features/{feature-name}/hooks`
**Custom React hooks** for this feature's logic
- `useGoals.ts` - Hook to fetch and manage goals
- `useGoalForm.ts` - Hook for form state management
- `useGoalFilters.ts` - Hook for filtering logic

**What belongs here:**
- `useState`, `useEffect`, `useMemo` logic
- Data fetching logic
- Complex stateful logic extracted from components

**Example:**
```tsx
// features/goals/hooks/useGoals.ts
export function useGoals() {
  const [goals, setGoals] = useState<Goal[]>([]);
  const [loading, setLoading] = useState(true);
  
  useEffect(() => {
    // Fetch goals
  }, []);
  
  return { goals, loading };
}
```

#### `/src/features/{feature-name}/services`
**API calls specific to this feature**
- `goalApi.ts` - Goal-specific API calls (if different from shared service)

**When to use:** Feature has unique API patterns not in shared services

#### `/src/features/{feature-name}/types.ts`
**TypeScript types specific to this feature**
- Interfaces/types used only in this feature
- DTOs (Data Transfer Objects) for API requests
- Feature-specific enums

---

### `/src/pages`
**What goes here:** Page-level components that represent routes

- `HomePage.tsx` - Home/landing page
- `GoalsPage.tsx` - Goals list page
- `GoalDetailPage.tsx` - Single goal detail page
- `CreateGoalPage.tsx` - Create goal page
- `NotFoundPage.tsx` - 404 page
- `SettingsPage.tsx` - Settings page

**Characteristics:**
- One page = one route
- Compose smaller components
- Handle page-level state
- Connect to router

**Example:**
```tsx
// pages/GoalsPage.tsx
export function GoalsPage() {
  const { goals, loading } = useGoals();
  
  return (
    <Layout>
      <h1>My Goals</h1>
      <GoalList goals={goals} loading={loading} />
    </Layout>
  );
}
```

---

### `/src/hooks`
**What goes here:** Shared custom hooks used across features

- `useLocalStorage.ts` - Hook for localStorage
- `useDebounce.ts` - Debounce hook
- `useFetch.ts` - Generic fetch hook
- `useAuth.ts` - Authentication hook
- `useMediaQuery.ts` - Responsive media query hook

**When to use:**
- Hook is used by multiple features
- Generic/reusable logic
- No feature-specific knowledge

**Example:**
```tsx
// hooks/useLocalStorage.ts
export function useLocalStorage<T>(key: string, initialValue: T) {
  // Implementation
  return [value, setValue];
}
```

---

### `/src/services`
**What goes here:** API service layer and external integrations

- `api.ts` - Base API configuration (axios instance)
- `goalService.ts` - Goal CRUD operations
- `authService.ts` - Authentication API calls
- `userService.ts` - User-related API calls

**What belongs here:**
- HTTP client setup (axios/fetch)
- API endpoint calls
- Request/response transformation
- Error handling

**Don't put here:** React hooks or component logic

**Example:**
```tsx
// services/goalService.ts
export const goalService = {
  getGoals: () => api.get<Goal[]>('/goals'),
  createGoal: (goal: Goal) => api.post('/goals', goal),
};
```

---

### `/src/contexts`
**What goes here:** React Context providers for global state

- `AuthContext.tsx` - Authentication state
- `ThemeContext.tsx` - Theme/dark mode
- `GoalContext.tsx` - Global goals state (if needed)

**When to use:**
- State needed by many components
- Avoid prop drilling
- Before reaching for Redux

**Example:**
```tsx
// contexts/AuthContext.tsx
export const AuthContext = createContext<AuthContextType | null>(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  return (
    <AuthContext.Provider value={{ user, setUser }}>
      {children}
    </AuthContext.Provider>
  );
}
```

---

### `/src/utils`
**What goes here:** Pure utility/helper functions

- `formatters.ts` - Date, number, text formatters
- `validators.ts` - Form validation functions
- `constants.ts` - App constants
- `helpers.ts` - Generic helper functions

**Characteristics:**
- Pure functions (no side effects)
- No React dependencies
- No state
- Easily testable

**Example:**
```tsx
// utils/formatters.ts
export function formatDate(date: string): string {
  return new Date(date).toLocaleDateString();
}

export function formatPercentage(value: number, total: number): string {
  return `${Math.round((value / total) * 100)}%`;
}
```

---

### `/src/types`
**What goes here:** Shared TypeScript types/interfaces

- `goal.ts` - Goal-related types
- `user.ts` - User types
- `api.ts` - API response types
- `common.ts` - Common/shared types

**When to use:**
- Types used across multiple features
- Core domain types
- API contracts

**Example:**
```tsx
// types/goal.ts
export interface Goal {
  id: string;
  name: string;
  targetDate: string;
}

export enum GoalType {
  Workout = 'workout',
  Fitness = 'fitness',
}
```

---

### `/src/styles`
**What goes here:** Global CSS/styling files

- `index.css` - Global styles, resets
- `variables.css` - CSS custom properties (colors, spacing)
- `App.css` - App-level styles
- `theme.css` - Theme definitions

**Component-specific styles:**
- Option 1: Co-locate with component: `Button.module.css` next to `Button.tsx`
- Option 2: Styled-components/CSS-in-JS

---

### `/src/router.tsx` (or `/src/App.tsx`)
**What goes here:** Route configuration

```tsx
// router.tsx
import { createBrowserRouter } from 'react-router-dom';

export const router = createBrowserRouter([
  { path: '/', element: <HomePage /> },
  { path: '/goals', element: <GoalsPage /> },
  { path: '/goals/:id', element: <GoalDetailPage /> },
]);
```

---

## 🎯 Quick Decision Tree

**Creating a new file? Ask yourself:**

1. **Is it a visual component?**
   - Reusable across features? → `components/common/`
   - Layout-related? → `components/layout/`
   - Feature-specific? → `features/{name}/components/`

2. **Is it a custom hook?**
   - Shared across features? → `hooks/`
   - Feature-specific? → `features/{name}/hooks/`

3. **Is it an API call?**
   - Base config? → `services/api.ts`
   - Specific endpoint? → `services/{entity}Service.ts`

4. **Is it a TypeScript type?**
   - Shared across features? → `types/`
   - Feature-specific? → `features/{name}/types.ts`

5. **Is it a page?**
   - → `pages/`

6. **Is it a pure function?**
   - → `utils/`

7. **Is it global state?**
   - → `contexts/`

8. **Is it a static asset?**
   - → `assets/images/` or `assets/icons/`

---

## 📝 Naming Conventions

- **Components:** PascalCase - `GoalCard.tsx`, `Button.tsx`
- **Hooks:** camelCase with "use" prefix - `useGoals.ts`, `useAuth.ts`
- **Services:** camelCase with Service suffix - `goalService.ts`
- **Utils:** camelCase - `formatDate.ts`, `validators.ts`
- **Types:** camelCase - `goal.ts`, `user.ts`
- **Pages:** PascalCase with Page suffix - `HomePage.tsx`, `GoalsPage.tsx`
- **Contexts:** PascalCase with Context suffix - `AuthContext.tsx`
