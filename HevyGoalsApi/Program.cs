using HevyGoalsApi.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add DataProtection for cookie encryption
builder.Services.AddDataProtection();

// JWT Configuration
var jwtSecret = builder.Configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret not configured");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "HevyGoalsApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "HevyGoalsApp";
var key = Encoding.ASCII.GetBytes(jwtSecret);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173", 
                "https://localhost:5173",
                "http://localhost:3000",
                "https://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Add Authentication - JWT + Google OAuth
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(10);
})
.AddGoogle(options =>
{
    options.ClientId = builder.Configuration["Authentication:Google:ClientId"] ?? "";
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"] ?? "";
    options.CallbackPath = "/auth/google-callback";
    options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.SaveTokens = true;
    
    // Simplified cookie settings - match the main cookie scheme
    options.CorrelationCookie.SameSite = SameSiteMode.None;
    options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
    options.CorrelationCookie.HttpOnly = true;
    options.CorrelationCookie.IsEssential = true;
    
    // Disable PKCE temporarily to debug
    options.UsePkce = false;
    
    options.Scope.Add("profile");
    options.Scope.Add("email");
    
    options.Events.OnCreatingTicket = context =>
    {
        Console.WriteLine("=== OAuth ticket created successfully ===");
        var email = context.Principal?.FindFirst(c => c.Type == ClaimTypes.Email)?.Value;
        Console.WriteLine($"User email: {email}");
        return Task.CompletedTask;
    };
    
    options.Events.OnRemoteFailure = context =>
    {
        Console.WriteLine($"=== OAuth remote failure: {context.Failure?.Message} ===");
        Console.WriteLine($"Failure type: {context.Failure?.GetType().Name}");
        
        // Handle the response and redirect to frontend with error
        context.HandleResponse();
        context.Response.Redirect("https://localhost:5173/login?error=oauth_failed");
        return Task.CompletedTask;
    };
});

builder.Services.AddAuthorization();

// Configure HTTPS redirection options
builder.Services.AddHttpsRedirection(options =>
{
    options.RedirectStatusCode = StatusCodes.Status307TemporaryRedirect;
    options.HttpsPort = 7243; // HTTPS port from launchSettings.json
});

// Configure MongoDB
var mongoConnectionString = builder.Configuration.GetSection("MongoDB:ConnectionString").Value;
var mongoDatabaseName = builder.Configuration.GetSection("MongoDB:DatabaseName").Value;

// Register MongoDB client and database for direct access
builder.Services.AddSingleton<IMongoClient>(sp => new MongoClient(mongoConnectionString));
builder.Services.AddScoped(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase(mongoDatabaseName);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Helper function to generate JWT
string GenerateJwtToken(User user)
{
    var tokenHandler = new JwtSecurityTokenHandler();
    var tokenDescriptor = new SecurityTokenDescriptor
    {
        Subject = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.Value),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name ?? user.Email),
            new Claim("picture", user.ProfilePictureUrl ?? "")
        }),
        Expires = DateTime.UtcNow.AddDays(7),
        Issuer = jwtIssuer,
        Audience = jwtAudience,
        SigningCredentials = new SigningCredentials(
            new SymmetricSecurityKey(key),
            SecurityAlgorithms.HmacSha256Signature)
    };
    var token = tokenHandler.CreateToken(tokenDescriptor);
    return tokenHandler.WriteToken(token);
}

// Goals endpoints
app.MapGet("/goals", async (IMongoDatabase mongoDb, HttpContext context) => 
{
    var userCollection = mongoDb.GetCollection<User>("users");
    var filter = Builders<User>.Filter.Eq(u => u.Id, new UserId(context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? ""));
    
    var user = await userCollection.Find(filter).SingleOrDefaultAsync();
    if (user == null)
        return Results.Unauthorized();
    
    var goals = user.Goals;
    return Results.Ok(goals);
})
.RequireAuthorization()
.WithName("GetGoals");

app.MapGet("/goals/{id}", async (string id, IMongoDatabase mongoDb, HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId)) return Results.Unauthorized();

    var usersCollection = mongoDb.GetCollection<User>("users");
    var user = await usersCollection.Find(Builders<User>.Filter.Eq(u => u.Id, new UserId(userId))).FirstOrDefaultAsync();
    if (user is null) return Results.Unauthorized();

    var goal = user.Goals.FirstOrDefault(g => g.Id.Value == id);
    return goal is not null ? Results.Ok(goal) : Results.NotFound();
})
.RequireAuthorization()
.WithName("GetGoalById");

