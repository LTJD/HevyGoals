# Google OAuth Setup Guide

## Setting up Google Authentication

### 1. Create Google Cloud Project

1. Go to [Google Cloud Console](https://console.cloud.google.com/)
2. Create a new project or select an existing one
3. Navigate to **APIs & Services** > **Credentials**

### 2. Configure OAuth Consent Screen

1. Click **OAuth consent screen** in the left sidebar
2. Choose **External** user type (or **Internal** if using Google Workspace)
3. Fill in the required information:
   - App name: `HevyGoals`
   - User support email: Your email
   - Developer contact information: Your email
4. Click **Save and Continue**
5. Add scopes (optional for now, the default scopes are sufficient)
6. Add test users if needed (for development)
7. Click **Save and Continue**

### 3. Create OAuth Client ID

1. Go to **Credentials** tab
2. Click **Create Credentials** > **OAuth client ID**
3. Choose **Web application** as Application type
4. Configure:
   - **Name**: `HevyGoals Web Client`
   - **Authorized JavaScript origins**:
     - `http://localhost:5173` (for frontend dev server)
     - `https://localhost:7000` (for API)
   - **Authorized redirect URIs**:
     - `https://localhost:7000/auth/google-callback`
     - `http://localhost:5173/auth/callback` (if handling callback in frontend)
5. Click **Create**
6. Copy the **Client ID** and **Client Secret**

### 4. Update Configuration Files

Update `appsettings.Development.json`:

```json
{
  "Authentication": {
    "Google": {
      "ClientId": "paste-your-client-id-here.apps.googleusercontent.com",
      "ClientSecret": "paste-your-client-secret-here"
    }
  }
}
```

⚠️ **Important**: Never commit your actual Client Secret to version control. Consider using User Secrets or environment variables:

```bash
dotnet user-secrets set "Authentication:Google:ClientId" "your-client-id"
dotnet user-secrets set "Authentication:Google:ClientSecret" "your-client-secret"
```

## Authentication Flow

### Endpoints

1. **GET /auth/login** - Initiates Google OAuth flow
2. **GET /auth/google-callback** - Handles the callback from Google
3. **GET /auth/me** - Returns current authenticated user
4. **POST /auth/logout** - Logs out the current user
5. **GET /auth/success** - Success page after authentication

### How it works

1. User clicks "Login with Google" button (calls `/auth/login`)
2. User is redirected to Google's login page
3. After successful authentication, Google redirects to `/auth/google-callback`
4. The API creates or updates the user in the database
5. User session is established using cookies
6. User is redirected to `/auth/success`

### Frontend Integration Example

```typescript
// Initiate login
window.location.href = 'https://localhost:7000/auth/login';

// Check if user is authenticated
const response = await fetch('https://localhost:7000/auth/me', {
  credentials: 'include' // Important: include cookies
});

if (response.ok) {
  const user = await response.json();
  console.log('Logged in as:', user);
}

// Logout
await fetch('https://localhost:7000/auth/logout', {
  method: 'POST',
  credentials: 'include'
});
```

## Additional OAuth Providers

To add more providers (Microsoft, GitHub, etc.), install the corresponding NuGet packages:

```bash
# Microsoft Account
dotnet add package Microsoft.AspNetCore.Authentication.MicrosoftAccount

# GitHub
dotnet add package AspNet.Security.OAuth.GitHub
```

Then configure them in `Program.cs` similar to Google authentication.
