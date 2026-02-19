import { useUser } from "../../contexts/userContext";
import { Button } from "../ui/button";
import { Avatar, AvatarFallback, AvatarImage } from "../ui/avatar";
import { useNavigate } from "react-router-dom";


export function UserBar() {
    const { currentUser } = useUser();
    const shortUsername = currentUser?.username ? (() => {
        const nameParts = currentUser.username.split(" ");
        return nameParts.map(part => part.charAt(0)).join("");
    })() : "NN";
    const navigate = useNavigate();
    return (
        <div className="bg-gray-800 text-white p-4 flex items-center justify-between">
            {currentUser ? (
            <div className="flex items-center">
                <Avatar>
                    <AvatarImage src={currentUser?.profilePictureUrl || "/profile-placeholder.png"} alt="Profile" className="w-8 h-8 rounded-full mr-2" />
                    <AvatarFallback>{shortUsername}</AvatarFallback>
                </Avatar>
                <span className="ml-2"> {currentUser?.username || "Username"}</span>
                <Button variant="default" size="sm" onClick={() => navigate("/logout")}>Logout</Button>
            </div>  
            ) : (
                <Button variant="default" size="sm" onClick={() => navigate("/login")}>Login</Button>
            )}

            </div>
    );
}

export default UserBar;