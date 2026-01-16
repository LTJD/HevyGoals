
const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000';

export interface ApiError{
    message: string;
    status?: number;
}

function createApiError(message: string, status?: number): ApiError & Error {
    const error = new Error(message) as ApiError & Error;
    error.status = status;
    error.name = 'ApiError';
    return error;
}

export async function apiClient<T>(endpoint: string, options?: RequestInit): Promise<T> {
    const url = `${API_BASE_URL}${endpoint}`;
    const config: RequestInit = {
        ...options,
        headers: {
            'Content-Type': 'application/json',
            ...options?.headers,
            // Add auth token here later
      // ...(token && { Authorization: `Bearer ${token}` }),
        },
    };
    try {
        const response = await fetch(url, config);
        if (!response.ok) {
            throw createApiError(
                `API Error: ${response.statusText}`,
                response.status
            );
        } 
        
        return await response.json() as T;
        } catch (error) {
        console.error('API Client Error:', error);
        throw error;
    }
}