app.MapPost("/goals", async (CreateGoalRequest request, IMongoDatabase mongoDb, HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId)) return Results.Unauthorized();

    var goal = new Goal().Create(
        request.Name,
        request.Description,
        request.TargetDate,
        request.Type,
        request.TargetValue
    );
    if (request.StartDate.HasValue)
        goal.StartDate = request.StartDate.Value;

    var usersCollection = mongoDb.GetCollection<User>("users");
    var filter = Builders<User>.Filter.Eq(u => u.Id, new UserId(userId));
    var update = Builders<User>.Update.Push(u => u.Goals, goal);
    var result = await usersCollection.UpdateOneAsync(filter, update);

    return result.ModifiedCount > 0
        ? Results.Created($"/goals/{goal.Id}", goal)
        : Results.NotFound();
})
.RequireAuthorization()
.WithName("AddGoal");

app.MapPut("/goals/{id}", async (string id, CreateGoalRequest request, IMongoDatabase mongoDb, HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId)) return Results.Unauthorized();

    var usersCollection = mongoDb.GetCollection<User>("users");
    var userIdObj = new UserId(userId);
    var goalId = new GoalId(id);

    var filter = Builders<User>.Filter.And(
        Builders<User>.Filter.Eq(u => u.Id, userIdObj),
        Builders<User>.Filter.ElemMatch(u => u.Goals, g => g.Id == goalId)
    );
    var update = Builders<User>.Update
        .Set("goals.$.name", request.Name)
        .Set("goals.$.description", request.Description)
        .Set("goals.$.targetDate", request.TargetDate)
        .Set("goals.$.startDate", request.StartDate)
        .Set("goals.$.type", request.Type)
        .Set("goals.$.targetValue", request.TargetValue);

    var result = await usersCollection.UpdateOneAsync(filter, update);
    return result.ModifiedCount > 0 ? Results.NoContent() : Results.NotFound();
})
.RequireAuthorization()
.WithName("UpdateGoal");

app.MapDelete("/goals/{id}", async (string id, IMongoDatabase mongoDb, HttpContext context) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId)) return Results.Unauthorized();

    var usersCollection = mongoDb.GetCollection<User>("users");
    var filter = Builders<User>.Filter.Eq(u => u.Id, new UserId(userId));
    var update = Builders<User>.Update.PullFilter(u => u.Goals, g => g.Id == new GoalId(id));
    var result = await usersCollection.UpdateOneAsync(filter, update);

    return result.ModifiedCount > 0 ? Results.NoContent() : Results.NotFound();
})
.RequireAuthorization()
.WithName("DeleteGoal");

// Authentication endpoints
app.MapGet("/auth/login", (HttpContext context) =>
{
    var properties = new AuthenticationProperties
    {
        RedirectUri = "/auth/complete", // Redirect to our handler AFTER Google completes auth
    };
    
    Console.WriteLine($"=== Starting OAuth Login ===");
    Console.WriteLine($"Redirect will go to: /auth/complete");
    
    return Results.Challenge(properties, authenticationSchemes: new[] { GoogleDefaults.AuthenticationScheme });
})
.WithName("Login");

// This endpoint is called AFTER Google OAuth middleware completes authentication
app.MapGet("/auth/complete", async (HttpContext context, IMongoDatabase mongoDb) =>
{
    Console.WriteLine("=== Auth Complete - Processing user ===");
    
    // The user is already authenticated by Google middleware
    var result = await context.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    
    if (!result.Succeeded || result.Principal == null)
    {
        Console.WriteLine($"Auth not successful in /auth/complete");
        return Results.Redirect("https://localhost:5173/login?error=auth_failed");
    }
    
    var claims = result.Principal.Claims;
    var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
    var name = claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
    var nameIdentifier = claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
    var picture = claims.FirstOrDefault(c => c.Type == "picture")?.Value;

    foreach (var claim in claims)
    {
        Console.WriteLine($"Claim: {claim.Type} = {claim.Value}");
    }
    
    Console.WriteLine($"Google claims - Email: {email}, Name: {name}, ID: {nameIdentifier}, Picture: {picture}");
    
    if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(nameIdentifier))
    {
        return Results.Redirect("https://localhost:5173/login?error=missing_data");
    }
    
    // Use MongoDB.Driver for efficient querying
    var usersCollection = mongoDb.GetCollection<User>("users");
    var filter = Builders<User>.Filter.And(
        Builders<User>.Filter.Eq(u => u.ProviderUserId, nameIdentifier),
        Builders<User>.Filter.Eq(u => u.AuthProvider, "Google")
    );
    var user = await usersCollection.Find(filter).FirstOrDefaultAsync();
    
    if (user is null)
    {
        Console.WriteLine("Creating new user...");
        
        user = new User
        {
            Name = name ?? email,
            Email = email,
            AuthProvider = "Google",
            ProviderUserId = nameIdentifier,
            ProfilePictureUrl = picture,
            CreatedAt = DateTime.UtcNow,
            LastLoginAt = DateTime.UtcNow
        };
        
        await usersCollection.InsertOneAsync(user);
        Console.WriteLine($"User created with ID: {user.Id}");
        
        // Create default user settings
        var settingsCollection = mongoDb.GetCollection<UserSettings>("userSettings");
        var settings = new UserSettings
        {
            UserId = user.Id,
            UIPreferences = new UIPreferences()
        };
        await settingsCollection.InsertOneAsync(settings);
        Console.WriteLine("User settings created");
    }
    else
    {
        Console.WriteLine($"Found existing user: {user.Id}");
        
        // Update last login time
        user.LastLoginAt = DateTime.UtcNow;
        var updateFilter = Builders<User>.Filter.Eq(u => u.Id, user.Id);
        var update = Builders<User>.Update.Set(u => u.LastLoginAt, DateTime.UtcNow);
        await usersCollection.UpdateOneAsync(updateFilter, update);
        Console.WriteLine("User last login updated");
    }
    
    // Generate JWT token
    var jwtToken = GenerateJwtToken(user);
    
    // Sign out of temporary cookie
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    
    // Redirect to frontend with JWT token
    return Results.Redirect($"https://localhost:5173/auth-success?token={jwtToken}");
})
.WithName("AuthComplete");

