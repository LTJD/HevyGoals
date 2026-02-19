export interface User {
    id: string;
    username: string;
    email?: string;
    profilePictureUrl?: string;
}

export interface UserContextType {
    currentUser: User | null;
    isAuthenticated: boolean;
    isLoading: boolean;
    logout: () => void;
}

