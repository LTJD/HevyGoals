import { RouterProvider } from "react-router-dom" 
import { Router } from "./router"
import { UserProvider } from "./contexts/userContext"

function App() {
  return (
    <UserProvider>
     <RouterProvider router={Router} />
    </UserProvider>
  )
}

export default App