import { useUser } from "./userContext";
import { Navigate } from "react-router-dom";

interface ProtectedRouteProps {
    children: React.ReactNode;
}

export default function ProtectedRoute({ children }: Readonly<ProtectedRouteProps>) {
    const { currentUser, isLoading } = useUser();
    if (isLoading) {
        return (
            <div className="flex items-center justify-center min-h-screen">
                <p>Loading</p>
            </div>
        );
    }
    if (!currentUser) {
        return <Navigate to="/login" replace />;
    }

    return <>{children}</>;
}