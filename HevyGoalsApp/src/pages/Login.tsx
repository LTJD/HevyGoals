import { Button } from "@/components/ui/button"
import { initiateLogin } from "@/services/authService";

export default function Login() {
 const handleGoogleLogin = () => {
    initiateLogin();
  }

    return (
    <div className="flex flex-col items-center justify-center h-full space-y-6">
      <Button variant="default" size="lg" onClick={handleGoogleLogin}>Login with Google</Button>
    </div>
  );
}