export const API_URL = import.meta.env.VITE_API_URL || 'https://localhost:7243';

export const API_ENDPOINTS = {
  AUTH: {
    LOGIN: `${API_URL}/auth/login`,
    GOOGLE: `${API_URL}/auth/login`,
    LOGOUT: `${API_URL}/auth/logout`,
    ME: `${API_URL}/auth/me`,
  },
  USER: {
    ME: `${API_URL}/auth/me`,
    PROFILE: `${API_URL}/users`,
  },
  GOALS: {
    LIST: `${API_URL}/goals`,
    CREATE: `${API_URL}/goals`,
    GET: (id: string) => `${API_URL}/goals/${id}`,
    UPDATE: (id: string) => `${API_URL}/goals/${id}`,
    DELETE: (id: string) => `${API_URL}/goals/${id}`,
  },
} as const;
