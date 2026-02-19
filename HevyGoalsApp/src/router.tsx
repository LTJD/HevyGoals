import {createBrowserRouter} from 'react-router-dom'
import Home from './pages/Home'
import Login from './pages/Login'
import Goals from './pages/Goals'
import Auth from './pages/Auth'
import AuthSuccess from './pages/AuthSuccess'
import MainLayout from './components/layout/MainLayout'
import Logout from './pages/Logout'
import ProtectedRoute from './contexts/ProtectedRoute'

export const Router = createBrowserRouter([
    {
    element: <MainLayout />,
    children: [
    {
        path: '/',
        element: <Home />
    },
    {
        path: '/home',
        element: <Home />
    },
    {
        path: '/login',
        element: <Login />
    },
    {
        path: '/logout',
        element: <Logout />
    },
    {
        path: '/goals',
        element: (
            <ProtectedRoute>
                <Goals />
                </ProtectedRoute>
        ),
    },
    {
        path: '/auth',
        element: <Auth />
    },
    {
        path: '/auth-success',
        element: <AuthSuccess />
    }
    ]
}
]);
