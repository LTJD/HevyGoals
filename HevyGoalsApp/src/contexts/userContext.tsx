import { createContext, useContext, useCallback, useMemo, type ReactNode } from 'react';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { API_ENDPOINTS } from '../config/api';
import type { User, UserContextType } from '../types/user';

const UserContext = createContext<UserContextType | undefined>(undefined);

async function fetchCurrentUser(): Promise<User | null> {
    const token = localStorage.getItem('token');
    if (!token) return null;
    
    const response = await fetch(API_ENDPOINTS.AUTH.ME, {
        headers: { 
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json'
        },
        credentials: 'include'
    });
    
    if (!response.ok) {
        if (response.status === 401) {
            localStorage.removeItem('token');
        }
        return null;
    }
    
    return response.json();
}

export function UserProvider({ children }: { children: ReactNode }) {
    const queryClient = useQueryClient();
    
    const { data: currentUser, isLoading } = useQuery({
        queryKey: ['currentUser'],
        queryFn: fetchCurrentUser,
        retry: false,
    });

    const logout = useCallback(() => {
        localStorage.removeItem('token');
        queryClient.setQueryData(['currentUser'], null);
    }, [queryClient]);

    const value = useMemo(() => ({
        currentUser: currentUser ?? null,
        isAuthenticated: Boolean(currentUser),
        isLoading,
        logout 
    }), [currentUser, isLoading, logout]);

    return (
        <UserContext.Provider value={value}>
            {children}
        </UserContext.Provider>
    );
}

export function useUser() {
    const context = useContext(UserContext);
    if (!context) {
        throw new Error('useUser must be used within a UserProvider');
    }
    return context;
}