app.MapPost("/auth/logout", () =>
{
    // With JWT, logout is handled client-side by removing the token
    return Results.Ok(new { message = "Logged out successfully" });
})
.WithName("Logout");

app.MapGet("/auth/me", async (HttpContext context, IMongoDatabase mongoDb) =>
{
    var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();
    
    var usersCollection = mongoDb.GetCollection<User>("users");
    var userIdObj = new UserId(userId);
    var filter = Builders<User>.Filter.Eq(u => u.Id, userIdObj);
    var user = await usersCollection.Find(filter).FirstOrDefaultAsync();
    
    if (user is null)
        return Results.NotFound();
    
    return Results.Ok(new 
    { 
        id = user.Id.Value,
        username = user.Name,
        email = user.Email,
        profilePictureUrl = user.ProfilePictureUrl
    });
})
.RequireAuthorization()
.WithName("GetCurrentUser");

app.MapGet("/users/{id}", async (string id, IMongoDatabase mongoDb) =>
{
    var usersCollection = mongoDb.GetCollection<User>("users");
    var user = await usersCollection.Find(Builders<User>.Filter.Eq(u => u.Id, new UserId(id))).FirstOrDefaultAsync();

    if (user is null)
        return Results.NotFound();

    return Results.Ok(new { user.Id, user.Name, user.Email, user.ProfilePictureUrl, user.CreatedAt, user.LastLoginAt });
})
.WithName("GetUser");

// User Settings endpoints
app.MapGet("/users/{userId}/settings", async (string userId, IMongoDatabase mongoDb, HttpContext context) =>
{
    var currentUserId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (currentUserId != userId)
        return Results.Forbid();

    var settingsCollection = mongoDb.GetCollection<UserSettings>("userSettings");
    var settings = await settingsCollection.Find(Builders<UserSettings>.Filter.Eq(s => s.UserId, new UserId(userId))).FirstOrDefaultAsync();

    if (settings is null)
        return Results.NotFound();

    return Results.Ok(settings);
})
.RequireAuthorization()
.WithName("GetUserSettings");

app.MapPut("/users/{userId}/settings", async (string userId, UserSettings updatedSettings, IMongoDatabase mongoDb, HttpContext context) =>
{
    var currentUserId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (currentUserId != userId)
        return Results.Forbid();

    var settingsCollection = mongoDb.GetCollection<UserSettings>("userSettings");
    var filter = Builders<UserSettings>.Filter.Eq(s => s.UserId, new UserId(userId));
    var settings = await settingsCollection.Find(filter).FirstOrDefaultAsync();

    if (settings is null)
        return Results.NotFound();

    var update = Builders<UserSettings>.Update
        .Set(s => s.PersonalToken, updatedSettings.PersonalToken)
        .Set(s => s.UIPreferences, updatedSettings.UIPreferences);
    await settingsCollection.UpdateOneAsync(filter, update);

    return Results.Ok(updatedSettings);
})
.RequireAuthorization()
.WithName("UpdateUserSettings");

app.MapPatch("/users/{userId}/settings/ui-preferences", async (string userId, UIPreferences preferences, IMongoDatabase mongoDb, HttpContext context) =>
{
    var currentUserId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (currentUserId != userId)
        return Results.Forbid();

    var settingsCollection = mongoDb.GetCollection<UserSettings>("userSettings");
    var filter = Builders<UserSettings>.Filter.Eq(s => s.UserId, new UserId(userId));
    var settings = await settingsCollection.Find(filter).FirstOrDefaultAsync();

    if (settings is null)
        return Results.NotFound();

    var update = Builders<UserSettings>.Update.Set(s => s.UIPreferences, preferences);
    await settingsCollection.UpdateOneAsync(filter, update);

    return Results.Ok(preferences);
})
.RequireAuthorization()
.WithName("UpdateUIPreferences");

await app.RunAsync();

// Make Program class accessible to tests
public partial class Program { }

