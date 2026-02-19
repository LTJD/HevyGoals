import { API_ENDPOINTS } from '../config/api';

export function initiateLogin() {
    window.location.href = API_ENDPOINTS.AUTH.GOOGLE;
}

export function logout() {
    localStorage.removeItem('token');
    window.location.href = '/login';
}