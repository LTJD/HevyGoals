import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { useUser } from "@/contexts/userContext";

export default function Logout() {
    const Navigate = useNavigate();
    const { logout } = useUser();

    useEffect(() => {
        // Clear the token from localStorage
       logout();

        Navigate("/Home");
    }, []);

    return (
        <div className="flex items-center justify-center min-h-screen">
            <div className="text-center">
                <h1 className="text-2xl font-bold mb-4">Logging out...</h1>
                <p>Please wait while we log you out.</p>
            </div>
        </div>
    );

}
