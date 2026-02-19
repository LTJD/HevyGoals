import { useEffect } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { useQueryClient } from '@tanstack/react-query';

export default function AuthSuccess() {
    const [searchParams] = useSearchParams();
    const navigate = useNavigate();
    const queryClient = useQueryClient();

    useEffect(() => {
        const token = searchParams.get('token');
        
        console.log('Auth Success - Token received:', token ? 'Yes' : 'No');
        
        if (token) {
            // Store the token
            localStorage.setItem('token', token);
            
            // Invalidate and refetch current user
            queryClient.invalidateQueries({ queryKey: ['currentUser'] });
            
            // Redirect to home after a brief delay
            setTimeout(() => {
                navigate('/');
            }, 1000);
        } else {
            console.error('No token found in URL');
            navigate('/login');
        }
    }, [searchParams, navigate, queryClient]);

    return (
        <div className="flex items-center justify-center min-h-screen">
            <div className="text-center">
                <h1 className="text-2xl font-bold mb-4">Login Successful!</h1>
                <p>Redirecting...</p>
            </div>
        </div>
    );
}
